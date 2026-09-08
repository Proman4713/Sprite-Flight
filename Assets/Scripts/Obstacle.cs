using UnityEngine;

public class Obstacle : MonoBehaviour {
	public float minSize = .5f;
	public float maxSize = 2f;
	public float minSpeed = 80f;
	public float maxSpeed = 100f;
	public float maxSpinSpeed = 10f;
	private Rigidbody2D rb;
	public GameObject collisionExplosion;
	public float collisionScaleReductionFactor = 2;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		float size = Random.Range(minSize, maxSize);
		transform.localScale = new Vector3(size, size, 1);
		rb = GetComponent<Rigidbody2D>();
		float speed = Random.Range(minSpeed, maxSpeed) / (size / 1.5f); // This is roughly how bigger our game is than the one on Unity Learn
		rb.AddForce(Random.insideUnitCircle * speed);

		rb.AddTorque(Random.Range(-maxSpinSpeed, maxSpinSpeed));
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		bool doesColliderHaveRB = collision.gameObject.TryGetComponent<Rigidbody2D>(out var oppositeRb);
		if (!doesColliderHaveRB || rb.linearVelocity.magnitude > oppositeRb.linearVelocity.magnitude) {
			GameObject explosion = Instantiate(collisionExplosion, collision.GetContact(0).point, Quaternion.identity);
			explosion.transform.localScale = collision.relativeVelocity / collisionScaleReductionFactor;

			Destroy(explosion, 1f);
		}
	}
}
