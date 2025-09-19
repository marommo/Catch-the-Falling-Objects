using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public CoinPool coinPool; // optional, assign in inspector to use pooling
    public float spawnInterval = 1.0f;
    public float spawnXMargin = 0.05f;
    public float minSpawnInterval = 0.25f; // לא נרצה שייפתחו מטבעות יותר מהר מזה

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // אם המשחק נגמר — מפסיקים את הספאון
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
                yield break;

            SpawnCoin();

            float interval = spawnInterval;
            if (GameManager.Instance != null)
            {
                int speedIncreaseSteps = GameManager.Instance.Score / 20;
                interval = spawnInterval / (1 + speedIncreaseSteps);
                interval = Mathf.Max(interval, minSpawnInterval); // גבול תחתון
            }

            yield return new WaitForSeconds(interval);
        }
    }

    void SpawnCoin()
    {
        if (coinPrefab == null || cam == null) return;

        float xViewport = Random.Range(spawnXMargin, 1f - spawnXMargin);
        Vector3 spawnPos = cam.ViewportToWorldPoint(new Vector3(xViewport, 1.1f, Mathf.Abs(cam.transform.position.z)));
        spawnPos.z = 0f;
        // Revert: always instantiate new coins to restore original behavior
        if (coinPool != null)
        {
            GameObject spawned = coinPool.SpawnFromPool(spawnPos);
            if (spawned == null)
            {
                // fallback to Instantiate if pool couldn't spawn
                Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            }
        }
        else
        {
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }

        // inform GameManager that a coin was spawned (do this after pool/instantiate)
        GameManager.RegisterSpawned();
    }
}
