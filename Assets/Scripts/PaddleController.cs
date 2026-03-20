using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleController : MonoBehaviour {
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float boundary = 12f;
    [SerializeField] private InputActionReference moveAction;

    void Awake() {
        moveAction.action.Enable();
    }

    void Update() {
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        Vector3 move = new Vector3(0, 0, input.y);
        transform.position += move * moveSpeed * Time.deltaTime;

        ClampPosition();
    }

    void ClampPosition() {
        Vector3 pos = transform.position;
        pos.z = Mathf.Clamp(pos.z, -boundary, boundary);
        transform.position = pos;
    }
}