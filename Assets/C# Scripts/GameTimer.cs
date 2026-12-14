// Sarah Hannah Langdon
// 2026-15-11
// Advanced Unity Programming
// 


using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer instance;

    public TextMeshProUGUI timerText;

    public float elapsedTime = 0f;
    public bool gameEnded = false;

    private bool gameStarted = false;

    private void Awake()
    {
        // Prevents duplicate timers between scenes
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        StartTimer();
    }

    private void Update()
    {
        // Counts upward while the game is running
        if (gameStarted && !gameEnded && !PauseMenu.isPaused)
        {
            elapsedTime += Time.deltaTime;
        }

        UpdateTimer();
    }

    // Finds the new timer text when changing scenes
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject textObject = GameObject.Find("TimerText");

        timerText = textObject != null
            ? textObject.GetComponent<TextMeshProUGUI>()
            : null;

        UpdateTimer();
    }

    // Updates the timer UI
    private void UpdateTimer()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + GetFormattedTime();
        }
    }

    // Converts seconds into minutes and seconds
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // Starts a new run
    public void StartTimer()
    {
        elapsedTime = 0f;
        gameStarted = true;
        gameEnded = false;

        UpdateTimer();
    }

    // Stops the timer when the player finishes
    public void EndGame()
    {
        gameEnded = true;
        gameStarted = false;

        Debug.Log("Completion Time: " + GetFormattedTime());
    }

    // Returns completion time for the leaderboard
    public float GetCompletionTime()
    {
        return elapsedTime;
    }

    public bool HasGameStarted()
    {
        return gameStarted;
    }
}
