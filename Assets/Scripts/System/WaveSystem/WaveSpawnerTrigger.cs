using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawnerTrigger : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string name = "Wave";
        public GameObject[] enemyPrefabs;
        public int enemyCount = 3;
        public float spawnDelay = 0.4f;
    }

    [Header("Waves")]
    public Wave[] waves;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Arena Walls")]
    public GameObject[] wallsToEnable;
    public bool enableWallsDuringFight = true;


    [Header("Settings")]
    public bool startOnlyOnce = true;
    public float delayBetweenWaves = 1.5f;

    [Header("Debug")]
    public bool autoStartInPlayMode = false;
    public bool debugLogs = true;

    private bool started;
    private bool finished;

    private readonly List<GameObject> aliveEnemies = new List<GameObject>();

    private void Start()
    {
        if (debugLogs)
            Debug.Log($"[WaveSpawner] Ready on: {gameObject.name}", this);

        if (autoStartInPlayMode)
        {
            if (debugLogs)
                Debug.Log("[WaveSpawner] AutoStart enabled -> starting waves", this);

            StartWaves();
        }
    }

    private void SetWallsActive(bool active)
    {
        if (!enableWallsDuringFight) return;
        if (wallsToEnable == null) return;

        for (int i = 0; i < wallsToEnable.Length; i++)
        {
            if (wallsToEnable[i] != null)
                wallsToEnable[i].SetActive(active);
        }

        if (debugLogs)
            Debug.Log($"[WaveSpawner] Walls set active = {active}", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (debugLogs)
            Debug.Log($"[WaveSpawner] Trigger entered by: {other.name} (tag={other.tag}, layer={other.gameObject.layer})", this);

        if (finished)
        {
            if (debugLogs)
                Debug.Log("[WaveSpawner] Ignored trigger: already FINISHED", this);
            return;
        }

        if (startOnlyOnce && started)
        {
            if (debugLogs)
                Debug.Log("[WaveSpawner] Ignored trigger: already STARTED (startOnlyOnce)", this);
            return;
        }

        if (!other.CompareTag("Player"))
        {
            if (debugLogs)
                Debug.Log("[WaveSpawner] Ignored trigger: not Player tag", this);
            return;
        }

        if (debugLogs)
            Debug.Log("[WaveSpawner] Player entered -> START WAVES", this);

        StartWaves();
    }

    public void StartWaves()
    {
        if (started)
        {
            if (debugLogs)
                Debug.Log("[WaveSpawner] StartWaves() ignored: already started", this);
            return;
        }

        started = true;
        
        SetWallsActive(true); // ENABLE WALLS

        if (debugLogs)
            Debug.Log("[WaveSpawner] Waves started!", this);

        StartCoroutine(WaveRoutine());
    }

    private IEnumerator WaveRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            Wave wave = waves[i];

            if (debugLogs)
                Debug.Log($"[WaveSpawner] Spawning Wave {i + 1}/{waves.Length}: {wave.name} (count={wave.enemyCount})", this);

            yield return StartCoroutine(SpawnWave(wave));

            if (debugLogs)
                Debug.Log($"[WaveSpawner] Waiting for Wave {i + 1} to be cleared...", this);

            yield return StartCoroutine(WaitUntilWaveCleared());

            if (debugLogs)
                Debug.Log($"[WaveSpawner] Wave {i + 1} cleared!", this);

            yield return new WaitForSeconds(delayBetweenWaves);
        }

        finished = true;

        SetWallsActive(false); // DISABLE WALLS

        if (debugLogs)
            Debug.Log("[WaveSpawner] All waves finished!", this);
    }

    private IEnumerator SpawnWave(Wave wave)
    {
        if (wave.enemyPrefabs == null || wave.enemyPrefabs.Length == 0)
        {
            Debug.LogWarning($"[WaveSpawner] Wave '{wave.name}' has no enemy prefabs!", this);
            yield break;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[WaveSpawner] No spawn points assigned!", this);
            yield break;
        }

        // Make a shuffled list of spawn indices (unique usage)
        List<int> spawnOrder = new List<int>();
        for (int i = 0; i < spawnPoints.Length; i++)
            spawnOrder.Add(i);

        // Shuffle (Fisher-Yates)
        for (int i = 0; i < spawnOrder.Count; i++)
        {
            int r = Random.Range(i, spawnOrder.Count);
            (spawnOrder[i], spawnOrder[r]) = (spawnOrder[r], spawnOrder[i]);
        }

        for (int i = 0; i < wave.enemyCount; i++)
        {
            int spawnIndex = spawnOrder[i % spawnOrder.Count]; // unique until we run out
            SpawnOneEnemy(wave, spawnIndex);

            yield return new WaitForSeconds(wave.spawnDelay);
        }
    }

    private void SpawnOneEnemy(Wave wave, int spawnIndex)
    {
        Transform sp = spawnPoints[spawnIndex];
        GameObject prefab = wave.enemyPrefabs[Random.Range(0, wave.enemyPrefabs.Length)];

        // small offset so it doesn't clip ground
        Vector3 pos = sp.position + Vector3.up * 0.2f;

        GameObject enemy = Instantiate(prefab, pos, sp.rotation);
        aliveEnemies.Add(enemy);

        if (debugLogs)
            Debug.Log($"[WaveSpawner] Spawned enemy: {enemy.name} at {sp.name}", this);
    }

    private IEnumerator WaitUntilWaveCleared()
    {
        while (true)
        {
            aliveEnemies.RemoveAll(e => e == null);

            if (aliveEnemies.Count == 0)
                yield break;

            yield return null;
        }
    }
}
