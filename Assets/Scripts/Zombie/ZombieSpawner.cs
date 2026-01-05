using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public Transform leftSpawnPoints;
    public Transform rightSpawnPoints;

    public float levelMinX = -25f;
    public float levelMaxX = 58f;

    public float spawnInterval = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        bool spawnFromLeft = Random.value < 0.5f;

        Transform spawnPoint;
        float direction;

        if (spawnFromLeft)
        {
            spawnPoint = leftSpawnPoints;
            direction = 1f;   // move right
        }
        else
        {
            spawnPoint = rightSpawnPoints;
            direction = -1f;  // move left
        }

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        enemy.GetComponent<Zombie>()
             .Init(direction, levelMinX, levelMaxX);
    }
}
