using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject winPanel;

    private int score = 0;
    private int totalCoins;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        UpdateScoreText();
        if (winPanel != null) winPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();

        if (score >= totalCoins)
        {
            WinGame();
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score + " / " + totalCoins;
    }

    void WinGame()
    {
        Debug.Log("Player thang! Da nhat het Coin.");
        if (winPanel != null) winPanel.SetActive(true);
    }
}
