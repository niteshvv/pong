using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PaddleMove : MonoBehaviour {

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private InputActionReference moveAction;

    private float boundary = 12f;

    private void Awake() {
        moveAction.action.Enable();
    }

    private void Update() {
        
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        input = input.normalized;

        Vector3 moveDir = new Vector3(0f, 0f, input.y);
        transform.position += moveDir * moveSpeed * Time.deltaTime;
       
        Vector3 pos = transform.position;
        pos.z = Mathf.Clamp(pos.z, -boundary, boundary);
        transform.position = pos;
    }

}
