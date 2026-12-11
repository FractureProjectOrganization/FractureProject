using UnityEngine;
using UnityEngine.UI;

public class HapticSettingSlider : MonoBehaviour
{
    private Slider slider;

    private void Start()
    {
        slider = GetComponent<Slider>();

        if (HapticManager.instance != null)
        {
            slider.SetValueWithoutNotify(HapticManager.instance.vibrationStrength * slider.maxValue);
        }
    }

    public void UpdateVibration()
    {
        if (HapticManager.instance == null) return;

        float percent = slider.value / slider.maxValue;
        HapticManager.instance.vibrationStrength = Mathf.Clamp01(percent);
    }
}