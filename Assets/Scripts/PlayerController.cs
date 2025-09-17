using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;

    private float minX, maxX;

    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float halfWidth = (sr != null) ? sr.bounds.size.x / 2f : 0.5f;

        Camera cam = Camera.main;
        float screenHalfWidth = cam.orthographicSize * cam.aspect;
        minX = -screenHalfWidth + halfWidth;
        maxX = screenHalfWidth - halfWidth;
    }

    void Update()
    {
        // אם המשחק נגמר — לא מקבלים כניסת שחקן
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        float move = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * move * speed * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }
}
