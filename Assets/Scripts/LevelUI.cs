using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{

    public GameObject levelPanel;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI gameOverText;
    public int levelNumber;
    public GameObject gameOverPanel;
    public Button restartButton;
    public Button homeButton;
    public LevelManager levelManager;
    public SoundManager soundManager;
    // Start is called before the first frame update
    private void Awake()
    {
        soundManager = FindObjectOfType<SoundManager>();
    }

    void Start()
    {
        UpdateLevelText();
        AddListeners();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateLevelText()
    {
        levelText.text = "Level: " + levelNumber; 
    }

    private void HideLevelPanel()
    {
        levelPanel.SetActive(false);
    }

    private void SetGameOverPanel(bool isActive)
    {
        gameOverPanel.SetActive(isActive);
    }

    private void AddListeners()
    {
        restartButton.onClick.AddListener(RestartButton);
        homeButton.onClick.AddListener(HomeButton);
    }

    private void RestartButton()
    {
        soundManager.PlayButtonClickAudio();
        levelManager.RestartLevel();
    }

    public void ShowGameWinUI()
    {
        SetGameOverPanel(true);

        gameOverText.text = "Game Completed!";
        gameOverText.color = Color.green;

        HideLevelPanel();
    }

    public void ShowGameLoseUI()
    {
        SetGameOverPanel(true);

        gameOverText.text = "You Lost!";
        gameOverText.color = Color.red;

        HideLevelPanel();
    }

    public void HomeButton()
    {
        soundManager.PlayButtonClickAudio();
        soundManager.DestroySoundManager();
        levelManager.LoadMainMenu();
    }
}
