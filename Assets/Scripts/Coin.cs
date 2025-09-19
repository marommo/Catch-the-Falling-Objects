using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1; // how many points this coin gives when collected (default 1)
    public float fallSpeed = 2f;         // מהירות בסיסית
    public float speedIncrease = 0.5f;   // תוספת מהירות לכל 20 נקודות
    public float maxExtraSpeed = 3f;     // גבול למהירות הנוספת
    [HideInInspector]
    public bool isSpecial = false; // set at spawn time

    [Header("Internal - do not edit usually")]
    public Sprite defaultSprite; // stored from Awake to allow resetting after special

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
                    GameManager gm = FindAnyObjectByType<GameManager>();
                    if (gm != null) gm.RegisterExitedCoin();
                }

                // return to pool or destroy
                CoinPool pool = GetComponentInParent<CoinPool>();
                if (pool != null) pool.ReturnToPool(gameObject);
                else
                {
                    CoinPool anyPool = FindAnyObjectByType<CoinPool>();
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
        // reset special state when reused
        if (isSpecial)
        {
            ResetToDefault();
        }
    }

    void Awake()
    {
        // store default sprite for this coin instance
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) defaultSprite = sr.sprite;
    }

    /// <summary>
    /// Mark this coin as special: change sprite and value.
    /// </summary>
    public void SetAsSpecial(Sprite specialSprite, int specialValue)
    {
        isSpecial = true;
        value = specialValue;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && specialSprite != null) sr.sprite = specialSprite;
    }

    public void ResetToDefault()
    {
        isSpecial = false;
        value = 1;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && defaultSprite != null) sr.sprite = defaultSprite;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (other.CompareTag("Player"))
        {
                Debug.Log($"Coin collected by player. Value: {value}");
                GameManager.AddScoreStatic(value);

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
                CoinPool anyPool = FindAnyObjectByType<CoinPool>();
                if (anyPool != null) anyPool.ReturnToPool(gameObject);
                else Destroy(gameObject);
            }
        }
    }
}
