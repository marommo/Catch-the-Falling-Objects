using UnityEngine;

// SpecialCoin inherits Coin behavior but sets a higher value and can run special effects
[RequireComponent(typeof(SpriteRenderer))]
public class SpecialCoin : Coin
{
	[Tooltip("Extra effect object (optional). Can be a ParticleSystem prefab or GameObject to enable on collect")]
	public GameObject collectEffect;

	void Awake()
	{
		// ensure this coin gives 3 points by default
		value = 3;
		// enforce trigger collider and non-dynamic rigidbody so the coin won't push the player
		Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
		foreach (var c in colliders)
		{
			if (c != null) c.isTrigger = true;
		}

		Rigidbody2D[] rbs = GetComponentsInChildren<Rigidbody2D>(true);
		foreach (var r in rbs)
		{
			if (r != null)
			{
				r.bodyType = RigidbodyType2D.Kinematic;
				r.gravityScale = 0f;
			}
		}

		// ensure not parented to player or other objects
		transform.SetParent(null);

		// Copy movement parameters from any existing regular coin so speeds match
		Coin sample = FindAnyObjectByType<Coin>();
		if (sample != null)
		{
			fallSpeed = sample.fallSpeed;
			speedIncrease = sample.speedIncrease;
			maxExtraSpeed = sample.maxExtraSpeed;
			Debug.Log($"SpecialCoin: copied movement params fallSpeed={fallSpeed}, speedIncrease={speedIncrease}, maxExtraSpeed={maxExtraSpeed}");
		}
	}

	// override OnTriggerEnter2D if you want to play an effect on collect
	protected override void OnTriggerEnter2D(Collider2D other)
	{
		if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

		if (other.CompareTag("Player"))
		{
			Debug.Log("SpecialCoin: collected by player -> +3 points");

			// make sure this coin is not parented to anything (defensive)
			transform.SetParent(null);

			// disable all colliders immediately to avoid any further physics interactions
			foreach (var c in GetComponentsInChildren<Collider2D>(true)) c.enabled = false;
			// play optional collect effect at this position
			if (collectEffect != null)
			{
				Instantiate(collectEffect, transform.position, Quaternion.identity);
			}

			// call base behavior to add score and return to pool/destroy
			base.OnTriggerEnter2D(other);
		}
	}

	// If someone accidentally left the Collider as non-trigger, handle physical collisions too.
	void OnCollisionEnter2D(Collision2D collision)
	{
		if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

		var other = collision.collider;
		if (other != null && other.CompareTag("Player"))
		{
			if (collectEffect != null)
			{
				Instantiate(collectEffect, transform.position, Quaternion.identity);
			}

			// Prevent double-handling
			if (handled) return;
			handled = true;

			// add score directly (value is set in Awake)
			GameManager.AddScoreStatic(value);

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
