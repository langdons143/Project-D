// Sarah Hannah Langdon
// 2026-15-11
// Advanced Unity Programming
// Taken from old code made in a past Unity class!


using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class HighScoresDisplay : MonoBehaviour
{
    public TextMeshProUGUI[] scoreTexts;

    private void Start()
    {
        DisplayHighScores();
    }

    public void DisplayHighScores()
    {
        if (DatabaseManager.Instance == null)
        {
            Debug.LogWarning("DatabaseManager is missing!");
            return;
        }

        List<HighScore> topScores =
            DatabaseManager.Instance.GetTopHighScores(5);

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            if (i < topScores.Count)
            {
                HighScore score = topScores[i];

                int minutes = Mathf.FloorToInt(
                    score.CompletionTime / 60f);

                int seconds = Mathf.FloorToInt(
                    score.CompletionTime % 60f);

                string formattedTime = string.Format(
                    "{0:00}:{1:00}", minutes, seconds);

                scoreTexts[i].text =
                    (i + 1) + ". " +
                    score.PlayerName + " - " +
                    score.Score + " pts" +
                    " | Time: " + formattedTime;
            }
            else
            {
                scoreTexts[i].text =
                    (i + 1) + ". ---";
            }
        }
    }
}
