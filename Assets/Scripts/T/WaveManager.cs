using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Serializable]
    public struct EnemySpawnGroup
    {
        public GameObject enemyPrefab;
        public int enemyCount;
    }

    [Serializable]
    public struct Wave
    {
        public List<EnemySpawnGroup> spawnGroups;
    }

    [Header("Wave Configuration")]
    [SerializeField] private List<Wave> waves = new();
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 0.5f;
    [SerializeField] private float timeBetweenWaves = 3f;
    private int currentIndex = -1;

    [Header("Enemy Tracking")]
    [SerializeField] private List<GameObject> activeEnemies = new();

    private void Start()
    {
        Instance = this;
        StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        while (currentIndex < waves.Count - 1)
        {
            currentIndex++;

            Debug.Log($"Wave {currentIndex + 1}");

            for (int i = 0; i < waves[currentIndex].spawnGroups.Count; i++)
            {
                for (int j = 0; j < waves[currentIndex].spawnGroups[i].enemyCount; j++)
                {
                    int randomIndex = UnityEngine.Random.Range(0, spawnPoints.Length);
                    GameObject enemy = Instantiate(waves[currentIndex].spawnGroups[i].enemyPrefab, spawnPoints[randomIndex].position, Quaternion.identity);
                    activeEnemies.Add(enemy);

                    yield return new WaitForSeconds(spawnInterval);
                }
            }

            yield return new WaitForSeconds(timeBetweenWaves);
        }

        Debug.Log("Wave ended");
    }

    public void RemoveEnemyFromList()
    {

    }
}
