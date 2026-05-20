using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class LevelManager : MonoBehaviour
{

    private int currentSceneIndex;
    public LevelUI levelUI;
    private const int mainMenuIndex = 0;
    // Start is called before the first frame update
    private void Start()
    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnLevelComplete()
    {
        Debug.Log("Level Completed successfully!");
        LoadNextLevel();
    }

    private void LoadNextLevel()
    {
        int nextSceneIndex = currentSceneIndex + 1;
        int totalNumberOfScenes = SceneManager.sceneCountInBuildSettings;

        if(nextSceneIndex < totalNumberOfScenes)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            levelUI.ShowGameWinUI();
            Debug.Log("You have completed all levels.");
        }
    }

    public void OnPlayerDeath()
    {
        //RestartLevel();
        levelUI.ShowGameLoseUI();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuIndex);
    }
}
