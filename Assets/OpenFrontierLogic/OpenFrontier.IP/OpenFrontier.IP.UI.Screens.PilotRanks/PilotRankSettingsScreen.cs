using System.Collections.Generic;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.SavedGames.V2.Model;
using OpenFrontier.IP.UI.Screens.EnterNumber;
using OpenFrontier.IP.UI.Screens.RenameUnit;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	/// <summary>Where the player names their pilot ranks and sets the kills each one needs.</summary>
	public class PilotRankSettingsScreen : EngineScreen
	{
		private const int NameMaxChars = 20;

		public PilotRankList RankList;

		public Button AddButton;

		public Button RenameButton;

		public Button KillsButton;

		public Button RemoveButton;

		public Button ResetButton;

		public Button OkButton;

		private Faction faction;

		private List<ModelPilotRankLevel> levels;

		public void Show(Faction playerFaction)
		{
			faction = playerFaction;
			Reload(null);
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
			RankList.SelectedItemChanged += (list, oldItem, newItem) => RefreshButtons();
		}

		private void Reload(ModelPilotRankLevel select)
		{
			levels = PlayerPilotRanks.GetLevels(faction);
			RankList.SetItems(levels);
			RankList.FirstSelectedItem = select ?? RankList.FirstSelectedItem ?? levels[0];
			RankList.RefreshAllItems();
			RefreshButtons();
		}

		private void RefreshButtons()
		{
			ModelPilotRankLevel selected = RankList.FirstSelectedItem;
			AddButton.interactable = levels.Count < PlayerPilotRanks.MaxLevels;
			RenameButton.interactable = selected != null;
			// Everyone starts at the first rank, so it has no kill target.
			KillsButton.interactable = selected != null && levels.IndexOf(selected) > 0;
			RemoveButton.interactable = selected != null && levels.Count > 1;
		}

		private void AddButtonClick()
		{
			if (levels.Count < PlayerPilotRanks.MaxLevels)
			{
				ModelPilotRankLevel level = new ModelPilotRankLevel { Name = "Rank " + (levels.Count + 1), Kills = levels[levels.Count - 1].Kills + 5 };
				levels.Add(level);
				Reload(level);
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
					Reload(level);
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
					Reload(level);
				}
			}, "Kills needed for " + level.Name, screen =>
			{
				screen.Min = 0;
				screen.Max = 999999;
			});
		}

		private void RemoveButtonClick()
		{
			int index = levels.IndexOf(RankList.FirstSelectedItem);
			if (index < 0 || levels.Count <= 1)
			{
				return;
			}
			levels.RemoveAt(index);
			levels[0].Kills = 0;
			// Locked pilots remember a position in the list, so keep those above on the same rank.
			foreach (Person person in faction.People)
			{
				if (person != null && person.LockedRankLevel > index)
				{
					person.LockedRankLevel--;
				}
			}
			Reload(levels[Mathf.Min(index, levels.Count - 1)]);
		}

		private void ResetButtonClick()
		{
			faction.PilotRankLevels = PlayerPilotRanks.CreateDefaultLevels(faction);
			RankList.FirstSelectedItem = null;
			Reload(null);
		}
	}
}
