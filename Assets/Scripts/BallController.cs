using UnityEngine;

public class BallController : MonoBehaviour {
    private Rigidbody rb;

    [SerializeField] private float startSpeed = 10f;
    [SerializeField] private float playSpeed = 15f;

    private Vector3 direction;
    private float currentSpeed;

    void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    void Start() {
        ResetBall(-1);
    }

    void FixedUpdate() {
        rb.velocity = direction * currentSpeed;
    }

    public void ResetBall(float dirX) {
        transform.position = new Vector3(0, 0.7f, 0);
        direction = new Vector3(dirX, 0, 0).normalized;
        currentSpeed = startSpeed;
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Paddle")) {
            direction.x = -direction.x;

            if (direction.z == 0)
                direction.z = Random.value < 0.5f ? 0.5f : -0.5f;

            direction = direction.normalized;
            currentSpeed = playSpeed;
        }

        if (collision.gameObject.CompareTag("BounceWall")) {
            direction.z = -direction.z;
        }
    }
}