using UnityEngine;

public class AIPaddle : MonoBehaviour {
    [SerializeField] private Transform ball;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float boundary = 12f;

    void Update() {
        Vector3 target = new Vector3(
            transform.position.x,
            transform.position.y,
            ball.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        ClampPosition();
    }

    void ClampPosition() {
        float z = Mathf.Clamp(transform.position.z, -boundary, boundary);
        transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            z
        );
    }
}