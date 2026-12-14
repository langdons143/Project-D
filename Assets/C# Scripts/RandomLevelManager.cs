
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RandomLevelManager : MonoBehaviour
{
    public static RandomLevelManager instance;

    [Header("Level Scenes")]
    public string[] levels;

    [Header("Victory Scene")]
    public string victoryScene;

    private List<string> remainingLevels = new List<string>();
    private bool isLoading;

    private void Awake()
    {
        // Prevents duplicate managers
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ResetLevels();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;

        // Removes the current level from the list
        remainingLevels.Remove(scene.name);
    }

    // Resets the levels for a new run
    public void ResetLevels()
    {
        remainingLevels = new List<string>(levels);

        remainingLevels.Remove(
            SceneManager.GetActiveScene().name);

        isLoading = false;
    }

    // Loads a random unvisited level
    public void LoadRandomLevel()
    {
        if (isLoading) return;

        isLoading = true;

        // Checks if all levels have been completed
        if (remainingLevels.Count == 0)
        {
            if (GameTimer.instance != null)
            {
                GameTimer.instance.EndGame();
            }

            SceneManager.LoadScene(victoryScene);
            return;
        }

        // Selects a random level from the list
        int randomIndex = Random.Range(
            0, remainingLevels.Count);

        string nextLevel = remainingLevels[randomIndex];

        remainingLevels.RemoveAt(randomIndex);

        SceneManager.LoadScene(nextLevel);
    }
}
