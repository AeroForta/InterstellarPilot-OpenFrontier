using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Engine.AI.ActiveOrders;
using OpenFrontier.IP.Engine.Dialog;
using OpenFrontier.IP.Engine.Factions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// Speech written in code, for the player's sector: idle radio talk, full cargo holds and
	/// pilots bumping into their superiors. Edit the lines in ChatterLines.cs.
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
			GameObject gameObject = new GameObject(nameof(Chatter));
			DontDestroyOnLoad(gameObject);
			// Cheap check every few seconds rather than every frame.
			Chatter chatter = gameObject.AddComponent<Chatter>();
			chatter.InvokeRepeating(nameof(IdleTick), 5f, 3f);
			chatter.InvokeRepeating(nameof(StationTick), 6.5f, 3f);
			chatter.InvokeRepeating(nameof(TauntTick), 7.2f, 3f);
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
			Person leader = faction.LeaderPerson;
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
				if (Say(pilot, message))
				{
					nextBumpTime = Time.time + BumpCooldown;
				}
			}
		}

		private void IdleTick()
		{
			// Broad mode does not wait between conversations, only for room.
			if ((!SpeechModel.Broad && Time.time < nextIdleTime) || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient)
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

			// "line|answer|answer to a superior": someone else of the same faction answers.
			string[] parts = Pick(GetIdleLines(speaker)).Split('|');
			object conversation = new object();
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
			object conversation = new object();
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
			if (Time.time < nextTauntTime || !EngineASX.LoadedAndReady || Authority.IsThisCopyAClient)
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
			string[] parts = Pick(outlaw ? ChatterLines.OutlawTaunts : ChatterLines.Taunts).Split('|');
			object conversation = new object();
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
			Person controller = PickController(sector);
			if (controller == null)
			{
				return;
			}
			nextStationTime = Time.time + Random.Range(MinStationInterval, MaxStationInterval);

			Unit station = controller.CurrentUnit;
			Person caller = PickPilotInSector(sector, null, controller, station);
			if (caller == null)
			{
				Add(speech, controller, Pick(ChatterLines.StationAnnouncements).Replace("{station}", station.GetFriendlyName()), 0.3f);
				return;
			}
			// "ship's call|station's answer"
			string[] parts = Pick(ChatterLines.StationCalls)
				.Replace("{station}", station.GetFriendlyName())
				.Replace("{ship}", caller.CurrentUnit.GetFriendlyName())
				.Split('|');
			object conversation = new object();
			Add(speech, caller, parts[0], 0.3f, conversation);
			Add(speech, controller, parts[1], ReplyDelay, conversation);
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
			SpeechModel speech = GetSpeechModel();
			return speech != null && speech.GetRequestFromPilot(pilot) != null;
		}

		private static SpeechModel GetSpeechModel()
		{
			EngineASX engine = EngineASX.Instance;
			return engine != null && engine.Hud != null ? engine.Hud.SpeechModel : null;
		}

		private static void Add(SpeechModel speech, Person pilot, string message, float delay, object conversation = null)
		{
			SpeechModel.SpeechRequest request = speech.AddRequest(pilot, pilot.CurrentUnit.GetFriendlyName(), message, delay);
			request.SourceFaction = pilot.Faction;
			request.Conversation = conversation;
		}

		private static bool CanTalk(Person pilot)
		{
			return pilot != null && !pilot.IsLocalPlayer && !pilot.IsAutoPilot && pilot.Faction != null
				&& pilot.CurrentUnit != null && pilot.CurrentUnit.Components != null && pilot.IsInActiveSector
				// A station's pilot still works while you are aboard; your own ship stays quiet.
				&& (!pilot.CurrentUnit.IsPlayerCurrentUnit || pilot.CurrentUnit.UnitType == UnitType.Station)
				&& CanHear(pilot.CurrentUnit);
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
			int count = 0;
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
				if (strangerTo != null && (pilot.Faction == strangerTo || AreHostile(pilot.Faction, strangerTo)))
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
				count++;
				if (Random.Range(0, count) == 0)
				{
					picked = pilot;
				}
			}
			return picked;
		}

		private static string[] GetIdleLines(Person pilot)
		{
			Unit unit = pilot.CurrentUnit;
			if (unit.Destructable != null && unit.Destructable.HealthNormalized < 0.5f)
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
				return ChatterLines.Miner;
			}
			if (order is ActiveScavengeOrder || (order == null && (type & FactionType.Scavenger) != 0))
			{
				return ChatterLines.Scavenger;
			}
			if (order is ActiveTradeOrder || order is ActiveAutonomousTradeOrder || (order == null && (type & FactionType.Trader) != 0))
			{
				return ChatterLines.Trader;
			}
			if (order is ActivePatrolOrder || (order == null && (type & FactionType.Empire) != 0))
			{
				return ChatterLines.Patrol;
			}
			return ChatterLines.Anyone;
		}

		private static string Pick(string[] lines)
		{
			return lines[Random.Range(0, lines.Length)];
		}
	}
}
