using OpenFrontier.IP.Engine;
using OpenFrontier.IP.UI;
using UnityEngine;

public class DockedScreen : EngineScreen
{
	public CurrentUnitUI ShipUI;

	public DockFacilitiesUI DockFacilitiesUI;

	private Unit playerCurrentUnit;

	protected override void refresh()
	{
		base.refresh();
		RefreshShipUIAvailable();
		RefreshDockUIAvailable();
		if (DockFacilitiesUI.isActiveAndEnabled)
		{
			DockFacilitiesUI.Refresh();
		}
	}

	protected override void update()
	{
		base.update();
		if (ShipUI.isActiveAndEnabled)
		{
			ShipUI.Refresh();
		}
		if (Eng.DockUI.PlayerCurrentUnit != playerCurrentUnit)
		{
			playerCurrentUnit = Eng.DockUI.PlayerCurrentUnit;
			Refresh();
		}
		SpeechModel speech = GetSpeechModel();
		if (speech != null)
		{
			// The ship panel fills the lower left, so bubbles stop short of it.
			speech.UpdateStationRadio((RectTransform)DockFacilitiesUI.transform.parent, Chatter.PlayerStation,
				ShipUI.gameObject.activeSelf ? 0.55f : 0.9f);
		}
	}

	private SpeechModel GetSpeechModel()
	{
		return Eng != null && Eng.Hud != null ? Eng.Hud.SpeechModel : null;
	}

	protected override void onMadeCurrentPanel(bool navigatedForward)
	{
		base.onMadeCurrentPanel(navigatedForward);
		EngineASX.Instance.CameraOrbitPlayerUnit();
		Refresh();
		GetSpeechModel()?.RefreshStationRadioSoon();
	}

	private bool ShouldShowCurrentUnitUI()
	{
		if (Eng.DockUI.PlayerCurrentUnit != null)
		{
			return Eng.DockUI.PlayerCurrentUnit.UnitType == UnitType.Ship;
		}
		return false;
	}

	private bool ShouldShowDockUI()
	{
		return true;
	}

	private void RefreshShipUIAvailable()
	{
		ShipUI.gameObject.SetActive(ShouldShowCurrentUnitUI());
	}

	private void RefreshDockUIAvailable()
	{
		DockFacilitiesUI.gameObject.SetActive(ShouldShowDockUI());
	}
}
