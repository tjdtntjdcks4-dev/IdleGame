using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float respawnDelay = 3f;

    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private readonly Dictionary<Transform, Coroutine> respawnCoroutines = new Dictionary<Transform, Coroutine>();

    private bool canSpawn = true;

    public bool CanSpawn => canSpawn;

    private void Start()
    {
        SpawnAllEnemies();
    }

    public void SpawnAllEnemies()
    {
        if (!canSpawn)
            return;

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("EnemySpawnManager: spawnPoints가 비어 있습니다.");
            return;
        }

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            SpawnEnemy(spawnPoints[i]);
        }
    }

    private void SpawnEnemy(Transform spawnPoint)
    {
        if (!canSpawn)
            return;

        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawnManager: enemyPrefab이 설정되지 않았습니다.");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError("EnemySpawnManager: spawnPoint가 비어 있습니다.");
            return;
        }

        GameObject enemyObject = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        EnemyStats enemyStats = enemyObject.GetComponent<EnemyStats>();

        if (enemyStats == null)
        {
            Debug.LogError("EnemySpawnManager: 생성된 적에 EnemyStats가 없습니다.");
            Destroy(enemyObject);
            return;
        }

        spawnedEnemies.Add(enemyObject);

        enemyStats.OnDead += () =>
        {
            HandleEnemyDead(enemyObject, spawnPoint);
        };

        Debug.Log($"{enemyObject.name} 스폰 완료");
    }

    private void HandleEnemyDead(GameObject enemyObject, Transform spawnPoint)
    {
        spawnedEnemies.Remove(enemyObject);

        if (!canSpawn)
            return;

        if (spawnPoint == null)
            return;

        if (respawnCoroutines.ContainsKey(spawnPoint))
            return;

        Coroutine coroutine = StartCoroutine(RespawnAfterDelay(spawnPoint));
        respawnCoroutines.Add(spawnPoint, coroutine);
    }

    private IEnumerator RespawnAfterDelay(Transform spawnPoint)
    {
        Debug.Log($"{respawnDelay}초 뒤 적 재스폰 예정");

        yield return new WaitForSeconds(respawnDelay);

        respawnCoroutines.Remove(spawnPoint);

        if (!canSpawn)
            yield break;

        SpawnEnemy(spawnPoint);
    }

    public void StopSpawningAndClearEnemies()
    {
        canSpawn = false;

        StopAllRespawnCoroutines();
        ClearSpawnedEnemies();

        Debug.Log("EnemySpawnManager: 적 스폰 중지 및 현재 적 제거 완료");
    }

    public void ResumeSpawning()
    {
        if (canSpawn)
            return;

        canSpawn = true;

        SpawnAllEnemies();

        Debug.Log("EnemySpawnManager: 적 스폰 재개");
    }

    private void StopAllRespawnCoroutines()
    {
        foreach (Coroutine coroutine in respawnCoroutines.Values)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        respawnCoroutines.Clear();
    }

    private void ClearSpawnedEnemies()
    {
        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            GameObject enemy = spawnedEnemies[i];

            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        spawnedEnemies.Clear();
    }
}