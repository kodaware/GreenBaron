using UnityEngine;

public class SettingsPopup : MonoBehaviour
{
    public void Open()
    {
        // turn object on to open window
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // turn object off to close window
        gameObject.SetActive(false);
    }
}
