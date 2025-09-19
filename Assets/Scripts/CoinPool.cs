using System.Collections.Generic;
using UnityEngine;

// Simple object pool for Coin prefabs. Pre-instantiates a number of inactive coins
// and provides SpawnFromPool/ReturnToPool methods.
public class CoinPool : MonoBehaviour
{
    public GameObject coinPrefab;
    public int poolSize = 20;

    private List<GameObject> pool;

    void Awake()
    {
        InitializePool();
    }

    public void InitializePool()
    {
        if (pool != null) return;
        pool = new List<GameObject>(poolSize);
        if (coinPrefab == null) return;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject go = Instantiate(coinPrefab, Vector3.zero, Quaternion.identity, transform);
            go.SetActive(false);
            pool.Add(go);
        }
    }

    public GameObject SpawnFromPool(Vector3 position)
    {
        if (pool == null) InitializePool();

        // try find inactive
        foreach (var go in pool)
        {
            if (!go.activeInHierarchy)
            {
                go.transform.position = position;
                // reset coin state if present
                Coin c = go.GetComponent<Coin>();
                if (c != null) c.handled = false;
                    if (c != null) c.ResetToDefault();
                go.SetActive(true);
                return go;
            }
        }

        // none available -> expand pool by instantiating a new one (optional)
        if (coinPrefab != null)
        {
            GameObject go = Instantiate(coinPrefab, position, Quaternion.identity, transform);
            pool.Add(go);
            return go;
        }

        return null;
    }

    public void ReturnToPool(GameObject coin)
    {
        if (coin == null) return;
        // mark handled to avoid double registration
        Coin c = coin.GetComponent<Coin>();
        if (c != null) c.handled = true;
        coin.SetActive(false);
        // optionally reset other state here
    }
}
