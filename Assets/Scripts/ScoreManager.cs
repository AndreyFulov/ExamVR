using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int score = 0;
    public TMP_Text scoreText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Счёт: " + score;
    }

    public int GetScore()
    {
        return score;
    }
    public void SaveBestScore()
{
    int best = PlayerPrefs.GetInt("BestScore", 0);

    if (score > best)
    {
        PlayerPrefs.SetInt("BestScore", score);
        PlayerPrefs.Save();
    }
}
}