using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {
	public float thrustForce = 1f;
	public float maxSpeed = 5f;
	public GameObject flame;
	Rigidbody2D rb;
	private float elapsedTime = 0f;
	public int scoreMultiplier = 10;
	public GameObject explosionPrefab;

	public UIDocument MainUI;
	public Button restartButton;
	public Label scoreText;
	public GameObject borders;

	public InputAction moveForward;
	public InputAction lookPosition;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		rb = GetComponent<Rigidbody2D>();
		restartButton = MainUI.rootVisualElement.Q<Button>("restart-btn");
		scoreText = MainUI.rootVisualElement.Q<Label>("score-text");
		restartButton.clicked += ReloadScene;
		moveForward.Enable();
		lookPosition.Enable();
	}

	// Update is called once per frame
	void Update() {
		elapsedTime += Time.deltaTime;
		if (moveForward.IsPressed()) {
			if (flame != null) flame.SetActive(true);
			Vector3 mousePos = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());
			Vector2 dir = (mousePos - transform.position).normalized;
			transform.up = dir;
			rb.AddForce(dir * thrustForce);
			if (rb.linearVelocity.magnitude > maxSpeed) {
				rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
			}
		} else {
			if (flame != null) flame.SetActive(false);
		}
		int newScore = Mathf.FloorToInt(elapsedTime) * scoreMultiplier;
		int highScore = PlayerPrefs.GetInt("high_score");
		if (newScore > highScore) PlayerPrefs.SetInt("high_score", newScore);
		scoreText.text = $"Score: {newScore}";
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		PlayerPrefs.Save();
		restartButton.style.display = DisplayStyle.Flex;
		Label highScoreText = MainUI.rootVisualElement.Q<Label>("highscore-text");
		highScoreText.text = $"High Score: {PlayerPrefs.GetInt("high_score")}";
		highScoreText.style.display = DisplayStyle.Flex;
		Instantiate(explosionPrefab, transform.position, transform.rotation);
		Destroy(borders);
		Destroy(gameObject);
	}

	void ReloadScene() {
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}
}
