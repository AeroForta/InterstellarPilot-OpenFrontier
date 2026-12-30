using OpenFrontier.Gestures;
using OpenFrontier.IP.UI.Screens.CreateUnitVariant;
using OpenFrontier.IP.Engine.CustomUnitVariants;
using System.Collections.Generic;
using System.Linq;
using OpenFrontier.IP.Common.Factions;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.UI.Screens.BuildMode;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Input = OpenFrontier.LegacyInput;

namespace OpenFrontier.IP.UI.Screens.BuildModePlacement
{
	public class BuildModePlacementScreen : EngineScreen
	{
		public delegate void OnBuiltHandler(bool preferExit);

		public delegate bool RequestBuildHandler(UnitClass unitClass);

		private long oldCredits = -1L;

		public TextMeshProUGUI CreditsLabel;

		public PlacementValidator PlacementValidator;

		public PlacementUnitTransformer PlacementUnitTransformer;

		public Button BuildAndExitButton;

		public Button BuildAndContinueButton;

		private ActiveUnit activeUnitPreview;

		private Vector3 cameraInitialDirectionFromNewStation = Vector3.zero;

		public float CamAngleY;

		public float CamAngleX = 45f;

		private float distanceFromNewStation;

		public float DefaultDistanceFromNewStation = 20f;

		public float CameraDistanceRadiusMultiplier = 1.2f;

		public float InitialPlacementOffsetFromLocalUnit = 100f;

		private float time;

		public float NewStationFadeRateMultiplier = 2f;

		public float NewStationMinAlpha = 0.3f;

		public float NewStationMaxAlpha = 0.8f;

		public MeshRenderer PlacementRadiusRenderer;

		public Color PlacementRadiusRendererValidColor = Color.green;

		public Color PlacementRadiusRendererInvalidColor = Color.red;

		public float PlacementRadiusRendererRadiusMultiplier = 1f;

		public Transform TargetTransform;

		[Tooltip("Closest zoom, as a multiple of the starting camera distance.")]
		public float MinZoom = 0.4f;

		[Tooltip("Farthest zoom, as a multiple of the starting camera distance.")]
		public float MaxZoom = 4f;

		[Tooltip("Zoom change for each inch the fingers move apart or together.")]
		public float PinchZoomRate = 0.7f;

		[Tooltip("Zoom change for each mouse wheel step.")]
		public float WheelZoomStep = 0.1f;

		private const float MinPitch = 10f;

		private const float MaxPitch = 85f;

		private float zoom = 1f;

		private float pitch;

		private ScaleGestureRecognizer zoomGesture;

		private PanGestureRecognizer orbitGesture;

		public UnitClass UnitClass { get; set; }

		public event OnBuiltHandler OnBuilt;

		public event RequestBuildHandler RequestBuild;

		protected override void awake()
		{
			base.awake();
			BuildAndExitButton.onClick.AddListener(BuildAndExitButtonClick);
			BuildAndContinueButton.onClick.AddListener(BuildButtonClick);
			PlacementUnitTransformer.Target = TargetTransform;
		}

		protected override void refresh()
		{
			base.refresh();
			Cleanup();
			activeUnitPreview = EngineASX.Instance.InstantiateActiveUnit(UnitClass);
			// Parent without touching scale: the prefab's own scale is the size the finished station will be.
			activeUnitPreview.transform.SetParent(TargetTransform, worldPositionStays: false);
			activeUnitPreview.transform.localPosition = Vector3.zero;
			SetInitialPlacementPosition();
			activeUnitPreview.ActiveUnitRenderMode = ActiveUnitRenderMode.Fade;
			activeUnitPreview.SetFadeAlpha(0.5f, null);
			distanceFromNewStation = DefaultDistanceFromNewStation + PreviewRadius * CameraDistanceRadiusMultiplier;
			zoom = 1f;
			pitch = CamAngleX;
			Vector3 position = EngineASX.Instance.LocalUnit.transform.position;
			Vector3 position2 = activeUnitPreview.transform.position;
			position.y = 0f;
			position2.y = 0f;
			CamAngleY = Unit.GetYBearing(position2, position);
			cameraInitialDirectionFromNewStation = Vector3.forward;
			TargetTransform.localRotation = Quaternion.LookRotation(EngineASX.Instance.LocalUnit.transform.forward, Vector3.up);
			PlacementValidator.UnitClass = UnitClass;
			PlacementValidator.TargetSector = EngineASX.Instance.LocalPlayerSector;
			PlacementValidator.TargetTransform = TargetTransform;
			EngineASX.Instance.TrySetCameraSpectatorEnabled(enabled: false);
			RefreshCreditsLabel();
			CreateVariantButtons();
			RefreshVariants();
		}

		// The class's ring radius was not scaled along with the station models, the prefab's unit radius was.
		private float PreviewRadius => Mathf.Max(UnitClass.ShieldRingRadius, UnitClass.UnitPrefab.Radius);

		// The variant to build for each station class: set by the build screen, or by saving a new one from here.
		private static readonly Dictionary<int, string> lastVariantNames = new Dictionary<int, string>();

		private readonly List<CustomUnitVariant> variants = new List<CustomUnitVariant>();

		private readonly Dictionary<CustomUnitVariant, string> variantFileNames = new Dictionary<CustomUnitVariant, string>();

		private CustomUnitVariant selectedVariant;

		private Button customizeButton;

		private Button manageButton;

		/// <summary>Price of what would be built right now. Cached: working it out walks the prefab's component bays.</summary>
		public long BuildCost { get; private set; }

		// The placement screen prefab has no variant buttons, so they are copied from the build button and stacked above it.
		private void CreateVariantButtons()
		{
			if (customizeButton == null)
			{
				customizeButton = CloneBuildButton(1, CustomizeButtonClick);
				manageButton = CloneBuildButton(2, ManageButtonClick);
				SetLabel(customizeButton, "Customize");
				SetLabel(manageButton, "Manage variants");
			}
		}

		private Button CloneBuildButton(int row, UnityEngine.Events.UnityAction onClick)
		{
			Button button = Object.Instantiate(BuildAndContinueButton, BuildAndContinueButton.transform.parent);
			button.onClick = new Button.ButtonClickedEvent();
			button.onClick.AddListener(onClick);
			button.interactable = true;
			button.gameObject.SetActive(true);
			RectTransform source = (RectTransform)BuildAndContinueButton.transform;
			RectTransform copy = (RectTransform)button.transform;
			float spacing = source.anchoredPosition.y - ((RectTransform)BuildAndExitButton.transform).anchoredPosition.y;
			copy.anchoredPosition = source.anchoredPosition + Vector2.up * (spacing * row);
			return button;
		}

		private static void SetLabel(Button button, string text)
		{
			TMP_Text label = button.GetComponentInChildren<TMP_Text>(includeInactive: true);
			if (label != null)
			{
				label.text = text;
			}
		}

		private void RefreshVariants()
		{
			variants.Clear();
			variantFileNames.Clear();
			foreach (ManageUnitVariantItemWrapper item in CustomUnitVariantIO.LoadCustomVariantsWithFileName())
			{
				if (item.CustomUnitVariant.IsValid() && item.CustomUnitVariant.UnitClass == UnitClass)
				{
					variants.Add(item.CustomUnitVariant);
					variantFileNames[item.CustomUnitVariant] = item.FileNameWithoutDirectory;
				}
			}
			lastVariantNames.TryGetValue(UnitClass.UniqueID, out var name);
			SelectVariant(variants.Find((CustomUnitVariant e) => e.Name == name));
		}

		/// <summary>The variant picked on the build screen; null for the standard station. Set before the first refresh.</summary>
		public void PreselectVariant(CustomUnitVariant variant)
		{
			lastVariantNames[UnitClass.UniqueID] = variant?.Name;
		}

		private void SelectVariant(CustomUnitVariant variant)
		{
			selectedVariant = variant;
			lastVariantNames[UnitClass.UniqueID] = variant?.Name;
			BuildCost = ((variant == null) ? UnitClass.SaleCost : System.Math.Max(0L, CustomUnitVariantHelper.CalculateMoneyValue(variant)));
		}

		private void CustomizeButtonClick()
		{
			if (selectedVariant != null && variantFileNames.TryGetValue(selectedVariant, out var fileName))
			{
				UIController.Instance.ScreenNavigator.ShowCreateCustomVariantScreen(selectedVariant, isNewItem: false, fileName);
				return;
			}
			CustomUnitVariant variant = CustomUnitVariantHelper.CreateFromUnitClass(UnitClass);
			variant.Name = CustomUnitVariantHelper.GetNewUnitVariantName(UnitClass);
			// Picked once it has been saved.
			lastVariantNames[UnitClass.UniqueID] = variant.Name;
			UIController.Instance.ScreenNavigator.ShowCreateCustomVariantScreen(variant, isNewItem: true, null);
		}

		private void ManageButtonClick()
		{
			UIController.Instance.ScreenNavigator.ShowManageCustomUnitVariantsScreen();
		}

		protected override void onMadeCurrentPanel(bool navigatedForward)
		{
			base.onMadeCurrentPanel(navigatedForward);
			// Back from editing or managing: pick up what was saved or deleted.
			if (!navigatedForward && customizeButton != null)
			{
				FollowRename();
				RefreshVariants();
			}
		}

		// Renaming the picked variant in the editor would otherwise drop the build back to the standard station.
		private void FollowRename()
		{
			if (selectedVariant == null)
			{
				return;
			}
			List<string> names = CustomUnitVariantIO.LoadCustomVariantsWithFileName()
				.Where(e => e.CustomUnitVariant.IsValid() && e.CustomUnitVariant.UnitClass == UnitClass)
				.Select(e => e.CustomUnitVariant.Name)
				.ToList();
			List<string> added = names.Where(name => !variants.Exists(e => e.Name == name)).ToList();
			if (!names.Contains(selectedVariant.Name) && added.Count == 1)
			{
				lastVariantNames[UnitClass.UniqueID] = added[0];
			}
		}

		private void RefreshCreditsLabel()
		{
			CreditsLabel.text = TextFormattingHelper.FormatCredits(EngineASX.Instance.LocalFaction.Credits, includeSuffix: true);
		}

		private void SetInitialPlacementPosition()
		{
			TargetTransform.position = EngineASX.Instance.LocalUnit.transform.position + EngineASX.Instance.LocalUnit.transform.forward * (EngineASX.Instance.LocalUnit.UnitClass.ShieldRingRadius + PreviewRadius + InitialPlacementOffsetFromLocalUnit);
		}

		private void BuildAndExitButtonClick()
		{
			BuildNewStation(preferExit: true);
		}

		private void BuildButtonClick()
		{
			BuildNewStation(preferExit: false);
		}

		protected override bool onNavigatingBack()
		{
			Cleanup();
			return base.onNavigatingBack();
		}

		private void Cleanup()
		{
			if (activeUnitPreview != null)
			{
				Object.Destroy(activeUnitPreview.gameObject);
			}
		}

		// The camera only turns or zooms when the player does it: one finger (or mouse) drag orbits, pinch or wheel zooms.
		protected override void onEnable()
		{
			base.onEnable();
			zoomGesture = new ScaleGestureRecognizer();
			zoomGesture.StateUpdated += ZoomGestureUpdated;
			GestureScript.Instance.AddGesture(zoomGesture);
			orbitGesture = new PanGestureRecognizer();
			orbitGesture.StateUpdated += OrbitGestureUpdated;
			GestureScript.Instance.AddGesture(orbitGesture);
		}

		protected override void onDisable()
		{
			if (GestureScript.HasInstance)
			{
				GestureScript.Instance.RemoveGesture(orbitGesture);
				GestureScript.Instance.RemoveGesture(zoomGesture);
			}
			base.onDisable();
		}

		private bool CanMoveCamera => IsCurrentScreen && activeUnitPreview != null && !PlacementUnitTransformer.IsButtonHeld;

		private void ZoomGestureUpdated(GestureRecognizer gesture)
		{
			if (gesture.State == GestureRecognizerState.Executing && CanMoveCamera)
			{
				// Full distance between the fingers, so a sideways pinch works too.
				SetZoom(zoom * Mathf.Exp((0f - zoomGesture.ScaleDistanceDelta) * PinchZoomRate));
			}
			else if (gesture.State == GestureRecognizerState.Ended)
			{
				EngineASX.Instance.OnCameraMoved();
			}
		}

		private void OrbitGestureUpdated(GestureRecognizer gesture)
		{
			if (gesture.State == GestureRecognizerState.Executing && CanMoveCamera)
			{
				// Same drag speed as the station view camera, including the player's sensitivity setting.
				float rate = Mathf.Lerp(1f, 2f, GameController.Instance.CameraDragRotateSensitivity) * 10f * GameController.Instance.GetCameraDragRotateSensitivityMultiplier();
				CamAngleY += GestureUnits.PixelsToUnits(gesture.VelocityX * RealTime.deltaTime) * rate;
				pitch = Mathf.Clamp(pitch - GestureUnits.PixelsToUnits(gesture.VelocityY * RealTime.deltaTime) * rate, MinPitch, MaxPitch);
			}
			else if (gesture.State == GestureRecognizerState.Ended)
			{
				EngineASX.Instance.OnCameraMoved();
			}
		}

		private void SetZoom(float value)
		{
			zoom = Mathf.Clamp(value, MinZoom, MaxZoom);
		}

		private void ZoomWithMouseWheel()
		{
			float wheel = Input.mouseScrollDelta.y;
			if (wheel != 0f)
			{
				// Only the direction is used: the size of a wheel step differs between platforms.
				SetZoom(zoom * (1f - Mathf.Sign(wheel) * WheelZoomStep));
				EngineASX.Instance.OnCameraMoved();
			}
		}

		protected override void update()
		{
			base.update();
			if (IsCurrentScreen && activeUnitPreview != null)
			{
				ZoomWithMouseWheel();
			}
			if (activeUnitPreview != null)
			{
				BuildAndExitButton.interactable = EngineASX.Instance.LocalFaction.Credits >= BuildCost && PlacementValidator.IsValid;
				BuildAndContinueButton.interactable = BuildModeHelper.CanBuildMultiple(UnitClass) && EngineASX.Instance.LocalFaction.Credits >= BuildCost * 2 && PlacementValidator.IsValid;
				UpdatePlacementWidget();
			}
			if (oldCredits != EngineASX.Instance.LocalFaction.Credits)
			{
				oldCredits = EngineASX.Instance.LocalFaction.Credits;
				RefreshCreditsLabel();
			}
		}

		private void UpdatePlacementWidget()
		{
			PlacementRadiusRenderer.material.color = (PlacementValidator.IsValid ? PlacementRadiusRendererValidColor : PlacementRadiusRendererInvalidColor);
			float num = PreviewRadius * PlacementRadiusRendererRadiusMultiplier;
			PlacementRadiusRenderer.transform.localScale = new Vector3(num, 0f, num);
			PlacementRadiusRenderer.transform.localPosition = Vector3.down * Mathf.Max(3f, PreviewRadius * 0.5f);
		}

		protected override void lateUpdate()
		{
			if (activeUnitPreview != null)
			{
				TransformCamera();
				UpdatePreviewUnitFade();
			}
		}

		private void UpdatePreviewUnitFade()
		{
			time += RealTime.deltaTime * NewStationFadeRateMultiplier;
			float alpha = Mathf.Lerp(NewStationMinAlpha, NewStationMaxAlpha, (Mathf.Sin(time) + 1f) / 2f);
			activeUnitPreview.SetFadeAlpha(alpha, null);
		}

		private void TransformCamera()
		{
			GameController.Instance.MainCamera.transform.position = GetCameraPosition();
			GameController.Instance.MainCamera.transform.LookAt(activeUnitPreview.transform);
		}

		private Vector3 GetCameraPosition()
		{
			Quaternion quaternion = Quaternion.Euler(0f - pitch, CamAngleY, 0f);
			// Never closer than just outside the station, however far the player zooms in.
			float distance = Mathf.Max(PreviewRadius * 1.1f, distanceFromNewStation * zoom);
			return activeUnitPreview.transform.position + quaternion * cameraInitialDirectionFromNewStation * distance;
		}

		public bool TryBuildNewStation(bool preferExit)
		{
			if (RequestBuild != null && !RequestBuild(UnitClass))
			{
				return false;
			}
			BuildNewStation(preferExit);
			return true;
		}

		public void BuildNewStation(bool preferExit)
		{
			Vector3 sectorPosition = EngineASX.Instance.ActiveSector.ToLocalPosition(activeUnitPreview.transform.position);
			sectorPosition.y = 0f;
			Unit unit = WorldHelper.SpawnUnitAndInstallComponents(UnitClass.UnitPrefab, EngineASX.Instance.LocalPlayerSector, sectorPosition, 10f, addCargoLoadout: false, UnitClass.UnitType != UnitType.Ship);
			unit.transform.localRotation = Quaternion.LookRotation(activeUnitPreview.transform.forward, Vector3.up);
			if (selectedVariant != null && unit.Components != null)
			{
				CustomUnitVariantHelper.ApplyToSpawnedUnit(selectedVariant, unit);
			}
			unit.Faction = EngineASX.Instance.LocalFaction;
			EngineASX.Instance.LocalFaction.ApplyTransaction(-BuildCost, FactionTransactionType.StationBuild, null, null, null, UnitClass);
			EngineASX.Instance.CreditsAnimation.AllowCreditBeepAudio = true;
			EngineASX.Instance.NotifyNewStationConstructionStarted(unit);
			if (preferExit)
			{
				Cleanup();
			}
			if (OnBuilt != null)
			{
				OnBuilt(preferExit);
			}
		}
	}
}
