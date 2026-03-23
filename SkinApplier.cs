using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    [Header("Контролери Анімацій: Команда A (Білі)")]
    public RuntimeAnimatorController a_Default;
    public RuntimeAnimatorController a_Red;
    public RuntimeAnimatorController a_Blue;
    public RuntimeAnimatorController a_Yellow;

    [Header("Контролери Анімацій: Команда B (Руді)")]
    public RuntimeAnimatorController b_Default;
    public RuntimeAnimatorController b_Red;
    public RuntimeAnimatorController b_Blue;
    public RuntimeAnimatorController b_Yellow;

    void Start()
    {
        TeamMember[] players = FindObjectsOfType<TeamMember>();

        string teamASkin = PlayerPrefs.GetString("TeamASkin", "Default");
        string teamBSkin = PlayerPrefs.GetString("TeamBSkin", "Default");

        foreach (TeamMember player in players)
        {
            // Знаходимо Аніматор на котику
            Animator anim = player.GetComponent<Animator>();

            if (anim != null)
            {
                if (player.teamName == "A")
                {
                    // Одягаємо відповідний контролер з анімаціями
                    if (teamASkin == "Red" && a_Red != null) anim.runtimeAnimatorController = a_Red;
                    else if (teamASkin == "Blue" && a_Blue != null) anim.runtimeAnimatorController = a_Blue;
                    else if (teamASkin == "Yellow" && a_Yellow != null) anim.runtimeAnimatorController = a_Yellow;
                    else if (a_Default != null) anim.runtimeAnimatorController = a_Default;
                }
                else if (player.teamName == "B")
                {
                    if (teamBSkin == "Red" && b_Red != null) anim.runtimeAnimatorController = b_Red;
                    else if (teamBSkin == "Blue" && b_Blue != null) anim.runtimeAnimatorController = b_Blue;
                    else if (teamBSkin == "Yellow" && b_Yellow != null) anim.runtimeAnimatorController = b_Yellow;
                    else if (b_Default != null) anim.runtimeAnimatorController = b_Default;
                }
            }
        }
    }
}

