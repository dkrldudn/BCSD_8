using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private GameObject skeletonPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxEnemies = 25;

    [SerializeField] private float minPlayerDistance = 2f;

    [Range(0f, 1f)]
    [SerializeField] private float skeletonChance = 0.25f;

    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float spawnClearRadius = 0.5f;

    [Header("Difficulty Settings")]
    [SerializeField] private float difficultyStepTime = 60f;
    [SerializeField] private float spawnIntervalDecrease = 0.4f;
    [SerializeField] private float minSpawnInterval = 1.4f;

    [SerializeField] private int startingMaxEnemies = 9;
    [SerializeField] private int enemiesIncrease = 4;

    [SerializeField] private float skeletonChanceIncrease = 0.1f;

    private float elapsedTime;
    private int lastDifficultyLevel = 0;

    private float spawnTimer = 1f;

    private List<GameObject> spawnedEnemies = new List<GameObject>();

    private void Update()
    {   
        if(GameManager.Instance != null && GameManager.Instance.IsGameFinished)
            return;

        elapsedTime += Time.deltaTime;

        int level = DifficultyLevel;

        if(level != lastDifficultyLevel)
        {
            lastDifficultyLevel = level;
            Debug.Log("난이도 상승: " + (level+1) + "단계");
        }

        spawnTimer -= Time.deltaTime;

        if(spawnTimer > 0f)
            return;

        //난이도에 따른 생성 간격
        spawnTimer = Mathf.Max(minSpawnInterval, spawnInterval - level * spawnIntervalDecrease);

        spawnedEnemies.RemoveAll(enemy => enemy == null);

        //난이도에 따른 최대 몬스터 수
        int currentMaxEnemies = Mathf.Min(maxEnemies, startingMaxEnemies + level * enemiesIncrease);

        if(spawnedEnemies.Count >= currentMaxEnemies)
            return;
 
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if(player == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        Transform spawnPoint = GetSpawnPoint();

        if(spawnPoint == null)
            return;

        float currentSkeletonChance = Mathf.Clamp01(skeletonChance + DifficultyLevel * skeletonChanceIncrease);

        GameObject prefab = Random.value < currentSkeletonChance ? skeletonPrefab : slimePrefab;

        if(prefab == null)
            return;

        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if(enemyAI != null)
        {
            enemyAI.SetTarget(player);
        }

        spawnedEnemies.Add(enemy);
    }

    private Transform GetSpawnPoint()
    {
        int startIndex = Random.Range(0, spawnPoints.Length);

        for(int i=0; i<spawnPoints.Length; i++)
        {
            int index = (startIndex+i) % spawnPoints.Length;

            Transform point = spawnPoints[index];

            if(point == null)
                continue;

            float distance = Vector2.Distance(point.position, player.position);

            //플레이어와 너무 가까우면 제외
            if(distance < minPlayerDistance)
                continue;

            //이미 몬스터가 있는 위치는 제외
            if(Physics2D.OverlapCircle(point.position, spawnClearRadius, enemyLayer))
                continue;

            return point;
        }

        return null;
    }

    private int DifficultyLevel => Mathf.Clamp(Mathf.FloorToInt(elapsedTime / difficultyStepTime), 0, 4);
}
