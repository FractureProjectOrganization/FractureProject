using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class SecretButton : MonoBehaviour
{
    public TextMeshProUGUI text;
    public bool active = false;
    public UnityEvent onOn, onOff;
    public string onString, the_offSpring;
    public bool disabled;
    public GameObject onGO, offGO;
    public bool isSecretButton;

    private void Start()
    {
        if (!isSecretButton && LanguageManager.instance != null)
        {
            active = LanguageManager.instance.isVf;
            UpdateVisuals();
        }
    }

    public void OnClick()
    {
        if (disabled) return;

        active = !active;
        UpdateVisuals();

        if (active) onOn.Invoke(); else onOff.Invoke();

        if (isSecretButton || LanguageManager.instance == null) return;
        LanguageManager.instance.ChangeLanguage(active);
    }

    private void UpdateVisuals()
    {
        if (text) text.text = active ? onString : the_offSpring;
        if (onGO) onGO.SetActive(active);
        if (offGO) offGO.SetActive(!active);
    }
}