using UnityEngine;

// Place this GameObject with a BoxCollider2D (IsTrigger = true) below the visible screen.
// It will detect coins that pass below the play area and notify the GameManager.
public class GameBottomDetector : MonoBehaviour
{
    [Tooltip("If true, the detector will also scan active coins each frame and register those below the threshold. Use if OnTriggerEnter2D isn't reliable.")]
    public bool enableScanFallback = true;

    // Y position below which coins are considered exited. If 0, will be set from collider position.
    public float detectY = 0f;

    void Start()
    {
        if (detectY == 0f)
        {
            // default to this transform's Y
            detectY = transform.position.y;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        // Expect coins to have a tag or component 'Coin' — we check by component for safety
        Coin coin = other.GetComponent<Coin>();
        if (coin != null && !coin.handled)
        {
            Debug.Log("BottomDetector: coin entered trigger -> register exited coin");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterExitedCoin();
            }
            else
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null) gm.RegisterExitedCoin();
            }

            // Return coin to pool if possible to avoid instantiation overhead
            CoinPool pool = other.GetComponentInParent<CoinPool>();
            if (pool != null)
            {
                pool.ReturnToPool(other.gameObject);
            }
            else
            {
                CoinPool anyPool = FindObjectOfType<CoinPool>();
                if (anyPool != null) anyPool.ReturnToPool(other.gameObject);
                else Destroy(other.gameObject);
            }
        }
    }

    void Update()
    {
        if (!enableScanFallback) return;

        // scan all active coins in scene and register those below detectY
        Coin[] coins = FindObjectsOfType<Coin>();
        foreach (var coin in coins)
        {
            if (coin == null) continue;
            if (coin.handled) continue;
            if (!coin.gameObject.activeInHierarchy) continue;

            if (coin.transform.position.y < detectY)
            {
                Debug.Log("BottomDetector(scan): coin below detectY -> register exited coin");
                // mark handled to avoid double
                coin.handled = true;
                if (GameManager.Instance != null) GameManager.Instance.RegisterExitedCoin();
                else
                {
                    GameManager gm = FindObjectOfType<GameManager>();
                    if (gm != null) gm.RegisterExitedCoin();
                }

                // return to pool or destroy
                CoinPool pool = coin.GetComponentInParent<CoinPool>();
                if (pool != null) pool.ReturnToPool(coin.gameObject);
                else
                {
                    CoinPool anyPool = FindObjectOfType<CoinPool>();
                    if (anyPool != null) anyPool.ReturnToPool(coin.gameObject);
                    else Destroy(coin.gameObject);
                }
            }
        }
    }
}
