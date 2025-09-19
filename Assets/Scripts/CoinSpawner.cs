using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public GameObject specialCoinPrefab; // optional special coin that gives extra points
    public CoinPool coinPool; // optional, assign in inspector to use pooling
    [Range(0f, 1f)]
    public float specialChance = 0.15f; // 15% chance by default (raised to make testing easier)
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
        // Decide whether to spawn a special coin
        bool spawnSpecial = (specialCoinPrefab != null) && (Random.value < specialChance);

        // spawn using the regular coin prefab/pool so timing/order is identical
        GameObject spawned = null;
        if (coinPool != null)
        {
            spawned = coinPool.SpawnFromPool(spawnPos);
            if (spawned == null)
            {
                spawned = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            }
        }
        else
        {
            spawned = Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }

        if (spawned != null)
        {
            // if we should make this one special, configure it now
            if (spawnSpecial)
            {
                Debug.Log($"CoinSpawner: converting spawned coin to SPECIAL at x={spawnPos.x:F2}");
                Coin c = spawned.GetComponent<Coin>();
                if (c != null)
                {
                    // use the sprite from specialCoinPrefab's SpriteRenderer if available
                    Sprite specialSprite = null;
                    if (specialCoinPrefab != null)
                    {
                        SpriteRenderer spr = specialCoinPrefab.GetComponent<SpriteRenderer>();
                        if (spr != null) specialSprite = spr.sprite;
                    }
                    c.SetAsSpecial(specialSprite, 3);
                }
            }
        }

        // inform GameManager that a coin was spawned (do this after pool/instantiate)
        GameManager.RegisterSpawned();
    }
}
