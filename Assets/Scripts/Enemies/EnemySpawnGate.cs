using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawnGate : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Min(1)] private int totalEnemies = 10;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float fallbackRadius = 2f;
    [SerializeField] private float navMeshSampleRadius = 2f;

    [Header("Timing & Gate")]
    [SerializeField] private bool triggerOnPlayerEnter = true;
    [SerializeField] private bool triggerOnce = true;
    [SerializeField, Min(0f)] private float spawnInterval = 0.35f;
    [SerializeField] private GameObject gateToDisableOnStart;

    [Header("Victory")]
    [SerializeField] private VictoryScreen victoryScreen;

    private int aliveEnemies;
    private bool victoryTriggered;
    private bool spawnFinished;

    private bool hasTriggered;
    private int spawnedCount;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggerOnPlayerEnter)
        {
            return;
        }

        if (triggerOnce && hasTriggered)
        {
            return;
        }

        if (!other.GetComponentInParent<PlayerHealth>())
        {
            return;
        }

        ActivateGate();
    }

    public void ActivateGate()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("[EnemySpawnGate] Falta asignar enemyPrefab.", this);
            return;
        }

        if (triggerOnce && hasTriggered)
        {
            return;
        }

        hasTriggered = true;
        spawnedCount = 0;
        aliveEnemies = 0;
        spawnFinished = false;
        victoryTriggered = false;

        if (gateToDisableOnStart != null)
        {
            gateToDisableOnStart.SetActive(false);
        }

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = spawnInterval > 0f ? new WaitForSeconds(spawnInterval) : null;

        while (spawnedCount < totalEnemies)
        {
            Transform point = GetNextSpawnPoint();
            Vector3 position = point != null
                ? point.position
                : transform.position + RandomHorizontalOffset(fallbackRadius);
            Quaternion rotation = point != null ? point.rotation : transform.rotation;

            if (navMeshSampleRadius > 0f &&
                NavMesh.SamplePosition(position, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
            {
                position = hit.position;
            }

            GameObject enemy = Instantiate(enemyPrefab, position, rotation);
            aliveEnemies++;
            spawnedCount++;

            EnemyDeathNotifier notifier = enemy.GetComponent<EnemyDeathNotifier>();
            if (notifier == null)
            {
                notifier = enemy.AddComponent<EnemyDeathNotifier>();
            }
            notifier.Init(this);

            if (wait != null && spawnedCount < totalEnemies)
            {
                yield return wait;
            }
        }

        spawnFinished = true;
        CheckVictory();
    }

    internal void NotifyEnemyDestroyed()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        CheckVictory();
    }

    private void CheckVictory()
    {
        if (victoryTriggered || !spawnFinished || aliveEnemies > 0)
        {
            return;
        }

        victoryTriggered = true;
        if (victoryScreen != null)
        {
            victoryScreen.Show();
        }
    }

    private Transform GetNextSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            return null;
        }

        return spawnPoints[spawnedCount % spawnPoints.Length];
    }

    private static Vector3 RandomHorizontalOffset(float radius)
    {
        Vector2 circle = Random.insideUnitCircle * radius;
        return new Vector3(circle.x, 0f, circle.y);
    }
}