using UnityEngine;

public class Coin : MonoBehaviour
{
    public float fallSpeed = 2f;         // מהירות בסיסית
    public float speedIncrease = 0.5f;   // תוספת מהירות לכל 20 נקודות
    public float maxExtraSpeed = 3f;     // גבול למהירות הנוספת

    void Update()
    {
        // אם המשחק נגמר — לא זזים
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        float extraSpeed = 0f;
        if (GameManager.Instance != null)
        {
            int steps = GameManager.Instance.Score / 20;
            extraSpeed = Mathf.Min(steps * speedIncrease, maxExtraSpeed);
        }

        transform.Translate(Vector3.down * (fallSpeed + extraSpeed) * Time.deltaTime);

        // בדיקה אם הגיע מתחת לחלק התחתון של המסך -> החמצה
        // Fallback: also check camera bottom in case the trigger/scan doesn't catch it.
        if (!handled && Camera.main != null)
        {
            float camZ = Mathf.Abs(Camera.main.transform.position.z);
            float bottomY = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, camZ)).y;
            if (transform.position.y < bottomY)
            {
                Debug.Log("Coin (fallback): passed bottom -> registering exited coin");
                // mark handled and register
                handled = true;
                if (GameManager.Instance != null) GameManager.Instance.RegisterExitedCoin();
                else
                {
                    GameManager gm = FindObjectOfType<GameManager>();
                    if (gm != null) gm.RegisterExitedCoin();
                }

                // return to pool or destroy
                CoinPool pool = GetComponentInParent<CoinPool>();
                if (pool != null) pool.ReturnToPool(gameObject);
                else
                {
                    CoinPool anyPool = FindObjectOfType<CoinPool>();
                    if (anyPool != null) anyPool.ReturnToPool(gameObject);
                    else Destroy(gameObject);
                }
            }
        }
    }

    // Flag to avoid double-handling a coin in the same frame
    [HideInInspector]
    public bool handled = false;

    void OnEnable()
    {
        // reset handled flag when coin is reused from pool
        handled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin collided with Player -> adding score");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }
            else
            {
                GameManager gm = FindObjectOfType<GameManager>();
                if (gm != null) gm.AddScore(1);
            }

            // mark handled to avoid double processing
            handled = true;

            // Return to pool if available, otherwise destroy
            CoinPool pool = GetComponentInParent<CoinPool>();
            if (pool != null)
            {
                pool.ReturnToPool(gameObject);
            }
            else
            {
                // try find any pool in scene
                CoinPool anyPool = FindObjectOfType<CoinPool>();
                if (anyPool != null) anyPool.ReturnToPool(gameObject);
                else Destroy(gameObject);
            }
        }
    }
}
