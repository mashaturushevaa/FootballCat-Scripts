using UnityEngine;

public class UIController : MonoBehaviour
{
    public GameObject skinPanel;

    public void ShowSkinPanel()
    {
        skinPanel.SetActive(true);
    }

    public void HideSkinPanel()
    {
        skinPanel.SetActive(false);
    }
}

