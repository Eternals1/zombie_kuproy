using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;         // FIX BUTTON ERROR
using TMPro;
using System.Collections.Generic;   // FIX LIST ERROR

public enum GameState
{
    Menu,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public GameState currentState = GameState.Menu;

    


    [Header("UI References")]
    public GameObject menuPanel;
    public GameObject gameUIPanel;
    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI expText; 

    [Header("Score")]
    public int score = 0;

    private PlayerController player;
    private PowerUpSystem playerPowerUp;

    [Header("Power Up UI")]
    public GameObject powerUpPanel;
    public Button[] powerUpButtons;
    public TextMeshProUGUI[] powerUpTexts;


    // -------------------------------------------------------------
    // Awake
    // -------------------------------------------------------------
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }


    // -------------------------------------------------------------
    // Start
    // -------------------------------------------------------------
    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.GetComponent<PlayerController>();
            playerPowerUp = playerObj.GetComponent<PowerUpSystem>();
        }

        UpdateScoreUI();
        UpdateHealthUI();
        ShowMenu();

        powerUpPanel.SetActive(false);
    }


    // -------------------------------------------------------------
    // Start Game
    // -------------------------------------------------------------
    public void StartGame()
    {
        currentState = GameState.Playing;
        
        SetCursorVisible(false);


        score = 0;
        player.currentHealth = player.maxHealth;

        UpdateScoreUI();
        UpdateHealthUI();

        menuPanel.SetActive(false);
        gameUIPanel.SetActive(true);
        gameOverPanel.SetActive(false);
    }


    // -------------------------------------------------------------
    // Game Over
    // -------------------------------------------------------------
    public void GameOver()
    {
        currentState = GameState.GameOver;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        gameOverPanel.SetActive(true);
        gameUIPanel.SetActive(false);

        finalScoreText.text = "Score: " + score;
    }


    // -------------------------------------------------------------
    // Back to menu
    // -------------------------------------------------------------
    public void BackToMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    // -------------------------------------------------------------
    // Score
    // -------------------------------------------------------------
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }


    // -------------------------------------------------------------
    // Health
    // -------------------------------------------------------------
    public void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "HP: " + player.currentHealth;
    }

    public void UpdateExpUI(int current, int toNext, int level)
    {
        if (expText != null)
        {
            expText.text = $"Lv {level}  EXP: {current}/{toNext}";
        }
    }



    // -------------------------------------------------------------
    // Show Menu
    // -------------------------------------------------------------
    void ShowMenu()
    {
        currentState = GameState.Menu;

        menuPanel.SetActive(true);
        gameUIPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }


    // -------------------------------------------------------------
    // LEVEL-UP → Munculkan 3 Power Up
    // -------------------------------------------------------------
    public void ShowPowerUpChoices()
    {
        SetCursorVisible(true);
        if (playerPowerUp == null) return;

        var candidates = playerPowerUp.GetAvailablePowerUps();
        if (candidates.Count == 0) return;

        // PICK 3 acak
        List<PowerUpState> picked = new List<PowerUpState>();
        for (int i = 0; i < 3 && candidates.Count > 0; i++)
        {
            int idx = Random.Range(0, candidates.Count);
            picked.Add(candidates[idx]);
            candidates.RemoveAt(idx);
        }

        powerUpPanel.SetActive(true);
         // PAUSE game

        // Assign tombol
        for (int i = 0; i < powerUpButtons.Length; i++)
        {
            if (i < picked.Count)
            {
                var pu = picked[i];
                powerUpButtons[i].gameObject.SetActive(true);
                powerUpTexts[i].text = pu.type.ToString() + " Lv." + (pu.level + 1);

                int capturedIndex = i;
                powerUpButtons[i].onClick.RemoveAllListeners();
                powerUpButtons[i].onClick.AddListener(() =>
                {
                    playerPowerUp.ApplyPowerUp(picked[capturedIndex].type);
                    ClosePowerUpPanel();
                });
            }
            else
            {
                powerUpButtons[i].gameObject.SetActive(false);
            }
        }
    }


    // -------------------------------------------------------------
    // Close Level Up Panel
    // -------------------------------------------------------------
    public void ClosePowerUpPanel()
    {
        powerUpPanel.SetActive(false);
        currentState = GameState.Playing;
        SetCursorVisible(false);
    }

    public void SetCursorVisible(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Confined;
    }
}
