using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Neighbor neighbor;

    public GameObject OverUI;

    public int score = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int value)
    {
        score += value;
    }

    public void DamageNeighbor(float dmg)
    {
        neighbor.TakeDamage(dmg);
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        Debug.Log("GAME OVER");
        int hpBonus = Mathf.FloorToInt(neighbor.hp);
        ScoreManager.Instance.AddScore(hpBonus);
        ScoreManager.Instance.SaveBestScore();
        OverUI.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}