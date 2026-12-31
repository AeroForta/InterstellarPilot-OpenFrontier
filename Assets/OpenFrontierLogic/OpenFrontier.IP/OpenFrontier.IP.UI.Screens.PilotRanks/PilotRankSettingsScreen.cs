using System;
using System.Collections.Generic;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.SavedGames.V2.Model;
using OpenFrontier.IP.Engine.PilotRankings;
using OpenFrontier.IP.UI.Screens.EnterNumber;
using OpenFrontier.IP.UI.Screens.FactionSettings;
using OpenFrontier.IP.UI.Screens.RenameUnit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	/// <summary>Where the player names their pilot ranks, orders them and sets the kills each one needs.</summary>
	public class PilotRankSettingsScreen : EngineScreen
	{
		private const int NameMaxChars = 32;

		private const int ShortNameMaxChars = 8;

		// The ladder the player starts from when no default has been saved.
		private const string DefaultSystemPath = "prefabs/worlddata/pilotrankingsystems/PilotRankingSystemNavy";

		// Set while editing the ranks for new games instead of a faction's.
		private FactionPreset template;

		public PilotRankList RankList;

		public Button AddButton;

		public Button RenameButton;

		public Button KillsButton;

		public Button RemoveButton;

		public Button ResetButton;

		public Button OkButton;

		private Button numberButton;

		private Button upButton;

		private Button downButton;

		private Button shortNameButton;

		private Button ladderButton;

		private TMP_Text title;

		// Which ladder is being edited: station leaders, or ship pilots.
		private bool station;

		private Faction faction;

		private List<ModelPilotRankLevel> levels;

		public void Show(Faction playerFaction)
		{
			faction = playerFaction;
			template = null;
			station = false;
			RankList.FirstSelectedItem = null;
			ShowLadderName();
			Reload(null);
		}

		public void ShowDefaults()
		{
			faction = null;
			template = FactionPresetIO.LoadDefaultRanks();
			if (template == null)
			{
				template = new FactionPreset { PilotRanks = GameRanks() };
				template.StationRanks = PlayerPilotRanks.Copy(template.PilotRanks);
			}
			station = false;
			RankList.FirstSelectedItem = null;
			ShowLadderName();
			Reload(null);
		}

		private static List<ModelPilotRankLevel> GameRanks()
		{
			return PlayerPilotRanks.CreateDefaultLevels(Resources.Load<PilotRankingSystem>(DefaultSystemPath));
		}

		// After a change. The game's own ladders save with the game, the defaults have their own file.
		private void Edited(ModelPilotRankLevel select)
		{
			if (template != null)
			{
				FactionPresetIO.SaveDefaultRanks(template);
			}
			Reload(select);
		}

		protected override void awake()
		{
			base.awake();
			AddButton.onClick.AddListener(AddButtonClick);
			RenameButton.onClick.AddListener(RenameButtonClick);
			KillsButton.onClick.AddListener(KillsButtonClick);
			RemoveButton.onClick.AddListener(RemoveButtonClick);
			ResetButton.onClick.AddListener(ResetButtonClick);
			OkButton.onClick.AddListener(NavigateBack);
			// A third row above the prefab's two.
			downButton = CreateButtonAbove(AddButton, "Move down", () => MoveSelected(-1));
			numberButton = CreateButtonAbove(RenameButton, "Number", NumberButtonClick);
			upButton = CreateButtonAbove(KillsButton, "Move up", () => MoveSelected(1));
			// A fourth row for the rest.
			shortNameButton = CreateButtonAbove(downButton, "Short name", ShortNameButtonClick);
			ladderButton = CreateButtonAbove(numberButton, "Station ranks", SwitchLadder);
			foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(includeInactive: true))
			{
				if (text.name == "TextScreenTitle")
				{
					title = text;
				}
			}
			RankList.SelectedItemChanged += (list, oldItem, newItem) => RefreshButtons();
		}

		private void SwitchLadder()
		{
			station = !station;
			RankList.FirstSelectedItem = null;
			ShowLadderName();
			Reload(null);
		}

		private void ShowLadderName()
		{
			if (title != null)
			{
				title.text = (template != null ? "Default " : string.Empty) + (station ? "Station Leader Ranks" : "Pilot Ranks");
			}
			ButtonCopy.SetText(ladderButton, station ? "Ship ranks" : "Station ranks");
		}

		private void ShortNameButtonClick()
		{
			ModelPilotRankLevel level = RankList.FirstSelectedItem;
			if (level == null)
			{
				return;
			}
			string current = string.IsNullOrWhiteSpace(level.ShortName) ? level.Name : level.ShortName;
			UIController.Instance.ScreenNavigator.ShowRenameScreen(current.Substring(0, Mathf.Min(current.Length, ShortNameMaxChars)), 1, ShortNameMaxChars, (RenameUnitScreen sender, bool rename, string newName) =>
			{
				if (rename && this != null)
				{
					level.ShortName = newName.Trim();
					Edited(level);
				}
			});
		}

		private static Button CreateButtonAbove(Button source, string text, Action onClick)
		{
			Button button = ButtonCopy.Create(source, source.transform.parent, text, onClick);
			RectTransform rect = (RectTransform)button.transform;
			rect.anchoredPosition += Vector2.up * (rect.sizeDelta.y + 6f);
			return button;
		}

		private void Reload(ModelPilotRankLevel select)
		{
			levels = template == null ? PlayerPilotRanks.GetLevels(faction, station) : station ? template.StationRanks : template.PilotRanks;
			RankList.SetItems(levels);
			RankList.FirstSelectedItem = select ?? RankList.FirstSelectedItem ?? levels[levels.Count - 1];
			RankList.RefreshAllItems();
			RefreshButtons();
		}

		private void RefreshButtons()
		{
			if (levels == null)
			{
				return;
			}
			ModelPilotRankLevel selected = RankList.FirstSelectedItem;
			AddButton.interactable = CanAdd();
			RenameButton.interactable = selected != null;
			shortNameButton.interactable = selected != null;
			// Everyone starts at the first rank, so it has no kill target.
			KillsButton.interactable = selected != null && levels.IndexOf(selected) > 0;
			RemoveButton.interactable = selected != null && levels.Count > 1;
			int index = levels.IndexOf(selected);
			numberButton.interactable = index >= 0;
			upButton.interactable = index >= 0 && index < levels.Count - 1;
			downButton.interactable = index > 0;
		}

		private bool CanAdd()
		{
			return levels[levels.Count - 1].Number < PlayerPilotRanks.MaxNumber;
		}

		// Swaps the selected rank with its neighbour: +1 is the next higher, -1 the next lower.
		private void MoveSelected(int step)
		{
			ModelPilotRankLevel level = RankList.FirstSelectedItem;
			int index = levels.IndexOf(level);
			int other = index + step;
			if (index >= 0 && other >= 0 && other < levels.Count)
			{
				SetNumber(level, levels[other].Number);
				Edited(level);
			}
		}

		private void SetNumber(ModelPilotRankLevel level, int number)
		{
			if (template != null)
			{
				PlayerPilotRanks.Renumber(levels, level, number);
			}
			else
			{
				PlayerPilotRanks.SetNumber(faction, station, level, number);
			}
		}

		private void NumberButtonClick()
		{
			ModelPilotRankLevel level = RankList.FirstSelectedItem;
			if (level == null)
			{
				return;
			}
			UIController.Instance.ScreenNavigator.ShowEnterNumberScreen(level.Number, (EnterNumberScreen sender, bool entered, long? value) =>
			{
				if (entered && value.HasValue && this != null)
				{
					SetNumber(level, (int)value.Value);
					Edited(level);
				}
			}, "Rank number for " + level.Name + " (higher outranks)", screen =>
			{
				screen.Min = 1;
				screen.Max = PlayerPilotRanks.MaxNumber;
			});
		}

		private void AddButtonClick()
		{
			if (CanAdd())
			{
				ModelPilotRankLevel highest = levels[levels.Count - 1];
				ModelPilotRankLevel level = new ModelPilotRankLevel { Name = "Rank " + (highest.Number + 1), Kills = highest.Kills + 5, Number = highest.Number + 1 };
				levels.Add(level);
				Edited(level);
			}
		}

		private void RenameButtonClick()
		{
			ModelPilotRankLevel level = RankList.FirstSelectedItem;
			if (level == null)
			{
				return;
			}
			UIController.Instance.ScreenNavigator.ShowRenameScreen(level.Name, 1, NameMaxChars, (RenameUnitScreen sender, bool rename, string newName) =>
			{
				if (rename && this != null)
				{
					level.Name = newName.Trim();
					level.ShortName = null;
					Edited(level);
				}
			});
		}

		private void KillsButtonClick()
		{
			ModelPilotRankLevel level = RankList.FirstSelectedItem;
			if (level == null)
			{
				return;
			}
			UIController.Instance.ScreenNavigator.ShowEnterNumberScreen(level.Kills, (EnterNumberScreen sender, bool entered, long? value) =>
			{
				if (entered && value.HasValue && this != null)
				{
					level.Kills = (int)value.Value;
					KeepKillsRising(levels.IndexOf(level));
					Edited(level);
				}
			}, "Kills needed for " + level.Name, screen =>
			{
				screen.Min = 0;
				screen.Max = 999999;
			});
		}

		// A higher rank never needs fewer kills than a lower one, or the lower one could not be reached.
		private void KeepKillsRising(int changed)
		{
			for (int i = changed + 1; i < levels.Count; i++)
			{
				levels[i].Kills = Mathf.Max(levels[i].Kills, levels[i - 1].Kills);
			}
			for (int i = changed - 1; i > 0; i--)
			{
				levels[i].Kills = Mathf.Min(levels[i].Kills, levels[i + 1].Kills);
			}
		}

		private void RemoveButtonClick()
		{
			int index = levels.IndexOf(RankList.FirstSelectedItem);
			if (index < 0 || levels.Count <= 1)
			{
				return;
			}
			if (template != null)
			{
				PlayerPilotRanks.RemoveLevel(levels, levels[index]);
			}
			else
			{
				PlayerPilotRanks.Remove(faction, station, levels[index]);
			}
			Edited(levels[Mathf.Min(index, levels.Count - 1)]);
		}

		private void ResetButtonClick()
		{
			if (template == null)
			{
				PlayerPilotRanks.ResetLadder(faction, station);
			}
			else if (station)
			{
				template.StationRanks = GameRanks();
			}
			else
			{
				template.PilotRanks = GameRanks();
			}
			RankList.FirstSelectedItem = null;
			Edited(null);
		}
	}
}
