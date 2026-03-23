using UnityEngine;

public class TeamSkinManager : MonoBehaviour
{
    private string selectedTeam = "A";

    public void SetTeam(string team)
    {
        selectedTeam = team;
        Debug.Log("Вибрано команду: " + team);
    }

    public void SetSkin(string skinName)
    {
        string key = selectedTeam == "A" ? "TeamASkin" : "TeamBSkin";
        PlayerPrefs.SetString(key, skinName);
        PlayerPrefs.Save();
        Debug.Log("Збережено скін " + skinName + " для команди " + selectedTeam);
    }
}