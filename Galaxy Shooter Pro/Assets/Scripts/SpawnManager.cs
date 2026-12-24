
using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Spawn References")]
    [SerializeField]
    private GameObject _enemyPrefab;

    [SerializeField]
    private GameObject _enemyContainer;

    [SerializeField]
    private GameObject[] powerups;

    [Header("Spawn Settings")]
    [SerializeField, Min(0.1f)]
    private float _enemySpawnInterval = 2.5f;

    [SerializeField]
    private float _initialSpawnDelay = 3.0f;

    private bool _hasStartedSpawning = false;
    private bool _stopSpawning = false;

    public void StartSpawning()
    {
        // Prevent duplicate spawning routines.
        if (_hasStartedSpawning || _stopSpawning)
        {
            return;
        }

        _hasStartedSpawning = true;

        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnPowerupRoutine());
    }

    private IEnumerator SpawnEnemyRoutine()
    {
        if (_enemyPrefab == null ||
            _enemyContainer == null)
        {
            Debug.LogError("Enemy spawn references are missing.");
            yield break;
        }

        yield return new WaitForSeconds(_initialSpawnDelay);

        while (!_stopSpawning)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-8f, 8f),
                7f,
                0f
            );

            Instantiate(
                _enemyPrefab,
                spawnPosition,
                Quaternion.identity,
                _enemyContainer.transform
            );

            yield return new WaitForSeconds(
                _enemySpawnInterval
            );
        }
    }

    private IEnumerator SpawnPowerupRoutine()
    {
        if (powerups == null || powerups.Length == 0)
        {
            Debug.LogWarning("No power-ups assigned.");
            yield break;
        }

        yield return new WaitForSeconds(_initialSpawnDelay);

        while (!_stopSpawning)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-8f, 8f),
                7f,
                0f
            );

            int randomPowerup = Random.Range(
                0,
                powerups.Length
            );

            if (powerups[randomPowerup] != null)
            {
                Instantiate(
                    powerups[randomPowerup],
                    spawnPosition,
                    Quaternion.identity
                );
            }

            yield return new WaitForSeconds(
                Random.Range(3, 8)
            );
        }
    }

    public void OnPlayerDeath()
    {
        _stopSpawning = true;

        StopAllCoroutines();
    }
}
