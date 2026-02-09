using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public Text scoreText;
    public Text comboText;
    public Text healthText;
    public GameObject gameOverPanel;
    
    private int score = 0;
    private int health = 3;
    private int combo = 0;
    private float comboTimer = 0f;
    private bool isGameOver = false;
    
    void Awake()
    {
        Time.timeScale = 1f;
        
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("GameManager Instance created");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        health = 3;
        isGameOver = false;
        UpdateUI();
        Debug.Log("GameManager Started. Health: " + health);
    }
    
    void Update()
    {
        if (isGameOver) return;
        
        if (combo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                combo = 0;
                UpdateComboText();
            }
        }
    }
    
    public void AddScore(int points)
    {
        if (isGameOver) return;
        
        combo++;
        comboTimer = 1f;
        
        int total = points * combo;
        score += total;
        
        Debug.Log("Score: " + score + " Combo: " + combo);
        
        UpdateScoreText();
        UpdateComboText();
        
        if (combo >= 3)
        {
            Time.timeScale = 0.4f;
            Invoke("ResetTime", 0.3f);
        }
    }
    
    void ResetTime()
    {
        Time.timeScale = 1f;
    }
    
    public void LoseHealth()
    {
        if (isGameOver) return;
        
        health--;
        Debug.Log("Health: " + health);
        
        UpdateHealthText();
        
        if (health <= 0)
        {
            health = 0;
            GameOver();
        }
    }
    
    void GameOver()
    {
        isGameOver = true;
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        
        Time.timeScale = 0;
    }
    
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    void UpdateUI()
    {
        UpdateScoreText();
        UpdateComboText();
        UpdateHealthText();
    }
    
    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
    
    void UpdateComboText()
    {
        if (comboText != null)
        {
            if (combo > 1)
                comboText.text = combo + "x COMBO!";
            else
                comboText.text = "";
        }
    }
    
    void UpdateHealthText()
    {
        if (healthText != null)
            healthText.text = "♥ " + health;
    }
}