using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private TMP_Text restartText;

    public bool isGameOver;
    private int currentSceneBuildIndex;

    private bool isRestarting;

    [SerializeField] private TMP_Text winText;
    [SerializeField] private TMP_Text healthText;

    public bool isGameWon;
    public bool IsGameEnded => isGameOver || isGameWon;

    [SerializeField] private GameObject startPanel;

    public bool isGameStarted;
    public bool IsGameStarted => isGameStarted;

    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text bestTimeText;

    private float currentRunTime;
    private float bestTime;

    private const string BestTimeKey = "BestTime";
   private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }

    Instance = this;

    Scene activeScene = SceneManager.GetActiveScene();
    currentSceneBuildIndex = activeScene.buildIndex;

    isGameOver = false;
    isGameWon = false;
    isRestarting = false;
    isGameStarted = false;

    currentRunTime = 0f;
    bestTime = PlayerPrefs.GetFloat(BestTimeKey, -1f);

    Time.timeScale = 0f;

    if (gameOverText != null)
    {
        gameOverText.gameObject.SetActive(false);
    }

    if (restartText != null)
    {
        restartText.gameObject.SetActive(false);
    }

    if (winText != null)
    {
        winText.gameObject.SetActive(false);
    }

    if (startPanel != null)
    {
        startPanel.SetActive(true);
    }

    UpdateTimerUI();
}



private void UpdateTimerUI()
{
    if (timeText != null)
    {
        timeText.text = $"Time: {currentRunTime:F1}s";
    }

    if (bestTimeText != null)
    {
        bestTimeText.text = bestTime < 0f ? "Best: --" : $"Best: {bestTime:F1}s";
    }
}
    private System.Collections.IEnumerator RestartScene()
{
    isRestarting = true;

    if (gameOverText != null)
    {
        gameOverText.gameObject.SetActive(false);
    }

    if (restartText != null)
    {
        restartText.gameObject.SetActive(false);
    }

    if (winText != null)
    {
        winText.gameObject.SetActive(false);
    }

    if (startPanel != null)
    {
        startPanel.SetActive(false);
    }

    Time.timeScale = 1f;
    Instance = null;

    yield return null;

    SceneManager.LoadScene(currentSceneBuildIndex);
}

    private void OnDestroy()
{
    if (Instance == this)
    {
        Instance = null;
    }
}

 private void Update()
{
    if (!isGameStarted)
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isGameStarted = true;
            Time.timeScale = 1f;

            if (startPanel != null)
            {
                startPanel.SetActive(false);
            }
        }

        UpdateTimerUI();
        return;
    }

    if (!IsGameEnded)
    {
        currentRunTime += Time.deltaTime;
    }

    if (healthText != null)
    {
        int playerHealth = 0;

        if (PlayerShip.Instance != null && PlayerShip.Instance.gameObject.activeInHierarchy)
        {
            playerHealth = PlayerShip.Instance.health;
        }

        healthText.text = $"Health: {playerHealth}";
    }

    UpdateTimerUI();

    if (!IsGameEnded || isRestarting)
    {
        return;
    }

    if (Input.GetKeyDown(KeyCode.R))
    {
        StartCoroutine(RestartScene());
    }
}

    public void TriggerGameOver()
    {
        if (IsGameEnded)
        {
            return;
        }

        isGameOver = true;
        Time.timeScale = 0f;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        if (restartText != null)
        {
            restartText.gameObject.SetActive(true);
        }

        if (winText != null)
        {
            winText.gameObject.SetActive(false);
        }
    }

    public void TriggerWin()
{
    if (IsGameEnded)
    {
        return;
    }

    isGameWon = true;
    Time.timeScale = 0f;

    if (bestTime < 0f || currentRunTime < bestTime)
    {
        bestTime = currentRunTime;
        PlayerPrefs.SetFloat(BestTimeKey, bestTime);
        PlayerPrefs.Save();
    }

    UpdateTimerUI();

    if (winText != null)
    {
        winText.gameObject.SetActive(true);
    }

    if (restartText != null)
    {
        restartText.gameObject.SetActive(true);
    }

    if (gameOverText != null)
    {
        gameOverText.gameObject.SetActive(false);
    }
}
}