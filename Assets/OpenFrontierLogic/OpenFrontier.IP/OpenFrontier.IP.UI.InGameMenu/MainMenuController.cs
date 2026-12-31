using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.Hypersleep;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI.InGameMenu
{
	public class MainMenuController : MonoBehaviour
	{
		public Button HypersleepButton;

		public Button ScannerButton;

		public Button ViewOptionsButton;

		private Button speechModeButton;

		private void Awake()
		{
			HypersleepButton.gameObject.SetActive(HypersleepHelper.ShouldShowHypersleepOption());
			ScannerButton.onClick.AddListener(ScannerButtonClick);
			ViewOptionsButton.onClick.AddListener(ViewOptionsButtonClick);
			// Under Scanner: one conversation at a time, or several side by side. The label is the current mode.
			speechModeButton = ButtonCopy.Create(ScannerButton, ScannerButton.transform.parent, SpeechModeText(), SpeechModeButtonClick);
			speechModeButton.transform.SetSiblingIndex(ScannerButton.transform.GetSiblingIndex() + 1);
		}

		private static string SpeechModeText()
		{
			return SpeechModel.Broad ? "Broad" : "Focused";
		}

		private void SpeechModeButtonClick()
		{
			SpeechModel.Broad = !SpeechModel.Broad;
			ButtonCopy.SetText(speechModeButton, SpeechModeText());
		}

		private void Refresh()
		{
			ViewOptionsButton.interactable = EngineASX.Instance.World.Permissions.AllowHudViewOptions;
		}

		private void ScannerButtonClick()
		{
			EngineASX.Instance.Hud.HUDScannerDisplayListController.Show();
		}

		private void ViewOptionsButtonClick()
		{
			if (!EngineASX.Instance.World.Permissions.AllowHudViewOptions)
			{
				UIController.Instance.OnDeniedUIOption();
			}
			else
			{
				EngineASX.Instance.Hud.ViewOptions.ModalWindow.ToggleActive();
			}
		}
	}
}
