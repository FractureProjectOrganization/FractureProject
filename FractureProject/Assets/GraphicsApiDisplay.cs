using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class GraphicsApiDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text apiText;

    private void Awake()
    {
        if (apiText == null)
            apiText = GetComponent<TMP_Text>();

        if (apiText == null)
            return;

        string version = Regex.Replace(SystemInfo.graphicsDeviceVersion, @"\s*\[.*?\]", "").Trim();
        apiText.text = version;
    }
}