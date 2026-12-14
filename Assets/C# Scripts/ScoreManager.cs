// Sarah Hannah Langdon
// 2026-04-10
// Advanced Unity Programming
// https://www.youtube.com/watch?v=ES2jPGnWQoU


using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager sManager;

    public int playerScore = 0;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        // Prevents duplicate score managers
        if (sManager != null && sManager != this)
        {
            Destroy(gameObject);
            return;
        }

        sManager = this;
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
        UpdateScore();
    }

    // Finds the score UI in each new scene
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject textObject = GameObject.Find("ScoreText");

        scoreText = textObject != null
            ? textObject.GetComponent<TextMeshProUGUI>()
            : null;

        UpdateScore();
    }

    // Adds points to the player's score
    public void IncreaseScore(int amount)
    {
        playerScore += amount;

        UpdateScore();

        Debug.Log("Player Score: " + playerScore);
    }

    // Updates the score UI
    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + playerScore;
        }
    }

    // Resets the score for a new run
    public void ResetScore()
    {
        playerScore = 0;
        UpdateScore();
    }

    // Returns the score for the leaderboard
    public int GetScore()
    {
        return playerScore;
    }
}
