// Sarah Hannah Langdon
// 2026-15-11
// Advanced Unity Programming
// Taken from old code made in a past Unity class!

using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class HighScoreEntry
{
    public string playerName;
    public int score;
}

[Serializable]
public class HighScoreData
{
    public List<HighScoreEntry> scores =
        new List<HighScoreEntry>();
}

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager instance;

    private const string SaveKey = "CarnivalHighScores";

    private HighScoreData highScores = new HighScoreData();

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        LoadScores();
    }

    public void AddHighScore(string playerName, int score)
    {
        HighScoreEntry entry = new HighScoreEntry();
        entry.playerName = playerName;
        entry.score = score;

        highScores.scores.Add(entry);

        // Highest scores appear first
        highScores.scores.Sort(
            (a, b) => b.score.CompareTo(a.score)
        );

        // Keep only the top five scores
        if (highScores.scores.Count > 5)
        {
            highScores.scores.RemoveRange(
                5,
                highScores.scores.Count - 5
            );
        }

        SaveScores();
    }

    public List<HighScoreEntry> GetHighScores()
    {
        return highScores.scores;
    }

    private void SaveScores()
    {
        string json = JsonUtility.ToJson(highScores);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    private void LoadScores()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);

            highScores =
                JsonUtility.FromJson<HighScoreData>(json);

            if (highScores == null ||
                highScores.scores == null)
            {
                highScores = new HighScoreData();
            }
        }
    }
}
