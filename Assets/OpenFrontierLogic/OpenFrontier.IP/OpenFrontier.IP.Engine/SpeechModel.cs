using System;
using System.Collections.Generic;
using OpenFrontier.IP.Engine.Dialog;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.UI;
using OpenFrontier.IP.UI.InGameMenu;
using OpenFrontier.IP.UI.Screens.Hud;
using OpenFrontier.Unity.Utils;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace OpenFrontier.IP.Engine
{
	public class SpeechModel : MonoBehaviour
	{
		[Serializable]
		public class SpeechRequest
		{
			public bool AllowSkip;

			public DialogEvent DialogEvent;

			public bool Expires = true;

			public bool IsImportant = true;

			public float RequestTime;

			public float ShowTime;

			public Person SourcePerson;

			public Unit SourceUnit;

			public UnitClass SourceUnitClass;

			public Faction SourceFaction;

			public bool PlayWhenSourceNull;

			public string SourcePilotText;

			public string SourceText;

			public string Text;

			public float Timeout;

			// Lines sharing this belong to one conversation; null for a line on its own.
			public object Conversation;

			public object ConversationKey => Conversation ?? this;

			public bool ShowTimeElapsed => Time.time > ShowTime;

			public float GetDistanceFromSource(HudScreen hud)
			{
				if (SourcePerson != null)
				{
					return Vector3.Distance(hud.PlayerUnit.transform.position, SourcePerson.transform.position);
				}
				return 0f;
			}

			public bool CanShow()
			{
				return Time.time > ShowTime;
			}

			public bool IsValid()
			{
				if (!(SourcePerson != null) || !(SourcePerson.Sector != null))
				{
					return PlayWhenSourceNull;
				}
				return true;
			}
		}

		// One stacked bubble of Broad mode, a copy of DialogRoot.
		private class FeedEntry
		{
			public RectTransform Root;

			public Text Pilot;

			public Text Source;

			public Text Message;

			public Image Icon;

			public Button Dismiss;

			public SpeechRequest Request;

			public string ShownText;

			// Null while the place is free.
			public object Conversation;
		}

		private const string BroadPrefsKey = "SpeechBroad";

		private const int MaxFeedPlaces = 6;

		// Room for a heading and a message of up to three lines.
		private const float FeedPlaceHeight = 140f;

		// Space kept free at the top of the screen for the status bar.
		private const float FeedTopMargin = 90f;

		private static int broad = -1;

		/// <summary>Whether several conversations are shown at once. Remembered on this device.</summary>
		public static bool Broad
		{
			get
			{
				if (broad < 0)
				{
					broad = PlayerPrefs.GetInt(BroadPrefsKey, 0);
				}
				return broad == 1;
			}
			set
			{
				broad = value ? 1 : 0;
				PlayerPrefs.SetInt(BroadPrefsKey, broad);
			}
		}

		private readonly List<FeedEntry> feed = new List<FeedEntry>();

		// The same bubbles again, on the docked screen.
		private readonly List<FeedEntry> stationFeed = new List<FeedEntry>();

		private readonly HashSet<object> stationConversations = new HashSet<object>();

		private readonly Dictionary<object, SpeechRequest> latestLines = new Dictionary<object, SpeechRequest>();

		private readonly HashSet<object> waitingConversations = new HashSet<object>();

		private readonly HashSet<object> conversationCount = new HashSet<object>();

		private readonly List<SpeechRequest> newLines = new List<SpeechRequest>();

		private MainMenuController mainMenu;

		private float nextFeedRefreshTime;

		private SpeechRequest activeRequest;

		public float ChangeRequestDist = 0.75f;

		public float DefaultSpeechRangeLower = 300f;

		public float DefaultSpeechRangeUpper = 500f;

		public GameObject DialogRoot;

		public Text DialogSourcePilotLabel;

		public Text DialogSourceLabel;

		public Text DialogTextLabel;

		public Button DismissDialogButton;

		public HudScreen Hud;

		public float MaxDelay = 2f;

		public float MaxMsgDuration = 20f;

		public int MessagesShownCount;

		public float MinDelay = 1f;

		public float MinMsgDuration = 3f;

		public float MsgTimePerChar = 0.2f;

		public float MinRequestShowDuration = 1.5f;

		private Dictionary<int, SpeechRequest> pilotToRequestMap = new Dictionary<int, SpeechRequest>();

		private List<SpeechRequest> requests = new List<SpeechRequest>();

		public GameObject SpeechIndicator;

		private float timeLastDialogRemoved;

		public Image ShipIcon;

		public bool UseAttitudeColors = true;

		public bool IsShowingSpeech => activeRequest != null;

		public SpeechRequest ActiveRequest
		{
			get
			{
				return activeRequest;
			}
			set
			{
				if (activeRequest == value)
				{
					return;
				}
				activeRequest = value;
				if (activeRequest != null)
				{
					MessagesShownCount++;
					if (activeRequest.DialogEvent != null)
					{
						Hud.Eng.NotifyDialogEventMsgShown(activeRequest.DialogEvent);
					}
				}
				DismissDialogButton.gameObject.SetActive(activeRequest != null && activeRequest.AllowSkip);
				UpdateDisplay();
				UpdateVisibility();
				if (activeRequest == null)
				{
					timeLastDialogRemoved = Time.time;
				}
			}
		}

		public float TimeLastDialogRemoved => timeLastDialogRemoved;

		public List<SpeechRequest> Requests => requests;

		public void Start()
		{
			DismissDialogButton.onClick.AddListener(DismissDialogButton_Activated);
			Hud.InGameMenuController.MenuChanged += InGameMenuController_MenuChanged;
			UpdateVisibility();
		}

		public void Update()
		{
			ExpireOldRequests();
			if (activeRequest == null || (!activeRequest.IsImportant && Time.time - activeRequest.ShowTime > MinRequestShowDuration))
			{
				SelectBestRequest();
			}
			if (Time.unscaledTime >= nextFeedRefreshTime)
			{
				nextFeedRefreshTime = Time.unscaledTime + 1f;
				RefreshFeed();
			}
		}

		// Every conversation has a place of its own. Its reply takes over the same bubble, and nothing
		// else moves when a conversation starts or ends.
		private void RefreshFeed()
		{
			UpdateVisibility();
			if (!Broad)
			{
				foreach (FeedEntry entry in feed)
				{
					ClearFeedEntry(entry);
				}
				return;
			}
			FillFeed(feed, (RectTransform)DialogRoot.transform.parent, GetFeedPlaces(), null);
		}

		/// <summary>
		/// Radio while aboard a station: only conversations its controller is part of. The HUD is off then, and
		/// Update with it, so the docked screen calls this every frame.
		/// </summary>
		public void UpdateStationRadio(RectTransform parent, Unit station, float heightShare)
		{
			ExpireOldRequests();
			if (Time.unscaledTime < nextFeedRefreshTime)
			{
				return;
			}
			nextFeedRefreshTime = Time.unscaledTime + 1f;
			// The docked screen was destroyed and took the bubbles with it.
			if (stationFeed.Count > 0 && stationFeed[0].Root == null)
			{
				stationFeed.Clear();
			}
			if (station == null)
			{
				foreach (FeedEntry entry in stationFeed)
				{
					ClearFeedEntry(entry);
				}
				return;
			}
			// One bubble in Focused mode; in Broad as many as fit above the ship panel.
			int places = Broad
				? Mathf.Clamp((int)((parent.rect.height * heightShare - FeedTopMargin) / FeedPlaceHeight), 1, MaxFeedPlaces)
				: 1;
			FillFeed(stationFeed, parent, places, station);
		}

		/// <summary>Redraw on the next call instead of waiting out the second.</summary>
		public void RefreshStationRadioSoon()
		{
			nextFeedRefreshTime = 0f;
		}

		// With a station given, only conversations that station speaks in.
		private void FillFeed(List<FeedEntry> entries, RectTransform parent, int places, Unit station)
		{
			stationConversations.Clear();
			if (station != null)
			{
				foreach (SpeechRequest request in requests)
				{
					if (request.SourceUnit == station)
					{
						stationConversations.Add(request.ConversationKey);
					}
				}
			}

			// The newest line of each conversation that is due.
			latestLines.Clear();
			waitingConversations.Clear();
			foreach (SpeechRequest request in requests)
			{
				object key = request.ConversationKey;
				if (station != null && !stationConversations.Contains(key))
				{
					continue;
				}
				waitingConversations.Add(key);
				if (request.CanShow() && request.IsValid()
					&& (!latestLines.TryGetValue(key, out SpeechRequest shown) || request.ShowTime >= shown.ShowTime))
				{
					latestLines[key] = request;
				}
			}

			foreach (FeedEntry entry in entries)
			{
				if (entry.Conversation == null)
				{
					continue;
				}
				if (latestLines.TryGetValue(entry.Conversation, out SpeechRequest line))
				{
					ShowFeedEntry(entry, line);
					latestLines.Remove(entry.Conversation);
				}
				// An opening line may run out just before its reply is due; the bubble stays for it.
				else if (!waitingConversations.Contains(entry.Conversation))
				{
					ClearFeedEntry(entry);
				}
			}

			// What is left are new conversations, oldest first.
			newLines.Clear();
			newLines.AddRange(latestLines.Values);
			newLines.Sort((a, b) => a.ShowTime.CompareTo(b.ShowTime));
			foreach (SpeechRequest line in newLines)
			{
				int place = FindFreePlace(entries, places);
				if (place < 0)
				{
					break;
				}
				FeedEntry entry = GetFeedEntry(entries, parent, place, station == null);
				entry.Conversation = line.ConversationKey;
				ShowFeedEntry(entry, line);
			}

			// Places hidden behind a menu keep their conversation and come back when it closes.
			for (int i = 0; i < entries.Count; i++)
			{
				entries[i].Root.gameObject.SetActive(entries[i].Conversation != null && i < places);
			}
		}

		private int GetFeedPlaces()
		{
			float height = ((RectTransform)DialogRoot.transform.parent).rect.height - FeedTopMargin - GetMenuHeight();
			return Mathf.Clamp((int)(height / FeedPlaceHeight), 1, MaxFeedPlaces);
		}

		// Below the lowest conversation if there is room, otherwise the highest gap. -1 when full.
		private static int FindFreePlace(List<FeedEntry> entries, int places)
		{
			int lowest = -1;
			for (int i = 0; i < entries.Count && i < places; i++)
			{
				if (entries[i].Conversation != null)
				{
					lowest = i;
				}
			}
			if (lowest + 1 < places)
			{
				return lowest + 1;
			}
			for (int i = 0; i < places; i++)
			{
				if (i >= entries.Count || entries[i].Conversation == null)
				{
					return i;
				}
			}
			return -1;
		}

		private static void ClearFeedEntry(FeedEntry entry)
		{
			entry.Conversation = null;
			entry.Request = null;
			entry.ShownText = null;
			entry.Root.gameObject.SetActive(false);
		}

		/// <summary>Whether Chatter may start another conversation: one at a time, or one per free place in Broad mode.</summary>
		public bool CanStartConversation()
		{
			if (!Broad)
			{
				return requests.Count == 0;
			}
			conversationCount.Clear();
			foreach (SpeechRequest request in requests)
			{
				conversationCount.Add(request.ConversationKey);
			}
			return conversationCount.Count < GetFeedPlaces();
		}

		// How far up the screen the open menu on the left reaches.
		private float GetMenuHeight()
		{
			// The menu button alone, with no menu open.
			float height = 150f;
			if (mainMenu == null)
			{
				mainMenu = Hud.GetComponentInChildren<MainMenuController>(true);
			}
			if (mainMenu != null)
			{
				foreach (Transform menu in mainMenu.transform.parent)
				{
					if (!menu.gameObject.activeInHierarchy)
					{
						continue;
					}
					int buttons = 0;
					foreach (Transform child in menu)
					{
						if (child.gameObject.activeSelf)
						{
							buttons++;
						}
					}
					height = Mathf.Max(height, 84f + 45f * buttons);
				}
			}
			return height;
		}

		private FeedEntry GetFeedEntry(List<FeedEntry> entries, RectTransform parent, int index, bool tapTargets)
		{
			while (entries.Count <= index)
			{
				CreateFeedEntry(entries, parent, tapTargets);
			}
			return entries[index];
		}

		private void CreateFeedEntry(List<FeedEntry> entries, RectTransform parent, bool tapTargets)
		{
			GameObject copy = Instantiate(DialogRoot, parent);
			// The original's click handler would pick the original's speaker.
			foreach (SpeechModelSelector selector in copy.GetComponentsInChildren<SpeechModelSelector>(true))
			{
				Destroy(selector);
			}
			FeedEntry entry = new FeedEntry
			{
				Root = (RectTransform)copy.transform,
				Pilot = FindCopy(copy, DialogSourcePilotLabel),
				Source = FindCopy(copy, DialogSourceLabel),
				Message = FindCopy(copy, DialogTextLabel),
				Icon = FindCopy(copy, ShipIcon),
				Dismiss = FindCopy(copy, DismissDialogButton)
			};
			entry.Root.anchorMin = entry.Root.anchorMax = new Vector2(entry.Root.anchorMin.x, 1f);
			entry.Dismiss.onClick = new Button.ButtonClickedEvent();
			entry.Dismiss.onClick.AddListener(() =>
			{
				if (entry.Request != null)
				{
					RemoveRequest(entry.Request);
					nextFeedRefreshTime = 0f;
				}
			});
			// There is nothing to target from the docked screen.
			if (tapTargets)
			{
				// Tapping a bubble targets whoever is speaking.
				Button button = copy.GetComponent<Button>();
				if (button == null)
				{
					button = copy.AddComponent<Button>();
					button.transition = Selectable.Transition.None;
				}
				button.onClick.AddListener(() =>
				{
					Person person = entry.Request?.SourcePerson;
					if (person != null && person.CurrentUnit != null)
					{
						Hud.CurrentTarget = person.CurrentUnit;
					}
				});
			}
			// The bubble's text starts 71 units above its pivot.
			entry.Root.anchoredPosition = new Vector2(entry.Root.anchoredPosition.x, -(FeedTopMargin + 71f + entries.Count * FeedPlaceHeight));
			copy.SetActive(false);
			entries.Add(entry);
		}

		private static T FindCopy<T>(GameObject copy, T original) where T : Component
		{
			foreach (T component in copy.GetComponentsInChildren<T>(true))
			{
				if (component.name == original.name)
				{
					return component;
				}
			}
			return null;
		}

		private void ShowFeedEntry(FeedEntry entry, SpeechRequest request)
		{
			// Text layout is not free, so only when the bubble changes.
			if (entry.Request == request && entry.ShownText == request.Text)
			{
				return;
			}
			entry.Request = request;
			entry.ShownText = request.Text;
			entry.Pilot.text = request.SourcePilotText;
			entry.Source.text = request.SourceText;
			entry.Message.text = request.Text;
			if (UseAttitudeColors)
			{
				Color color = Hud.Eng.GetFactionHostilityColor(request.SourceFaction, Hud.Eng.LocalFaction);
				entry.Pilot.color = color;
				entry.Source.color = color;
			}
			entry.Icon.sprite = GetShipIconSprite(request.SourceUnitClass);
			entry.Dismiss.gameObject.SetActive(request.AllowSkip);
		}

		public void ClearRequests()
		{
			while (requests.Count > 0)
			{
				RemoveRequest(requests[0]);
			}
		}

		public string GetSourcePilotText(Person sourcePerson, Unit sourceUnit)
		{
			if (sourcePerson != null)
			{
				Faction faction = sourcePerson.Faction;
				string text = null;
				if (string.IsNullOrWhiteSpace(sourcePerson.GetShortNameElseLong()))
				{
					text = ((!(sourceUnit != null)) ? "Pilot" : sourceUnit.GetFriendlyName(shortName: true));
				}
				else
				{
					text = sourcePerson.ShortNameWithShortRank;
				}
				if (faction != null && !faction.IsFreelancer)
				{
					text = text + " (" + faction.GetShortNameElseLong() + ")";
				}
				return text;
			}
			return null;
		}

		public SpeechRequest AddRequest(Person sourcePerson, string message)
		{
			return AddRequest(sourcePerson, null, message);
		}

		public float GetRandomDelay()
		{
			return UnityEngine.Random.Range(MinDelay, MaxDelay);
		}

		public SpeechRequest AddRequest(Person source, string sourceStr, string message)
		{
			float randomDelay = GetRandomDelay();
			return AddRequest(source, sourceStr, message, randomDelay);
		}

		public SpeechRequest AddRequest(Person sourcePerson, string sourceDescription, string message, float delay)
		{
			int key = -1;
			if (sourcePerson != null)
			{
				key = sourcePerson.UniqueId;
			}
			SpeechRequest value = null;
			if (!pilotToRequestMap.TryGetValue(key, out value))
			{
				value = new SpeechRequest();
				requests.Add(value);
			}
			value.RequestTime = Time.time;
			value.Conversation = null;
			value.SourcePerson = sourcePerson;
			if (value.SourcePerson != null)
			{
				value.SourceUnit = sourcePerson.CurrentUnit;
				if (value.SourceUnit != null)
				{
					value.SourceUnitClass = sourcePerson.CurrentUnit.UnitClass;
				}
			}
			if (value.SourceUnit != null && string.IsNullOrWhiteSpace(sourceDescription))
			{
				sourceDescription = value.SourceUnit.GetFriendlyName();
			}
			value.SourcePilotText = GetSourcePilotText(value.SourcePerson, value.SourceUnit);
			value.SourceText = sourceDescription;
			value.Text = message;
			value.Timeout = Time.time + delay + Mathf.Clamp(MsgTimePerChar * (float)(value.SourceText?.Length ?? 0), MinMsgDuration, MaxMsgDuration);
			value.ShowTime = Time.time + delay;
			pilotToRequestMap[key] = value;
			UpdateVisibility();
			return value;
		}

		public SpeechRequest GetRequestFromPilot(Person pilot)
		{
			SpeechRequest value = null;
			if (pilotToRequestMap.TryGetValue(pilot.UniqueId, out value))
			{
				return value;
			}
			return null;
		}

		public void RemoveRequestsFromPilot(Person pilot)
		{
			SpeechRequest value = null;
			if (pilotToRequestMap.TryGetValue(pilot.UniqueId, out value))
			{
				RemoveRequest(value);
			}
		}

		public void RemoveRequestsFromPilotInPast(Person pilot)
		{
			SpeechRequest value = null;
			if (pilotToRequestMap.TryGetValue(pilot.UniqueId, out value) && value.RequestTime < Time.time)
			{
				RemoveRequest(value);
			}
		}

		public void RemoveRequestsFromPilotWhereNotDeathMessage(Person pilot)
		{
			SpeechRequest value = null;
			if (pilotToRequestMap.TryGetValue(pilot.UniqueId, out value) && value.DialogEvent != EngineASX.Instance.DialogEvents.Destroyed)
			{
				RemoveRequest(value);
			}
		}

		private void DismissDialogButton_Activated()
		{
			if (activeRequest != null)
			{
				RemoveRequest(activeRequest);
			}
		}

		private void InGameMenuController_MenuChanged(InGameMenuControllerUI sender, InGameMenuBase oldMenu)
		{
			UpdateVisibility();
		}

		private void UpdateVisibility()
		{
			DialogRoot.gameObject.SetActive(IsShowingSpeech && !Broad);
			SpeechIndicator.gameObject.SetActive(value: false);
		}

		private void SelectBestRequest()
		{
			ActiveRequest = SelectRequest();
		}

		private void ExpireOldRequests()
		{
			for (int i = 0; i < requests.Count; i++)
			{
				SpeechRequest speechRequest = requests[i];
				if (speechRequest.Expires && Time.time > speechRequest.Timeout)
				{
					RemoveRequest(speechRequest);
				}
			}
		}

		private SpeechRequest SelectRequest()
		{
			SpeechRequest result = null;
			float num = float.MaxValue;
			if (activeRequest != null && activeRequest.IsValid())
			{
				float distanceFromSource = activeRequest.GetDistanceFromSource(Hud);
				if (distanceFromSource < DefaultSpeechRangeUpper)
				{
					num = distanceFromSource;
					result = activeRequest;
				}
			}
			float a = num * ChangeRequestDist;
			for (int i = 0; i < requests.Count; i++)
			{
				SpeechRequest speechRequest = requests[i];
				if (speechRequest != activeRequest && speechRequest.CanShow() && speechRequest.IsValid())
				{
					if (speechRequest.IsImportant)
					{
						result = speechRequest;
						break;
					}
					float distanceFromSource2 = speechRequest.GetDistanceFromSource(Hud);
					float num2 = Mathf.Min(a, DefaultSpeechRangeLower);
					if (distanceFromSource2 < num2)
					{
						a = distanceFromSource2;
						result = speechRequest;
					}
				}
			}
			return result;
		}

		private void RemoveRequest(SpeechRequest s)
		{
			if (s.SourcePerson == null)
			{
				pilotToRequestMap.Remove(-1);
			}
			else
			{
				pilotToRequestMap.Remove(s.SourcePerson.UniqueId);
			}
			requests.Remove(s);
			if (s == activeRequest)
			{
				ActiveRequest = null;
			}
		}

		private void UpdateDisplay()
		{
			if (activeRequest != null)
			{
				DialogSourcePilotLabel.text = activeRequest.SourcePilotText;
				DialogSourceLabel.text = activeRequest.SourceText;
				DialogTextLabel.text = activeRequest.Text;
				if (UseAttitudeColors)
				{
					Color factionHostilityColor = Hud.Eng.GetFactionHostilityColor(activeRequest.SourceFaction, Hud.Eng.LocalFaction);
					DialogSourceLabel.color = factionHostilityColor;
					DialogSourcePilotLabel.color = factionHostilityColor;
				}
				ShipIcon.sprite = GetShipIconSprite(activeRequest.SourceUnitClass);
			}
			else
			{
				ShipIcon.sprite = null;
				DialogSourceLabel.text = null;
				DialogTextLabel.text = null;
			}
		}

		private Sprite GetShipIconSprite(UnitClass sourceUnitClass)
		{
			if ((bool)sourceUnitClass)
			{
				return EngineASX.Instance.EngineResources.GetUnitClassIconSpriteOrDefault(sourceUnitClass);
			}
			return null;
		}

		public SpeechRequest RequestSpeech(Person pilot, DialogEvent dialogEvent, CompiledDialogEventHandler eventHandler, float additionalDelay, DialogRequestArguments? args)
		{
			if (GetRequestFromPilot(pilot) == null)
			{
				SpeechRequest speechRequest = null;
				string message = GetMessage(eventHandler, args);
				float randomDelay = Hud.SpeechModel.GetRandomDelay();
				if (pilot.CurrentUnit != null && pilot.CurrentUnit.Components != null)
				{
					speechRequest = AddRequest(pilot, pilot.CurrentUnit.GetFriendlyName(), message, randomDelay + additionalDelay);
				}
				if (pilot != null)
				{
					speechRequest.SourceFaction = pilot.Faction;
				}
				speechRequest.DialogEvent = dialogEvent;
				speechRequest.PlayWhenSourceNull = speechRequest.DialogEvent.PlayWhenSourceNull;
				return speechRequest;
			}
			return null;
		}

		public string GetMessage(CompiledDialogEventHandler dialogEventHandler, DialogRequestArguments? args)
		{
			string text = dialogEventHandler.Messages.GetRandom();
			if (text != null)
			{
				if (args.HasValue && args.Value.KeyValues != null)
				{
					foreach (var keyValue in args.Value.KeyValues)
					{
						text = text.Replace("{" + keyValue.Item1 + "}", keyValue.Item2);
					}
				}
				return text;
			}
			return null;
		}
	}
}
