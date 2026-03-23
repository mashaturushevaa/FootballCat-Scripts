using UnityEngine;
using TMPro;  
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform ballRespawnPoint;
    public Transform[] playerStartPositionsA;
    public Transform[] playerStartPositionsB;

    public GameObject ball;
    public GameObject[] playersA;
    public GameObject[] playersB;

    private int scoreTeamA = 0;
    private int scoreTeamB = 0;

    public TextMeshPro scoreText;
    public GameObject winPanel; 
    public TextMeshProUGUI winText; 

    private void Awake()
    {
        Instance = this;

        if (winPanel != null) winPanel.SetActive(false);
        UpdateScoreUI();
    }

    private void Start()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameMusic();
    }

    public void AddScore(string scoringTeam)
    {
        if (scoringTeam == "TeamA") scoreTeamA++;
        else if (scoringTeam == "TeamB") scoreTeamB++;

        UpdateScoreUI();
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGoalSound();
        CheckForWin();
    }

    private void UpdateScoreUI()
    {
        scoreText.text = $"Team A: {scoreTeamA} - {scoreTeamB} Team B";
    }

    private void CheckForWin()
    {
        if (scoreTeamA >= 3) ShowWinPanel("TEAM A WIN!");
        else if (scoreTeamB >= 3) ShowWinPanel("TEAM B WIN!");
        else RespawnGameObjects();
    }

    private void ShowWinPanel(string message)
    {
        if (winPanel == null) return;

        winPanel.SetActive(true);
        if (winText != null) winText.text = message;

        CanvasGroup canvasGroup = winPanel.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1;  
            canvasGroup.interactable = true; 
            canvasGroup.blocksRaycasts = true;
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayWinSound();
    }

    public void RestartMatch()
    {
        scoreTeamA = 0;
        scoreTeamB = 0;
        UpdateScoreUI();

        if (winPanel != null) winPanel.SetActive(false);

        RespawnGameObjects();
        
        if (AudioManager.Instance != null) AudioManager.Instance.ResetMusic();
    }

    public void ExitToMenu()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null) 
        {
            AudioManager.Instance.sfxSource.Stop(); 
        }
        SceneManager.LoadScene("MainMenu");
    }

    public void RespawnGameObjects()
    {
        ball.transform.position = ballRespawnPoint.position;
        ball.GetComponent<Rigidbody2D>().velocity = Vector2.zero;

        for (int i = 0; i < playersA.Length; i++)
        {
            playersA[i].transform.position = playerStartPositionsA[i].position;
            playersA[i].GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }

        for (int i = 0; i < playersB.Length; i++)
        {
            playersB[i].transform.position = playerStartPositionsB[i].position;
            playersB[i].GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }
}
