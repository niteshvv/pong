using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle_P2 : MonoBehaviour {

    
    private float boundary = 12f;

    [SerializeField] private Transform ball;
    [SerializeField] private float moveSpeed = 10f;
    

    private void Update() {
        if (ball == null) return;

        Vector3 targetPosition = new Vector3(transform.position.x, transform.position.y, ball.position.z);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        float clamped = Mathf.Clamp(transform.position.z, -boundary, boundary);
        transform.position = new Vector3(transform.position.x, transform.position.y, clamped);
    }
}
