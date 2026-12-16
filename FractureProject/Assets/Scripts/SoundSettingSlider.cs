using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundSettingSlider : MonoBehaviour
{
    private Slider slider;
    public AudioMixerGroup mixerGroup;

    private static readonly Dictionary<string, float> savedValues = new();

    private void Start()
    {
        slider = GetComponent<Slider>();

        if (savedValues.TryGetValue(mixerGroup.name, out float savedValue))
        {
            slider.SetValueWithoutNotify(savedValue);
        }

        UpdateVolume();
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateVolume();
    }

    public void UpdateVolume()
    {
        savedValues[mixerGroup.name] = slider.value;

        float percent = 1f - (slider.value / slider.maxValue);
        float exp = Mathf.Exp(2.13f * percent - 2f) - 0.135f;
        mixerGroup.audioMixer.SetFloat(mixerGroup.name, exp * -80f);
    }
}