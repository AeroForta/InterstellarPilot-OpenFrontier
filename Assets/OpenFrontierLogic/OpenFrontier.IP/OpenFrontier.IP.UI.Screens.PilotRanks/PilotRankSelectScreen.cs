using System;
using System.Collections.Generic;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.SavedGames.V2.Model;
using TMPro;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.PilotRanks
{
	/// <summary>Gives one or several pilots a rank, and says whether kills may change it. Also picks a gender.</summary>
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

		// Set while picking a gender instead of a rank.
		private Person genderPerson;

		public void ShowGender(Person person, Action applied)
		{
			genderPerson = person;
			pilots = null;
			onApplied = applied;
			// Highest number is listed first.
			levels = new List<ModelPilotRankLevel>
			{
				new ModelPilotRankLevel { Name = "Female", Kills = -1, Number = 1 },
				new ModelPilotRankLevel { Name = "Male", Kills = -1, Number = 2 }
			};
			TitleText.text = "Select Gender";
			loading = true;
			RankList.SetItems(levels);
			RankList.FirstSelectedItem = levels[person.IsMale ? 1 : 0];
			RankList.RefreshAllItems();
			LockToggle.gameObject.SetActive(false);
			loading = false;
		}

		public void Show(List<Person> pilotsToRank, Action applied)
		{
			genderPerson = null;
			LockToggle.gameObject.SetActive(true);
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
			if (genderPerson != null)
			{
				if (selected >= 0)
				{
					genderPerson.SetGender(selected == 1);
				}
				NavigateBack();
				onApplied?.Invoke();
				return;
			}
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
