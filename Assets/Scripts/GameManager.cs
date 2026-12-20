using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float survivalTime = 300f;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;

    [SerializeField] private PlayerHealth playerHealth;

    [Header("Result UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultScoreText;
    [SerializeField] private TMP_Text resultTimeText;

    [Header("Pause Settings")]
    [SerializeField] private GameObject pausePanel;

    public bool IsPaused { get; private set; }

    public bool IsVictory { get; private set; }

    private int score;
    private float remainingTime;

    public bool IsGameFinished { get; private set; }

    public int Score => score;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        score = 0;
        remainingTime = survivalTime;

        UpdateScoreUI();
        UpdateTimerUI();

        if(resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if(IsGameFinished)
            return;

        //ESC 일시정지 및 재개
        if(Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(IsPaused)
                ResumeGame();
            else
                PauseGame();

            return;
        }

        if(IsPaused)
            return;

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);

        UpdateTimerUI();

        if(remainingTime <= 0f)
        {
            EndGame(true);
        }
    }

    public void AddScore(int amount)
    {
        if(IsGameFinished || amount <= 0)
            return;

        score += amount;

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if(scoreText != null)
        {
            scoreText.text = $"SCORE: {score}";
        }
    }

    private void UpdateTimerUI()
    {
        int totalSeconds = Mathf.CeilToInt(remainingTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if(timerText != null)
        {
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    public void EndGame(bool victory)
    {
        if(IsGameFinished)
            return;

        IsGameFinished = true;
        IsVictory = victory;

        if(playerHealth != null)
        {
            playerHealth.StopControl();
        }

        if(victory)
        {
            Debug.Log("승리!");
        }
        else
        {
            Debug.Log("게임오버!");
        }

        StartCoroutine(ShowResultRoutine(victory));
    }

    private IEnumerator ShowResultRoutine(bool victory)
    {
        //사망 애니메이션이 끝날 때까지 기다림
        yield return new WaitForSeconds(victory ? 0.2f : 0.9f);

        if(resultPanel == null)
            yield break;

        if(resultTitle != null)
        {
            resultTitle.text = victory ? "VICTORY" : "GAME OVER";

            resultTitle.color = victory ? new Color(1f, 0.8f, 0.3f) : new Color(1f, 0.3f, 0.3f);
        }

        if(resultScoreText != null)
        {
            resultScoreText.text = $"FINAL SCORE: {score}";
        }

        int playedSeconds = Mathf.FloorToInt(survivalTime - remainingTime);

        int minutes = playedSeconds / 60;
        int seconds = playedSeconds % 60;

        if(resultTimeText != null)
        {
            resultTimeText.text = $"SURVIVAL TIME: {minutes:00}:{seconds:00}";
        }

        resultPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void PauseGame()
    {
        if(IsGameFinished || IsPaused)
            return;

        //히스스톱 진행 중에는 일시정지 방지
        if(Time.timeScale != 1f)
            return;

        IsPaused = true;

        pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if(!IsPaused || IsGameFinished)
            return;

        IsPaused = false;

        pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}
