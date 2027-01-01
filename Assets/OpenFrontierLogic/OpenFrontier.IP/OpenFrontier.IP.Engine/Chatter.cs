using System.Collections.Generic;
using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Common.FleetOrders;
using OpenFrontier.IP.Engine.AI.ActiveOrders;
using OpenFrontier.IP.Engine.Dialog;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.Engine.Fleets.FleetOrders;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// Speech written in code, for the player's sector: idle radio talk, orders, docking, full cargo
	/// holds and pilots bumping into their superiors. Edit the lines in ChatterLines.cs.
	/// </summary>
	public class Chatter : MonoBehaviour
	{
		// Seconds between two pieces of idle talk.
		private const float MinInterval = 5f;

		private const float MaxInterval = 10f;

		// Seconds between two calls to or from station traffic control.
		private const float MinStationInterval = 5f;

		private const float MaxStationInterval = 10f;

		// Ships this close to a station count as its traffic.
		private const float TrafficRange = 2000f;

		// Seconds between two taunts. Kept in Broad mode too, so a battle does not fill the screen.
		private const float MinTauntInterval = 8f;

		private const float MaxTauntInterval = 16f;

		// Enemies this close to each other trade insults.
		private const float TauntRange = 2500f;

		// How often idle talk goes to another faction instead of your own.
		private const float StrangerChance = 0.3f;

		private const float ReplyDelay = 5f;

		private const float BumpCooldown = 8f;

		// Seconds between two announcements nobody asked for.
		private const float AnnouncementInterval = 45f;

		// A ship on its way in asks to dock once, not every few seconds.
		private const float DockCallCooldown = 90f;

		// How often a line that has easter eggs uses one instead. Raise it to 1 to test them.
		private const float EggChance = 0.06f;

		// Seconds between two easter eggs, so they stay a surprise.
		private const float EggCooldown = 90f;

		// Seconds each turn of an easter egg stays up before the other speaker answers.
		private const float EggTurnSeconds = 4.5f;

		private static Chatter instance;

		// The easter egg being played. Null when there is none.
		private static string[] eggTurns;

		private static int eggTurn;

		private static Person eggFirst;

		private static Person eggSecond;

		private static SpeechModel eggSpeech;

		private static object eggConversation;

		private static float nextEggTime;

		// Marks speech added here, so an answer to an order can push small talk out of the way.
		private sealed class Talk
		{
		}

		private static readonly Dictionary<int, float> nextDockCall = new Dictionary<int, float>();

		private static float nextAnnouncementTime;

		private static int lastOrderFrame;

		private static float nextIdleTime;

		private static float nextBumpTime;

		private static float nextStationTime;

		private static float nextTauntTime;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Create()
		{
			nextIdleTime = 0f;
			nextBumpTime = 0f;
			nextStationTime = 0f;
			nextTauntTime = 0f;
			nextAnnouncementTime = 0f;
			lastOrderFrame = -1;
			nextDockCall.Clear();
			nextEggTime = 0f;
			eggTurns = null;
			GameObject gameObject = new GameObject(nameof(Chatter));
			DontDestroyOnLoad(gameObject);
			// Cheap check every few seconds rather than every frame.
			Chatter chatter = gameObject.AddComponent<Chatter>();
			instance = chatter;
			chatter.InvokeRepeating(nameof(IdleTick), 5f, 3f);
			chatter.InvokeRepeating(nameof(StationTick), 6.5f, 3f);
			chatter.InvokeRepeating(nameof(TauntTick), 7.2f, 3f);
		}

		/// <summary>The station the player is aboard, in a docked ship or on foot. Null otherwise.</summary>
		public static Unit PlayerStation
		{
			get
			{
				EngineASX engine = EngineASX.Instance;
				Unit unit = engine != null ? engine.PlayerUnit : null;
				if (unit == null || unit.Components == null)
				{
					return null;
				}
				if (unit.UnitType != UnitType.Station)
				{
					unit = unit.Components.IsDocked ? unit.GetDockUnit() : null;
				}
				return unit != null && unit.UnitType == UnitType.Station ? unit : null;
			}
		}

		/// <summary>
		/// Whether radio from this unit reaches the player: the same range test as detecting and
		/// targeting it, so sensors, target size, gas clouds and cloak all apply.
		/// </summary>
		public static bool CanHear(Unit unit)
		{
			EngineASX engine = EngineASX.Instance;
			Unit listener = engine != null ? engine.PlayerUnit : null;
			if (unit == null || listener == null)
			{
				return false;
			}
			if (unit == listener)
			{
				return true;
			}
			// Aboard a station you listen through its scanner, not the parked ship's.
			Unit station = PlayerStation;
			if (station != null)
			{
				if (unit == station)
				{
					return true;
				}
				listener = station;
			}
			if (unit.Sector != listener.Sector
				|| (unit.IsFullyCloaked && !GameController.Instance.GameSettings.GameplaySettings.CanDetectCloakedUnits))
			{
				return false;
			}
			float distance = Maths.GetDistanceIgnoreY(unit.SectorPosition, listener.SectorPosition);
			return !FactionIntelProcessor.IsTargetOutOfDetectionRange(listener, unit, distance);
		}

		/// <summary>Shows a line from this pilot, unless something else is already being said.</summary>
		public static bool Say(Person pilot, string message)
		{
			SpeechModel speech = GetSpeechModel();
			if (speech == null || IsBusy(speech) || !CanTalk(pilot) || speech.GetRequestFromPilot(pilot) != null)
			{
				return false;
			}
			Add(speech, pilot, message, 0.3f);
			return true;
		}

		public static bool SayRandom(Person pilot, string[] lines)
		{
			SpeechModel speech = GetSpeechModel();
			if (speech != null && !IsBusy(speech) && CanTalk(pilot) && !IsSpeaking(pilot) && RollEgg())
			{
				// Only the player has someone to report to; other factions get the one-liners.
				Person boss = pilot.Faction.IsPlayerFaction && EngineASX.Instance.LocalPlayer != null
					? EngineASX.Instance.LocalPlayer.Person : null;
				if (StartEgg(speech, pilot, boss, ChatterLines.GetEggs(lines)))
				{
					return true;
				}
			}
			return Say(pilot, Pick(lines));
		}

		/// <summary>
		/// A pilot flew into a ship of their own faction. Lines depend on how far above them the other pilot is.
		/// </summary>
		public static void BumpedIntoColleague(Person pilot, Unit otherUnit)
		{
			Person other = otherUnit.Components.PilotPerson;
			Faction faction = pilot.Faction;
			if (faction == null || pilot == faction.LeaderPerson || Time.time < nextBumpTime)
			{
				return;
			}
			DialogEvent bumpEvent = EngineASX.Instance.DialogEvents.NpcCrashedIntoSuperior;

			// Whatever ship the player is in outranks everyone, whoever is at the controls.
			Person leader = faction.IsPlayerFaction && EngineASX.Instance.LocalPlayer != null
				? EngineASX.Instance.LocalPlayer.Person : faction.LeaderPerson;
			bool commander = (faction.IsPlayerFaction && otherUnit.IsPlayerCurrentUnit) || other == leader;
			Person superior = commander && leader != null ? leader : other;
			int gap = commander ? 0 : PilotSeniority.GetStep(other) - PilotSeniority.GetStep(pilot);
			if (!commander && gap <= 0)
			{
				return;
			}

			string[] lines = commander ? ChatterLines.BumpedCommander : ChatterLines.GetBumpLines(gap);
			if (lines == null)
			{
				// A small gap keeps the game's own lines.
				pilot.RaiseDialogEventRandomly(bumpEvent, Random.Range(0.2f, 0.5f), DialogRequestArguments.Init("TargetPilotTitle", superior.Title));
				return;
			}
			if (Random.value < bumpEvent.HandledProbability * 2f)
			{
				string rank = superior.IsLocalPlayer ? superior.Title : PilotSeniority.GetRankName(superior);
				string message = Pick(lines).Replace("{title}", superior.Title).Replace("{pronounce}", superior.Honorific).Replace("{rank}", rank);
				SpeechModel speech = GetSpeechModel();
				bool egg = speech != null && !IsBusy(speech) && CanTalk(pilot) && !IsSpeaking(pilot) && RollEgg()
					&& StartEgg(speech, pilot, superior, commander ? ChatterLines.GetEggs(ChatterLines.BumpedCommander) : ChatterLines.BumpEggs);
				if (egg || Say(pilot, message))
				{
					nextBumpTime = Time.time + BumpCooldown;
				}
			}
		}

		/// <summary>The player gave this fleet an order; its leader answers.</summary>
		public static void OrderGiven(Fleet fleet, FleetOrder order)
		{
			// Ordering several fleets at once gets one answer, not a wall of them.
			if (fleet == null || order == null || Time.frameCount == lastOrderFrame)
			{
				return;
			}
			Unit target = null;
			bool queued = fleet.ActiveOrder != null && fleet.ActiveOrder.FleetOrder != order;
			string[] lines = queued ? ChatterLines.OrderQueued : GetOrderLines(order, out target);
			if (Report(fleet, lines, target))
			{
				lastOrderFrame = Time.frameCount;
			}
		}

		/// <summary>The player told this fleet to stop.</summary>
		public static void OrderStopped(Fleet fleet)
		{
			if (fleet != null && fleet.HasAnyOrders)
			{
				Report(fleet, ChatterLines.OrderStopped, null);
			}
		}

		/// <summary>A fleet gave up on an order. The reasons are the ones the orders pass to OnInvalid.</summary>
		public static void OrderFailed(Fleet fleet, string reason)
		{
			string[] lines;
			switch (reason)
			{
			case "Denied docking permission":
				lines = ChatterLines.FailedDockDenied;
				break;
			case "There is no path to the target":
				lines = ChatterLines.FailedNoPath;
				break;
			case "Insufficient Credits":
				lines = ChatterLines.FailedNoCredits;
				break;
			case "Time out":
				lines = ChatterLines.FailedTimeout;
				break;
			default:
				return;
			}
			Report(fleet, lines, null);
		}

		// A player fleet's leader speaking to the player.
		private static bool Report(Fleet fleet, string[] lines, Unit target)
		{
			if (fleet == null || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient
				|| fleet.Faction == null || !fleet.Faction.IsPlayerFaction || fleet.Leader == null)
			{
				return false;
			}
			SpeechModel speech = GetSpeechModel();
			Person pilot = fleet.Leader.Person;
			if (speech == null || EngineASX.Instance.LocalPlayer == null || !CanTalk(pilot))
			{
				return false;
			}
			if (!SpeechModel.Broad)
			{
				ClearSmallTalk(speech);
			}
			// Replaces the game's own "new order" line from this pilot, if it just raised one.
			speech.RemoveRequestsFromPilot(pilot);
			if (eggTurns != null && (pilot == eggFirst || pilot == eggSecond))
			{
				EndEgg();
			}
			if (RollEgg() && StartEgg(speech, pilot, EngineASX.Instance.LocalPlayer.Person, ChatterLines.GetEggs(lines), target: target))
			{
				return true;
			}
			string message = Address(Pick(lines), EngineASX.Instance.LocalPlayer.Person);
			if (target != null)
			{
				message = message.Replace("{target}", target.GetFriendlyName());
			}
			Add(speech, pilot, message, 0.3f);
			return true;
		}

		private static void ClearSmallTalk(SpeechModel speech)
		{
			for (int i = speech.Requests.Count - 1; i >= 0; i--)
			{
				// Removing one can take the list below i.
				if (i < speech.Requests.Count && speech.Requests[i].Conversation is Talk && speech.Requests[i].SourcePerson != null)
				{
					speech.RemoveRequestsFromPilot(speech.Requests[i].SourcePerson);
				}
			}
		}

		// Lines naming {target} are only returned together with one.
		private static string[] GetOrderLines(FleetOrder order, out Unit target)
		{
			target = null;
			switch (order.OrderType)
			{
			case FleetOrderType.AttackTarget:
				target = (order as AttackTargetOrder)?.TargetUnit;
				return target != null ? ChatterLines.OrderAttack : ChatterLines.OrderOther;
			case FleetOrderType.Dock:
				target = (order as DockOrder)?.TargetDock;
				return target != null ? ChatterLines.OrderDock : ChatterLines.OrderOther;
			case FleetOrderType.ClaimUnit:
				target = (order as ClaimUnitOrder)?.TargetUnit;
				return target != null ? ChatterLines.OrderClaim : ChatterLines.OrderOther;
			case FleetOrderType.Protect:
				target = (order as MoveToOrder)?.Target?.TargetUnit;
				return target != null ? ChatterLines.OrderProtect : ChatterLines.OrderGuard;
			case FleetOrderType.MoveTo:
				MoveToOrder move = order as MoveToOrder;
				if (move != null && !move.CompleteOnReachTarget && move.Target?.TargetUnit != null)
				{
					target = move.Target.TargetUnit;
					return ChatterLines.OrderFollow;
				}
				return ChatterLines.OrderMove;
			case FleetOrderType.MoveToSector:
				return ChatterLines.OrderMove;
			case FleetOrderType.Undock:
				return ChatterLines.OrderUndock;
			case FleetOrderType.Patrol:
			case FleetOrderType.PatrolPath:
				return ChatterLines.OrderPatrol;
			case FleetOrderType.Mine:
				return ChatterLines.OrderMine;
			case FleetOrderType.Scavenge:
				return ChatterLines.OrderScavenge;
			case FleetOrderType.CollectCargo:
				return ChatterLines.OrderCollect;
			case FleetOrderType.AutonomousTrade:
			case FleetOrderType.ManualTrade:
			case FleetOrderType.Trade:
				return ChatterLines.OrderTrade;
			case FleetOrderType.SellCargo:
				return ChatterLines.OrderSell;
			case FleetOrderType.AutonomousTransportPassengers:
				return ChatterLines.OrderPassengers;
			case FleetOrderType.ManualRepair:
			case FleetOrderType.RepairAtNearest:
				return ChatterLines.OrderRepair;
			case FleetOrderType.Rearm:
			case FleetOrderType.ManualRearm:
			case FleetOrderType.RearmAtNearest:
				return ChatterLines.OrderRearm;
			case FleetOrderType.RTB:
				return ChatterLines.OrderReturn;
			case FleetOrderType.Explore:
			case FleetOrderType.ExploreSector:
				return ChatterLines.OrderExplore;
			case FleetOrderType.EnterWormhole:
				return ChatterLines.OrderWormhole;
			case FleetOrderType.JoinFleet:
				return ChatterLines.OrderJoin;
			case FleetOrderType.BuildStation:
				return ChatterLines.OrderBuild;
			case FleetOrderType.WaitForAutoRepair:
				return ChatterLines.OrderWaitRepair;
			default:
				return ChatterLines.OrderOther;
			}
		}

		/// <summary>A ship went into or came out of a hangar.</summary>
		public static void HangarChanged(Unit ship, UnitHangarBay oldBay, UnitHangarBay newBay)
		{
			// Only a real dock or undock, not a move between bays.
			if ((oldBay == null) == (newBay == null) || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient
				|| ship == null || !ship.IsValidAndNotDestroyed || ship.UnitType != UnitType.Ship)
			{
				return;
			}
			bool docked = newBay != null;
			UnitHangar hangar = docked ? newBay.Hangar : oldBay.Hangar;
			Unit station = hangar != null && hangar.UnitComponents != null ? hangar.UnitComponents.Unit : null;
			Unit aboard = PlayerStation;
			if (station == null || station.UnitType != UnitType.Station || (aboard != null && station != aboard) || !CanHear(station))
			{
				return;
			}
			SpeechModel speech = GetSpeechModel();
			Person controller = GetController(station);
			if (speech == null || IsBusy(speech) || !CanTalk(controller) || IsSpeaking(controller))
			{
				return;
			}
			if (ship.IsPlayerCurrentUnit)
			{
				string[] toPlayer = docked ? ChatterLines.PlayerDocked : ChatterLines.PlayerUndocked;
				Person player = EngineASX.Instance.LocalPlayer.Person;
				if (!RollEgg() || !StartEgg(speech, controller, player, ChatterLines.GetEggs(toPlayer), station: station))
				{
					Add(speech, controller, Address(Pick(toPlayer), player), 0.3f);
				}
				return;
			}
			// A docked ship is not on the scanner itself, so hearing the station is enough.
			Person pilot = ship.Components != null ? ship.Components.PilotPerson : null;
			if (pilot == controller || !HasVoice(pilot) || IsSpeaking(pilot))
			{
				return;
			}
			AddExchange(speech, pilot, controller, docked ? ChatterLines.Docked : ChatterLines.Undocked, station);
		}

		// "ship's call|station's answer"
		private static void AddExchange(SpeechModel speech, Person caller, Person controller, string[] lines, Unit station)
		{
			// StartEgg applies the same faction and actual-rank checks used by every paired egg.
			if (RollEgg() && StartEgg(speech, caller, controller, ChatterLines.GetEggs(lines), station: station))
			{
				return;
			}
			string[] parts = Pick(lines).Replace("{station}", station.GetFriendlyName())
				.Replace("{ship}", caller.CurrentUnit.GetFriendlyName())
				.Split('|');
			object conversation = new Talk();
			Add(speech, caller, parts[0], 0.3f, conversation);
			Add(speech, controller, parts[1], ReplyDelay, conversation);
		}

		private static bool RollEgg()
		{
			return eggTurns == null && Time.time >= nextEggTime && Random.value < EggChance;
		}

		// Picks an egg that suits who is talking and starts it. The first speaker has already been checked.
		private static bool StartEgg(SpeechModel speech, Person first, Person second, string[] eggs, Unit station = null, Unit target = null)
		{
			if (eggs == null)
			{
				return false;
			}
			bool firstIsJunior = false;
			bool secondIsJunior = false;
			if (second != null)
			{
				if (second == first)
				{
					return false;
				}
				if (first.IsLocalPlayer)
				{
					if (second.Faction == null || !second.Faction.IsPlayerFaction)
					{
						return false;
					}
					secondIsJunior = true;
				}
				else if (second.IsLocalPlayer)
				{
					if (first.Faction == null || !first.Faction.IsPlayerFaction)
					{
						return false;
					}
					firstIsJunior = true;
				}
				else
				{
					if (first.Faction == null || first.Faction != second.Faction)
					{
						return false;
					}
					int rankDifference = PilotSeniority.GetStep(first) - PilotSeniority.GetStep(second);
					if (rankDifference == 0)
					{
						return false;
					}
					firstIsJunior = rankDifference < 0;
					secondIsJunior = rankDifference > 0;
				}
				if (second.IsLocalPlayer)
				{
					if (IsSpeaking(second))
					{
						Debug.LogWarning("Could not join Easter egg: the local player already has a speech request.", second);
						return false;
					}
				}
				else if (!CanJoin(second) || IsSpeaking(second))
				{
					second = null;
				}
			}
			string picked = null;
			int count = 0;
			foreach (string egg in eggs)
			{
				bool junior = egg.StartsWith("J:", System.StringComparison.Ordinal);
				bool senior = egg.StartsWith("S:", System.StringComparison.Ordinal);
				if ((junior && !firstIsJunior) || (senior && !secondIsJunior) || (second == null && egg.IndexOf('|') >= 0))
				{
					continue;
				}
				count++;
				if (Random.Range(0, count) == 0)
				{
					picked = junior || senior ? egg.Substring(2) : egg;
				}
			}
			if (picked == null)
			{
				return false;
			}
			Person boss = secondIsJunior ? first : second;
			Person rookie = secondIsJunior ? second : first;
			if (boss != null)
			{
				picked = picked.Replace("{senior_pet}", boss.IsMale ? "daddy" : "mommy")
					.Replace("{junior_pet}", rookie.IsMale ? "boy" : "girl")
					.Replace("{title}", boss.Title)
					.Replace("{pronounce}", boss.Honorific)
					.Replace("{rank}", boss.IsLocalPlayer ? boss.Title : PilotSeniority.GetRankName(boss));
			}
			if (station != null)
			{
				picked = picked.Replace("{station}", station.GetFriendlyName()).Replace("{ship}", first.CurrentUnit.GetFriendlyName());
			}
			if (target != null)
			{
				picked = picked.Replace("{target}", target.GetFriendlyName());
			}
			eggTurns = picked.Split('|');
			eggTurn = 0;
			eggFirst = first;
			eggSecond = second;
			eggSpeech = speech;
			eggConversation = new Talk();
			nextEggTime = Time.time + EggCooldown;
			PlayEggTurn(0.3f);
			return true;
		}

		// The speech model keeps one line per pilot, so turns are added one at a time as they come due.
		private static void PlayEggTurn(float delay)
		{
			Person speaker = (eggTurn & 1) == 0 ? eggFirst : eggSecond;
			if (!EngineASX.LoadedAndReady || eggSpeech == null || eggSpeech != GetSpeechModel() || !CanJoin(speaker))
			{
				EndEgg();
				return;
			}
			eggSpeech.RemoveRequestsFromPilot(speaker);
			SpeechModel.SpeechRequest request = Add(eggSpeech, speaker, eggTurns[eggTurn], delay, eggConversation);
			// Outlasts the wait for the answer, so the bubble does not blink out between turns.
			request.Timeout = request.ShowTime + EggTurnSeconds + 1f;
			eggTurn++;
			if (eggTurn < eggTurns.Length)
			{
				instance.Invoke(nameof(NextEggTurn), delay + EggTurnSeconds);
			}
			else
			{
				EndEgg();
			}
		}

		private void NextEggTurn()
		{
			if (eggTurns != null)
			{
				PlayEggTurn(0f);
			}
		}

		private static void EndEgg()
		{
			eggTurns = null;
			eggFirst = null;
			eggSecond = null;
			eggSpeech = null;
			eggConversation = null;
			instance.CancelInvoke(nameof(NextEggTurn));
		}

		// The local player is a valid speaker independently of NPC ship and voice components.
		private static bool CanJoin(Person pilot)
		{
			if (pilot == null)
			{
				return false;
			}
			if (pilot.IsLocalPlayer)
			{
				return true;
			}
			return pilot.Faction != null && pilot.CurrentUnit != null && pilot.CurrentUnit.Components != null
				&& HasVoice(pilot) && (pilot.CurrentUnit.Components.IsDocked || CanHear(pilot.CurrentUnit));
		}

		private void IdleTick()
		{
			// Broad mode does not wait between conversations, only for room.
			if ((!SpeechModel.Broad && Time.time < nextIdleTime) || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient
				|| PlayerStation != null)
			{
				return;
			}
			if (nextIdleTime <= 0f)
			{
				nextIdleTime = Time.time + Random.Range(MinInterval, MaxInterval);
				return;
			}
			SpeechModel speech = GetSpeechModel();
			Sector sector = EngineASX.Instance.ActiveSector;
			if (speech == null || sector == null || IsBusy(speech))
			{
				return;
			}
			Person speaker = PickPilotInSector(sector, null, null);
			if (speaker == null)
			{
				return;
			}
			nextIdleTime = Time.time + Random.Range(MinInterval, MaxInterval);

			if (Random.value < StrangerChance && HailStranger(speech, sector, speaker))
			{
				return;
			}

			string[] idle = GetIdleLines(speaker);
			if (RollEgg())
			{
				Person other = PickPilotInSector(sector, speaker.Faction, speaker);
				if (StartEgg(speech, speaker, other, ChatterLines.GetEggs(idle)))
				{
					return;
				}
			}

			// "line|answer|answer to a superior": someone else of the same faction answers.
			string[] parts = Pick(idle).Split('|');
			object conversation = new Talk();
			Add(speech, speaker, parts[0], 0.3f, conversation);
			if (parts.Length > 1)
			{
				Person responder = PickPilotInSector(sector, speaker.Faction, speaker);
				if (responder != null)
				{
					AddReply(speech, speaker, responder, parts, conversation);
				}
			}
		}

		// Another chain of command: rank is only a courtesy, so there is no junior or senior answer.
		private static bool HailStranger(SpeechModel speech, Sector sector, Person speaker)
		{
			Person other = PickPilotInSector(sector, null, speaker, strangerTo: speaker.Faction);
			if (other == null)
			{
				return false;
			}
			// "hail|answer"; placeholders describe whoever is being spoken to.
			string[] parts = Pick(ChatterLines.Strangers).Split('|');
			object conversation = new Talk();
			Add(speech, speaker, Address(parts[0], other), 0.3f, conversation);
			if (parts.Length > 1)
			{
				Add(speech, other, Address(parts[1], speaker), ReplyDelay, conversation);
			}
			return true;
		}

		// Enemies within range of each other, the player's ship included, curse at one another.
		private void TauntTick()
		{
			if (Time.time < nextTauntTime || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient || PlayerStation != null)
			{
				return;
			}
			SpeechModel speech = GetSpeechModel();
			Sector sector = EngineASX.Instance.ActiveSector;
			if (speech == null || sector == null || IsBusy(speech))
			{
				return;
			}
			var units = sector.GetUnitsByType(UnitType.Ship);
			if (units == null)
			{
				return;
			}
			Person speaker = null;
			Person target = null;
			int count = 0;
			foreach (Unit unit in units)
			{
				if (unit == null || !unit.IsValidAndNotDestroyed || unit.Components == null || unit.Components.IsDocked)
				{
					continue;
				}
				Person pilot = unit.Components.PilotPerson;
				if (!CanTalk(pilot) || IsSpeaking(pilot))
				{
					continue;
				}
				Person enemy = FindNearestEnemy(units, pilot);
				if (enemy == null)
				{
					continue;
				}
				count++;
				if (Random.Range(0, count) == 0)
				{
					speaker = pilot;
					target = enemy;
				}
			}
			// Looking costs the same whether or not anyone is found, so wait either way.
			nextTauntTime = Time.time + Random.Range(MinTauntInterval, MaxTauntInterval);
			if (speaker == null)
			{
				return;
			}
			bool outlaw = (speaker.Faction.FactionType & (FactionType.Outlaw | FactionType.Bandit)) != 0;
			// "taunt|comeback"
			string[] lines = ChatterLines.Taunts;
			if (outlaw)
			{
				lines = HasCargo(target.CurrentUnit) && Random.value < 0.5f ? ChatterLines.OutlawDemands : ChatterLines.OutlawTaunts;
			}
			else if ((speaker.Faction.FactionType & (FactionType.Trader | FactionType.Miner | FactionType.Scavenger)) != 0)
			{
				lines = ChatterLines.WaryWarnings;
			}
			string[] parts = Pick(lines).Split('|');
			object conversation = new Talk();
			Add(speech, speaker, Address(parts[0], target), 0.3f, conversation);
			// The player speaks for themselves.
			if (parts.Length > 1 && CanTalk(target) && !IsSpeaking(target))
			{
				Add(speech, target, Address(parts[1], speaker), ReplyDelay, conversation);
			}
		}

		private static Person FindNearestEnemy(System.Collections.Generic.List<Unit> units, Person pilot)
		{
			Unit from = pilot.CurrentUnit;
			Person nearest = null;
			float best = TauntRange;
			foreach (Unit unit in units)
			{
				if (unit == null || unit == from || !unit.IsValidAndNotDestroyed || unit.Components == null || unit.Components.IsDocked)
				{
					continue;
				}
				Person other = unit.Components.PilotPerson;
				if (other == null || other.Faction == null || !AreHostile(pilot.Faction, other.Faction))
				{
					continue;
				}
				float distance = Maths.GetDistanceIgnoreY(from.SectorPosition, unit.SectorPosition);
				if (distance < best && CanHear(unit))
				{
					best = distance;
					nearest = other;
				}
			}
			return nearest;
		}

		private static bool AreHostile(Faction a, Faction b)
		{
			return a != b && (a.IsHostileToOrAlwaysHostileTo(b) || b.IsHostileToOrAlwaysHostileTo(a));
		}

		private static string Address(string line, Person addressee)
		{
			Faction faction = addressee.Faction;
			string rank = addressee.IsLocalPlayer ? addressee.Title : PilotSeniority.GetRankName(addressee);
			return line.Replace("{title}", addressee.Title)
				.Replace("{pronounce}", addressee.Honorific)
				.Replace("{rank}", rank)
				.Replace("{faction}", faction.IsFreelancer ? "independent" : faction.GetShortNameElseLong());
		}

		// Nobody talks casually back to someone above them.
		private static void AddReply(SpeechModel speech, Person speaker, Person responder, string[] parts, object conversation)
		{
			if (!IsJunior(responder, speaker))
			{
				Add(speech, responder, parts[1], ReplyDelay, conversation);
			}
			else if (parts.Length > 2)
			{
				string reply = parts[2].Replace("{title}", speaker.Title).Replace("{pronounce}", speaker.Honorific).Replace("{rank}", PilotSeniority.GetRankName(speaker));
				Add(speech, responder, reply, ReplyDelay, conversation);
			}
		}

		private static bool IsJunior(Person pilot, Person other)
		{
			Person leader = pilot.Faction.LeaderPerson;
			if (pilot == leader)
			{
				return false;
			}
			return other == leader || PilotSeniority.GetStep(pilot) < PilotSeniority.GetStep(other);
		}

		// Ships near a station call its controller and get an answer, or the controller speaks to all traffic.
		private void StationTick()
		{
			if ((!SpeechModel.Broad && Time.time < nextStationTime) || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient)
			{
				return;
			}
			if (nextStationTime <= 0f)
			{
				nextStationTime = Time.time + Random.Range(MinStationInterval, MaxStationInterval);
				return;
			}
			SpeechModel speech = GetSpeechModel();
			Sector sector = EngineASX.Instance.ActiveSector;
			if (speech == null || sector == null || IsBusy(speech))
			{
				return;
			}
			// Aboard a station only its own radio is shown, so only it talks.
			Unit aboard = PlayerStation;
			Person controller;
			if (aboard != null)
			{
				controller = GetController(aboard);
				if (!CanTalk(controller) || IsSpeaking(controller))
				{
					return;
				}
			}
			else
			{
				controller = PickController(sector);
			}
			if (controller == null)
			{
				return;
			}
			nextStationTime = Time.time + Random.Range(MinStationInterval, MaxStationInterval);

			Unit station = controller.CurrentUnit;
			Person caller = PickPilotInSector(sector, null, controller, station);
			if (caller == null)
			{
				if (Time.time >= nextAnnouncementTime)
				{
					nextAnnouncementTime = Time.time + AnnouncementInterval;
					string[] announcements = GetAnnouncements(sector, station);
					if (!RollEgg() || !StartEgg(speech, controller, null, ChatterLines.GetEggs(announcements), station: station))
					{
						Add(speech, controller, Pick(announcements).Replace("{station}", station.GetFriendlyName()), 0.3f);
					}
				}
				return;
			}
			Unit ship = caller.CurrentUnit;
			string[] lines = ChatterLines.PassingCalls;
			if (IsInbound(ship, station))
			{
				nextDockCall[caller.UniqueId] = Time.time + DockCallCooldown;
				lines = GetDockLines(ship, station, caller.Faction);
			}
			AddExchange(speech, caller, controller, lines, station);
		}

		// Whether the ship's current flight path ends in this station's dock.
		private static bool IsInbound(Unit ship, Unit station)
		{
			Fleet fleet = ship.GetFleet();
			if (fleet == null)
			{
				return false;
			}
			var target = fleet.NavTarget;
			return target.IsActive && target.TargetSectorObject == station && target.waypoints.Count > 0
				&& target.waypoints[target.waypoints.Count - 1].TargetType == WorldNavpointTargetType.Dock;
		}

		private static string[] GetDockLines(Unit ship, Unit station, Faction faction)
		{
			if (station.Faction != null && station.Faction != faction && !station.Faction.RequestDock(station, faction))
			{
				return ChatterLines.DockRefused;
			}
			if (IsHangarFull(station))
			{
				return ChatterLines.DockBaysFull;
			}
			if (station.UnitClass.HasRepairFacilities && IsDamaged(ship))
			{
				return ChatterLines.DockRequestsDamaged;
			}
			if (HasCargo(ship) && Random.value < 0.5f)
			{
				return ChatterLines.DockRequestsCargo;
			}
			return ChatterLines.DockRequests;
		}

		private static string[] GetAnnouncements(Sector sector, Unit station)
		{
			var units = sector.GetUnitsByType(UnitType.Ship);
			if (units != null)
			{
				foreach (Unit unit in units)
				{
					if (unit != null && unit.IsValidAndNotDestroyed && unit.Components != null && !unit.Components.IsDocked
						&& unit.Faction != null && station.IsHostileTo(unit.Faction)
						&& Maths.GetDistanceIgnoreY(unit.SectorPosition, station.SectorPosition) <= TrafficRange + station.Radius
						// The warning must not give away a ship that is cloaked from the player.
						&& CanHear(unit))
					{
						return ChatterLines.AnnounceHostiles;
					}
				}
			}
			if (IsHangarFull(station))
			{
				return ChatterLines.AnnounceBaysFull;
			}
			if (station.UnitClass.HasRepairFacilities && Random.value < 0.3f)
			{
				return ChatterLines.AnnounceRepairs;
			}
			return ChatterLines.StationAnnouncements;
		}

		private static bool IsHangarFull(Unit station)
		{
			return station.Components.HangarComponent != null && station.Components.HangarComponent.IsFull;
		}

		private static bool IsDamaged(Unit unit)
		{
			return unit.Destructable != null && unit.Destructable.HealthNormalized < 0.5f;
		}

		private static bool HasCargo(Unit unit)
		{
			return unit != null && unit.CargoBayComponent != null && unit.CargoBayComponent.HasTradableCargos();
		}

		private static Person PickController(Sector sector)
		{
			var stations = sector.GetUnitsByType(UnitType.Station);
			if (stations == null)
			{
				return null;
			}
			Person picked = null;
			int count = 0;
			foreach (Unit station in stations)
			{
				Person controller = GetController(station);
				if (!CanTalk(controller) || IsSpeaking(controller))
				{
					continue;
				}
				count++;
				if (Random.Range(0, count) == 0)
				{
					picked = controller;
				}
			}
			return picked;
		}

		// Your stations always have a pilot; other factions' only if someone is already aboard.
		private static Person GetController(Unit station)
		{
			if (station == null || !station.IsValidAndNotDestroyed || station.Components == null
				|| station.IsUnderConstructionOrDismantling || station.IsMinorStation())
			{
				return null;
			}
			if (station.IsOwnedByPlayer)
			{
				return PlayerPilotRanks.GetPilot(station);
			}
			foreach (Person person in station.Components.Crew)
			{
				if (person != null && person.NpcPilot != null && person.Faction != null && person.Faction == station.Faction
					&& person != person.Faction.LeaderPerson)
				{
					return person;
				}
			}
			return null;
		}

		private static bool IsBusy(SpeechModel speech)
		{
			return !speech.CanStartConversation();
		}

		// A second line from the same pilot would replace their first.
		private static bool IsSpeaking(Person pilot)
		{
			// Between turns an egg's speakers have no line up, but are still spoken for.
			if (eggTurns != null && (pilot == eggFirst || pilot == eggSecond))
			{
				return true;
			}
			SpeechModel speech = GetSpeechModel();
			return speech != null && speech.GetRequestFromPilot(pilot) != null;
		}

		private static SpeechModel GetSpeechModel()
		{
			EngineASX engine = EngineASX.Instance;
			return engine != null && engine.Hud != null ? engine.Hud.SpeechModel : null;
		}

		private static SpeechModel.SpeechRequest Add(SpeechModel speech, Person pilot, string message, float delay, object conversation = null)
		{
			Unit unit = pilot.CurrentUnit;
			string sourceDescription = unit != null ? unit.GetFriendlyName() : pilot.IsLocalPlayer ? "Commander" : null;
			SpeechModel.SpeechRequest request = speech.AddRequest(pilot, sourceDescription, message, delay);
			request.SourceFaction = pilot.Faction;
			request.PlayWhenSourceNull = pilot.IsLocalPlayer && pilot.Sector == null;
			request.Conversation = conversation ?? new Talk();
			return request;
		}

		private static bool CanTalk(Person pilot)
		{
			return HasVoice(pilot) && CanHear(pilot.CurrentUnit);
		}

		// Someone who could speak, whether or not the player is in range to hear.
		private static bool HasVoice(Person pilot)
		{
			return pilot != null && !pilot.IsLocalPlayer && !pilot.IsAutoPilot && pilot.Faction != null
				&& pilot.CurrentUnit != null && pilot.CurrentUnit.Components != null && pilot.IsInActiveSector
				// A station's pilot still works while you are aboard; your own ship stays quiet.
				&& (!pilot.CurrentUnit.IsPlayerCurrentUnit || pilot.CurrentUnit.UnitType == UnitType.Station);
		}

		// A random pilot the player can hear, without building a list.
		private static Person PickPilotInSector(Sector sector, Faction faction, Person except, Unit station = null, Faction strangerTo = null)
		{
			var units = sector.GetUnitsByType(UnitType.Ship);
			if (units == null)
			{
				return null;
			}
			Person picked = null;
			Person inbound = null;
			int count = 0;
			int inboundCount = 0;
			foreach (Unit unit in units)
			{
				if (unit == null || !unit.IsValidAndNotDestroyed || unit.Components == null || unit.Components.IsDocked)
				{
					continue;
				}
				Person pilot = unit.Components.PilotPerson;
				if (pilot == except || (faction != null && (pilot == null || pilot.Faction != faction)) || !CanTalk(pilot) || IsSpeaking(pilot))
				{
					continue;
				}
				// Someone from another faction who is not an enemy.
				if (strangerTo != null && (pilot.Faction == strangerTo || AreHostile(pilot.Faction, strangerTo)
					|| Maths.GetDistanceIgnoreY(unit.SectorPosition, except.CurrentUnit.SectorPosition) > TauntRange))
				{
					continue;
				}
				if (station != null && (station.IsHostileTo(pilot.Faction)
					|| Maths.GetDistanceIgnoreY(unit.SectorPosition, station.SectorPosition) > TrafficRange + station.Radius))
				{
					continue;
				}
				Fleet fleet = unit.GetFleet();
				if (fleet != null && fleet.InCombat)
				{
					continue;
				}
				if (station != null && IsInbound(unit, station))
				{
					// Already asked: stay quiet rather than claim to be just passing.
					if (nextDockCall.TryGetValue(pilot.UniqueId, out float next) && Time.time < next)
					{
						continue;
					}
					inboundCount++;
					if (Random.Range(0, inboundCount) == 0)
					{
						inbound = pilot;
					}
					continue;
				}
				count++;
				if (Random.Range(0, count) == 0)
				{
					picked = pilot;
				}
			}
			return inbound ?? picked;
		}

		private static string[] GetIdleLines(Person pilot)
		{
			Unit unit = pilot.CurrentUnit;
			if (IsDamaged(unit))
			{
				return ChatterLines.Damaged;
			}
			if (Random.value < 0.25f)
			{
				return ChatterLines.Anyone;
			}
			FactionType type = pilot.Faction.FactionType;
			if ((type & FactionType.Mercenary) != 0)
			{
				return ChatterLines.Mercenary;
			}
			if ((type & FactionType.BountyHunter) != 0)
			{
				return ChatterLines.BountyHunter;
			}
			if ((type & (FactionType.Outlaw | FactionType.Bandit)) != 0)
			{
				return ChatterLines.Outlaw;
			}
			// Otherwise by what the ship is doing, then by what its faction does.
			Fleet fleet = unit.GetFleet();
			ActiveFleetOrder order = fleet != null ? fleet.ActiveOrder : null;
			if (order is ActiveMineOrder || (order == null && (type & FactionType.Miner) != 0))
			{
				ActiveMineOrder mine = order as ActiveMineOrder;
				return mine != null && mine.State == ActiveMineOrderState.Mining ? ChatterLines.MiningNow : ChatterLines.Miner;
			}
			if (order is ActiveScavengeOrder || (order == null && (type & FactionType.Scavenger) != 0))
			{
				return ChatterLines.Scavenger;
			}
			if (order is ActiveTradeOrder || order is ActiveAutonomousTradeOrder || (order == null && (type & FactionType.Trader) != 0))
			{
				return HasCargo(unit) ? ChatterLines.TraderLoaded : ChatterLines.Trader;
			}
			if (order is ActivePatrolOrder || (order == null && (type & FactionType.Empire) != 0))
			{
				return fleet != null && fleet.PilotCount > 1 && Random.value < 0.4f ? ChatterLines.PatrolGroup : ChatterLines.Patrol;
			}
			return ChatterLines.Anyone;
		}

		private static string Pick(string[] lines)
		{
			return lines[Random.Range(0, lines.Length)];
		}
	}
}
