using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager Instance { get; private set; }
    private enum State
    {
        WaitingToSpawnNextWave,
        SpawningWave,
        WaitingForWaveToClear,
    }
    public event EventHandler OnWaveNumberChanged;
    [SerializeField] private List<Transform> spawnPositionTransformList;
    [SerializeField] private Transform nextWaveSpawnPositionTransform;

    [Header("Preparation time")]
    [SerializeField, Min(0f)] private float firstWavePreparationTime = 90f;
    [SerializeField, Min(0f)] private float preparationTimeBetweenWaves = 40f;

    [Header("Enemy count")]
    [SerializeField, Min(1)] private int firstWaveEnemyAmount = 5;
    [SerializeField, Min(1)] private int enemiesAddedPerWave = 5;

    [Header("Time between individual enemies")]
    [SerializeField, Min(0.1f)] private float minEnemySpawnInterval = 1.5f;
    [SerializeField, Min(0.1f)] private float maxEnemySpawnInterval = 2.5f;
    [SerializeField, Min(0f)] private float spawnSpreadRadius = 3f;

    private readonly List<Enemy> enemiesInWave = new List<Enemy>();
    private State state;
    private float nextWaveSpawnTimer;
    private int waveNumber;
    private float nextEnemySpawnTimer;
    private int remainingEnemySpawnAmount;
    private Vector3 spawnPosition;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        if (spawnPositionTransformList == null || spawnPositionTransformList.Count == 0)
        {
            Debug.LogError("EnemyWaveManager needs at least one spawn position.", this);
            enabled = false;
            return;
        }

        state = State.WaitingToSpawnNextWave;
        SelectNextSpawnPosition();
        nextWaveSpawnTimer = firstWavePreparationTime;
    }
    private void Update()
    {
        if (Time.deltaTime <= 0f || BuildingManager.Instance == null || BuildingManager.Instance.GetHQBuilding() == null)
        {
            return;
        }

        switch (state)
        {
            case State.WaitingToSpawnNextWave:
                nextWaveSpawnTimer = Mathf.Max(0f, nextWaveSpawnTimer - Time.deltaTime);
                if (nextWaveSpawnTimer <= 0f)
                {
                    SpawnWave();
                }
                break;
            case State.SpawningWave:
                if (remainingEnemySpawnAmount > 0)
                {
                    nextEnemySpawnTimer -= Time.deltaTime;
                    if (nextEnemySpawnTimer <= 0f)
                    {
                        nextEnemySpawnTimer = UnityEngine.Random.Range(minEnemySpawnInterval, Mathf.Max(minEnemySpawnInterval, maxEnemySpawnInterval));
                        Vector3 spawnOffset = UnityEngine.Random.insideUnitCircle * spawnSpreadRadius;
                        Enemy enemy = Enemy.Create(spawnPosition + spawnOffset);
                        enemiesInWave.Add(enemy);
                        remainingEnemySpawnAmount--;
                        if (remainingEnemySpawnAmount <= 0)
                        {
                            state = State.WaitingForWaveToClear;
                        }
                    }
                }
                break;
            case State.WaitingForWaveToClear:
                enemiesInWave.RemoveAll(enemy => enemy == null);
                if (enemiesInWave.Count == 0)
                {
                    SelectNextSpawnPosition();
                    nextWaveSpawnTimer = preparationTimeBetweenWaves;
                    state = State.WaitingToSpawnNextWave;
                }
                break;
        }
    }
    private void SpawnWave()
    {
        waveNumber++;

        remainingEnemySpawnAmount = firstWaveEnemyAmount + (waveNumber - 1) * enemiesAddedPerWave;
        nextEnemySpawnTimer = 0f;
        state = State.SpawningWave;
        OnWaveNumberChanged?.Invoke(this, EventArgs.Empty);
    }
    private void SelectNextSpawnPosition()
    {
        spawnPosition = spawnPositionTransformList[UnityEngine.Random.Range(0, spawnPositionTransformList.Count)].position;
        if (nextWaveSpawnPositionTransform != null)
        {
            nextWaveSpawnPositionTransform.position = spawnPosition;
        }
    }
    public int GetWaveNumber()
    {
        return waveNumber;
    }
    public float GetNextWaveSpawnTimer()
    {
        return nextWaveSpawnTimer;
    }
    public Vector3 GetSpawnPosition()
    {
        return spawnPosition;
    }
}
