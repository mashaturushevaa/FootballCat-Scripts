using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private void Start()
    {
        
        if (AudioManager.Instance != null) 
        {
            AudioManager.Instance.PlayMenuMusic();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); 
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Гра закрита");
    }

    public void OpenSettings()
    {
        Debug.Log("Відкриття налаштувань");
    }
}
