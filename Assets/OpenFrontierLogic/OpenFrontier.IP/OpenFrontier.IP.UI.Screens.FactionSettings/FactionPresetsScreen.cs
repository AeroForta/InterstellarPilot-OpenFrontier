using System;
using System.Linq;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.IO;
using OpenFrontier.IP.UI.Screens.MessageBox;
using OpenFrontier.IP.UI.Screens.RenameUnit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.Screens.FactionSettings
{
	/// <summary>Saved faction settings: keep the current ones, apply, rename, import and export.</summary>
	public class FactionPresetsScreen : EngineScreen
	{
		private const int NameMaxChars = 32;

		public FactionPresetList PresetList;

		public Button SaveButton;

		public Button RenameButton;

		public Button ApplyButton;

		public Button DeleteButton;

		public Button ImportButton;

		public Button OkButton;

		private Button updateButton;

		private Button exportButton;

		private Faction faction;

		private Action onApplied;

		public void Show(Faction playerFaction, Action applied)
		{
			faction = playerFaction;
			onApplied = applied;
			Reload(null);
		}

		protected override void awake()
		{
			base.awake();
			ButtonCopy.SetText(SaveButton, "Save current");
			ButtonCopy.SetText(RenameButton, "Rename");
			ButtonCopy.SetText(ApplyButton, "Apply");
			ButtonCopy.SetText(DeleteButton, "Delete");
			ButtonCopy.SetText(ImportButton, "Import");
			SaveButton.onClick.AddListener(SaveButtonClick);
			RenameButton.onClick.AddListener(RenameButtonClick);
			ApplyButton.onClick.AddListener(ApplyButtonClick);
			DeleteButton.onClick.AddListener(DeleteButtonClick);
			ImportButton.onClick.AddListener(ImportButtonClick);
			OkButton.onClick.AddListener(NavigateBack);
			updateButton = CreateButtonAbove(SaveButton, "Overwrite", UpdateButtonClick);
			exportButton = CreateButtonAbove(ApplyButton, "Export", ExportButtonClick);
			foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(includeInactive: true))
			{
				if (text.name == "TextScreenTitle")
				{
					text.text = "Saved Faction Settings";
				}
			}
			PresetList.SelectedItemChanged += (list, oldItem, newItem) => RefreshButtons();
		}

		private static Button CreateButtonAbove(Button source, string text, Action onClick)
		{
			Button button = ButtonCopy.Create(source, source.transform.parent, text, onClick);
			RectTransform rect = (RectTransform)button.transform;
			rect.anchoredPosition += Vector2.up * (rect.sizeDelta.y + 6f);
			return button;
		}

		private void Reload(string selectPath)
		{
			PresetList.FirstSelectedItem = null;
			var presets = FactionPresetIO.LoadAll();
			PresetList.SetItems(presets);
			PresetList.FirstSelectedItem = presets.FirstOrDefault(e => e.FilePath == selectPath);
			PresetList.RefreshAllItems();
			RefreshButtons();
		}

		private void RefreshButtons()
		{
			bool selected = PresetList.FirstSelectedItem != null;
			RenameButton.interactable = selected;
			ApplyButton.interactable = selected;
			DeleteButton.interactable = selected;
			updateButton.interactable = selected;
			exportButton.interactable = selected && FileExporter.IsExportFileSupported();
			ImportButton.interactable = FileImporter.IsImportFileSupported();
		}

		// Saving can fail, for example on a full disk.
		private void TrySave(FactionPreset preset)
		{
			try
			{
				FactionPresetIO.Save(preset);
				Reload(preset.FilePath);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				UIController.Instance.ShowMessageBox("The faction settings could not be saved.", MessageBoxButtons.Ok, null, MessageBoxIcon.Error);
			}
		}

		private void AskName(string current, Action<string> named)
		{
			current = current ?? string.Empty;
			UIController.Instance.ScreenNavigator.ShowRenameScreen(current.Substring(0, Mathf.Min(current.Length, NameMaxChars)), 1, NameMaxChars, (RenameUnitScreen sender, bool rename, string newName) =>
			{
				if (rename && this != null)
				{
					named(newName.Trim());
				}
			});
		}

		private void Confirm(string question, Action confirmed)
		{
			UIController.Instance.ShowMessageBox(question, MessageBoxButtons.OkCancel, (MessageBoxScreen sender, MessageBoxResult result) =>
			{
				if (result == MessageBoxResult.Ok && this != null)
				{
					confirmed();
				}
			}, MessageBoxIcon.Question);
		}

		private void SaveButtonClick()
		{
			AskName(faction.Name, name =>
			{
				FactionPreset preset = new FactionPreset { Name = name };
				FactionPresetIO.Capture(preset, faction);
				TrySave(preset);
			});
		}

		private void UpdateButtonClick()
		{
			FactionPreset preset = PresetList.FirstSelectedItem;
			if (preset != null)
			{
				Confirm("Replace \"" + preset.Name + "\" with your current settings?", () =>
				{
					FactionPresetIO.Capture(preset, faction);
					TrySave(preset);
				});
			}
		}

		private void RenameButtonClick()
		{
			FactionPreset preset = PresetList.FirstSelectedItem;
			if (preset != null)
			{
				AskName(preset.Name, name =>
				{
					preset.Name = name;
					TrySave(preset);
				});
			}
		}

		private void ApplyButtonClick()
		{
			FactionPreset preset = PresetList.FirstSelectedItem;
			if (preset != null)
			{
				Confirm("Apply \"" + preset.Name + "\" to this game?", () =>
				{
					FactionPresetIO.Apply(preset, faction);
					NavigateBack();
					onApplied?.Invoke();
				});
			}
		}

		private void DeleteButtonClick()
		{
			FactionPreset preset = PresetList.FirstSelectedItem;
			if (preset != null)
			{
				Confirm("Delete \"" + preset.Name + "\"?", () =>
				{
					System.IO.File.Delete(preset.FilePath);
					Reload(null);
				});
			}
		}

		private void ExportButtonClick()
		{
			FactionPreset preset = PresetList.FirstSelectedItem;
			if (preset != null)
			{
				FileExporter.TryExportFile(this, preset.FilePath, (bool success) =>
				{
					if (success)
					{
						UIController.Instance.ShowMessageBox("Faction settings were exported.", MessageBoxButtons.Ok, null, MessageBoxIcon.Ok);
					}
				});
			}
		}

		private void ImportButtonClick()
		{
			FileImporter.TryGetFilesFromBrowser(this, (string[] paths) =>
			{
				int imported = 0;
				string last = null;
				foreach (string path in paths)
				{
					if (FactionPresetIO.TryRead(path, out FactionPreset preset))
					{
						// A copy of our own, never writing over the file picked.
						preset.FilePath = null;
						FactionPresetIO.Save(preset);
						last = preset.FilePath;
						imported++;
					}
				}
				Reload(last);
				UIController.Instance.ShowMessageBox(imported + " of " + paths.Length + " files imported.", MessageBoxButtons.Ok, null, imported > 0 ? MessageBoxIcon.Ok : MessageBoxIcon.Warning);
			});
		}
	}
}
