using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.UnitComponents;
using UnityEngine;
using UnityEngine.UI;

namespace OpenFrontier.IP.UI
{
	public class CapacitorSlider : MonoBehaviour
	{
		public CapacitorComponent Capacitor;

		public Text Label;

		public Slider Slider;

        public void Refresh()
        {
            if (Capacitor != null)
            {
                float charge = Capacitor.Charge;
                float capacity = Capacitor.EffectiveCapacity;

                Slider.value = capacity > 0f ? charge / capacity : 0f;

                Label.text = $"{TextFormattingHelper.FormatNumber(charge)} / {TextFormattingHelper.FormatNumber(capacity)}";
            }
        }
    }
}
