using System;
using System.Collections.Generic;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.SavedGames.V2.Model;
using TMPro;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	/// <summary>Gives one or several pilots a rank, and says whether kills may change it.</summary>
	public class PilotRankSelectScreen : EngineScreen
	{
		public TextMeshProUGUI TitleText;

		public PilotRankList RankList;

		public Toggle LockToggle;

		public Button OkButton;

		private List<Person> pilots;

		private List<ModelPilotRankLevel> levels;

		private Action onApplied;

		private bool loading;

		public void Show(List<Person> pilotsToRank, Action applied)
		{
			pilots = pilotsToRank;
			onApplied = applied;
			bool station = PlayerPilotRanks.IsStationLeader(pilots[0]);
			levels = PlayerPilotRanks.GetLevels(pilots[0].Faction, station);

			// Nothing is picked when the pilots differ in rank.
			int shared = PlayerPilotRanks.GetLevelIndex(pilots[0]);
			bool allLocked = true;
			foreach (Person pilot in pilots)
			{
				allLocked &= pilot.LockedRankLevel >= 0;
				if (PlayerPilotRanks.GetLevelIndex(pilot) != shared)
				{
					shared = -1;
				}
			}

			string who = station ? "Station Leader" : "Pilot";
			TitleText.text = pilots.Count == 1 ? "Select " + who + " Rank" : "Select Rank (" + pilots.Count + (station ? " stations)" : " pilots)");
			loading = true;
			RankList.SetItems(levels);
			RankList.FirstSelectedItem = shared >= 0 ? levels[shared] : null;
			RankList.RefreshAllItems();
			LockToggle.SetIsOnWithoutNotify(allLocked);
			loading = false;
		}

		protected override void awake()
		{
			base.awake();
			OkButton.onClick.AddListener(OkButtonClick);
			RankList.SelectedItemChanged += (list, oldItem, newItem) =>
			{
				// Picking a rank is only meaningful if it sticks.
				if (!loading && newItem != null)
				{
					LockToggle.isOn = true;
				}
			};
		}

		private void OkButtonClick()
		{
			int selected = levels.IndexOf(RankList.FirstSelectedItem);
			foreach (Person pilot in pilots)
			{
				if (pilot == null)
				{
					continue;
				}
				if (!LockToggle.isOn)
				{
					pilot.LockedRankLevel = -1;
				}
				else
				{
					pilot.LockedRankLevel = selected >= 0 ? selected : PlayerPilotRanks.GetLevelIndex(pilot);
				}
			}
			NavigateBack();
			onApplied?.Invoke();
		}
	}
}
