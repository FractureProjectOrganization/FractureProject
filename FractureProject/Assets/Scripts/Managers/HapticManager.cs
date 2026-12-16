using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Steamworks;

public class HapticManager : MonoBehaviour
{
    #region Initialize
    
    public static HapticManager instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    static void Init()
    {
        GameObject obj = new GameObject("Haptic Manager");
        instance = obj.AddComponent<HapticManager>();
        DontDestroyOnLoad(obj);
    }
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }
    
    #endregion
    
    #region Steam Input Convertion
    
    private ushort ToSteamSpeed(float value) => (ushort)(Mathf.Clamp01(value) * ushort.MaxValue);
    
    private void TriggerVibration(InputHandle_t inputHandle, ushort usLeftSpeed, ushort usRightSpeed)
    {
        SteamInput.TriggerVibration(inputHandle, usLeftSpeed, usRightSpeed);
    }
    
    private void TriggerVibrationAllControllers(ushort usLeftSpeed, ushort usRightSpeed)
    {
        try
        {
            InputHandle_t[] handles = new InputHandle_t[Constants.STEAM_INPUT_MAX_COUNT];
            int count = SteamInput.GetConnectedControllers(handles);
        
            for (int i = 0; i < count; i++)
                TriggerVibration(handles[i], usLeftSpeed, usRightSpeed);
        }
        catch (System.InvalidOperationException)
        {
            // Steamworks non initialisé : on ignore pour laisser la coroutine terminer
        }
    }
    
    #endregion
    
    #region Interaction
    
    [Header("Interaction Vibration Settings")]
    [Range(0f, 1f), Tooltip("Vibration lourde")]
    public float interactionLowFrequency = 0.1f;
    [Range(0f, 1f), Tooltip("Vibration légere")]
    public float interactionHighFrequency = 0.6f;
    public float interactionRumbleDuration = 0.08f;
    
    public IEnumerator InteractionFeedback()
    {
        Gamepad gamepad = Gamepad.current;

        if (gamepad == null || vibrationStrength <= 0f) yield break;

        float low = interactionLowFrequency * vibrationStrength;
        float high = interactionHighFrequency * vibrationStrength;

        gamepad.SetMotorSpeeds(low, high);
        TriggerVibrationAllControllers(ToSteamSpeed(low), ToSteamSpeed(high));

        yield return new WaitForSeconds(interactionRumbleDuration);

        gamepad.PauseHaptics();
        TriggerVibrationAllControllers(0, 0);
    }
    
    #endregion
    
    #region Push
    
    [Space]
    
    [Header("Push Vibration Settings")]
    [Range(0f, 1f), Tooltip("Vibration lourde")]
    public float pushLowFrequency = 0.6f;
    [Range(0f, 1f), Tooltip("Vibration légere")]
    public float pushHighFrequency = 0.35f;
    
    public IEnumerator Push()
    {
        Gamepad gamepad = Gamepad.current;

        if (gamepad == null || vibrationStrength <= 0f) yield break;

        float low = pushLowFrequency * vibrationStrength;
        float high = pushHighFrequency * vibrationStrength;

        gamepad.SetMotorSpeeds(low, high);
        TriggerVibrationAllControllers(ToSteamSpeed(low), ToSteamSpeed(high));

        yield break;
    }
    #endregion
    
    [Header("Global Settings")]
    [Range(0f, 1f)]
    public float vibrationStrength = 1f;
}