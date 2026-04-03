using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public GameObject enemyPrefab;

    public GameManager manger;
    public Transform[] spawnPoints;

    public int currentWave = 0;
    public int maxWaves = 5;

    [Header("Preparation")]
    public float preparationTime = 30f;
    private float timer;

    public GameTimer gameTimer;

    private bool isWaveActive = false;

    void Start()
    {
        StartPreparation();
    }

    void Update()
    {
        if (!isWaveActive)
        {
            // ⏳ режим подготовки
            timer -= Time.deltaTime;
            gameTimer.SetPreparationTime(timer);

            if (timer <= 0)
            {
                StartWave();
            }
        }
        else
        {
            // ⚔️ ждём пока враги умрут
            if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
            {
                EndWave();
            }
        }
    }

    void StartPreparation()
    {
        isWaveActive = false;
        timer = preparationTime;

        Debug.Log("Preparation started");
    }

    void StartWave()
    {
        currentWave++;
        isWaveActive = true;

        int count = 3 + (currentWave - 1) * 2;

        for (int i = 0; i < count; i++)
        {
            SpawnEnemy();
        }
        gameTimer.ShowWave();
        Debug.Log("Wave " + currentWave + " started");
    }
    public bool isWin = false;
    void EndWave()
    {
        Debug.Log("Wave " + currentWave + " ended");
        ScoreManager.Instance.AddScore(50);
        if (currentWave >= maxWaves)
        {
            Debug.Log("YOU WIN");
            manger.GameOver();
            return;
        }

        StartPreparation();
    }

    void SpawnEnemy()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(enemyPrefab, point.position, Quaternion.identity);
    }
}