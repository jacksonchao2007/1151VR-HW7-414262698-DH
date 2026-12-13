using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("遊戲參數")]
    public float gameTime = 60f;
    public bool isGameOver = false;

    [Header("UI 元件")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI timerText;

    private int currentMoney = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        gameTime -= Time.deltaTime;
        if (gameTime <= 0f)
        {
            gameTime = 0f;
            EndGame();
        }
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        if (isGameOver) return;
        currentMoney += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = $"Money: {currentMoney}";
        
        if (timerText != null)
            timerText.text = $"Time: {Mathf.CeilToInt(gameTime)}s";
    }

    private void EndGame()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        if (timerText != null)
            timerText.text = "Time: 0s (Game Over)";
    }
}