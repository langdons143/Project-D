// Sarah Hannah Langdon
// 2026-15-11
// Advanced Unity Programming

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class VictoryMenu : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalTimeText;

    public TMP_InputField playerNameInput;
    public Button saveScoreButton;
    public TextMeshProUGUI saveStatusText;

    private int finalScore;
    private float finalTime;
    private bool scoreSaved;

    private void Start()
    {
        // Unlocks the mouse for the menu
        Time.timeScale = 1f;
        PauseMenu.isPaused = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Retrieves the final score
        if (ScoreManager.sManager != null)
        {
            finalScore = ScoreManager.sManager.GetScore();
        }

        // Retrieves the final completion time
        if (GameTimer.instance != null)
        {
            GameTimer.instance.EndGame();

            finalTime =
                GameTimer.instance.GetCompletionTime();
        }

        // Formats the time
        int minutes = Mathf.FloorToInt(finalTime / 60f);
        int seconds = Mathf.FloorToInt(finalTime % 60f);

        finalScoreText.text = "Final Score: " + finalScore;

        finalTimeText.text = "Time: " +
            string.Format("{0:00}:{1:00}", minutes, seconds);

        saveStatusText.text = "";

        // Plays victory sound
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.onWin);
        }
    }

    public void SaveScore()
    {
        if (scoreSaved) return;

        string playerName = playerNameInput.text.Trim();

        // Makes sure the player enters a name
        if (string.IsNullOrWhiteSpace(playerName))
        {
            saveStatusText.text = "Please enter your name!";
            return;
        }

        if (DatabaseManager.Instance == null)
        {
            saveStatusText.text = "Database not found!";
            return;
        }

        // Saves the name, score, and time
        DatabaseManager.Instance.SaveHighScore(
            playerName, finalScore, finalTime);

        scoreSaved = true;

        saveScoreButton.interactable = false;
        playerNameInput.interactable = false;

        saveStatusText.text = "Score saved!";
    }

    public void ViewHighScores()
    {
        SceneManager.LoadScene("HighScores");
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
