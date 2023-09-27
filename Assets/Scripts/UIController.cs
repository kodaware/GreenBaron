using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private SettingsPopup settingsPopup;

    public void Start()
    {
        settingsPopup.Close();
    }

    public void OnOpenSettings()
    {
        settingsPopup.Open();
    }
}
