using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI
{
	public static class ButtonCopy
	{
		/// <summary>A copy of a button with its own text and click action.</summary>
		public static Button Create(Button source, Transform parent, string text, Action onClick)
		{
			Button button = UnityEngine.Object.Instantiate(source, parent);
			button.onClick = new Button.ButtonClickedEvent();
			button.onClick.AddListener(() => onClick());
			button.interactable = true;
			button.gameObject.SetActive(true);
			SetText(button, text);
			return button;
		}

		public static void SetText(Button button, string text)
		{
			TMP_Text label = button.GetComponentInChildren<TMP_Text>(includeInactive: true);
			if (label != null)
			{
				label.text = text;
			}
			else
			{
				Text legacyLabel = button.GetComponentInChildren<Text>(includeInactive: true);
				if (legacyLabel != null)
				{
					legacyLabel.text = text;
				}
			}
		}
	}
}
