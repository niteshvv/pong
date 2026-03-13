using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class BallMoving : MonoBehaviour {

    private Vector3 pos;
    private Rigidbody rb;
    private Vector3 movDir;
    private float ballMovSpeed;

    [SerializeField] private float initBallMovSpeed = 10f;
    [SerializeField] private float playBallMovSpeed = 15f;
    [SerializeField] private float movDirX = 1f;
    [SerializeField] private float movDirZ = 0.5f;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void Start() {
        transform.position = new Vector3(0, 0.7f, 0);
        movDir = new Vector3(movDirX, 0, 0);
        ballMovSpeed = initBallMovSpeed;
    }

    private void Update() {
        rb.velocity = movDir * ballMovSpeed;
    }

    private void OnCollisionEnter(Collision collision) {

        if (collision.gameObject.CompareTag("Paddle")) {
            movDir.x = -movDir.x;
            if (movDir.z == 0) {
                movDirZ = Random.value < 0.5f ? movDirZ : -movDirZ;
                movDir.z = movDirZ;
            }
            ballMovSpeed = playBallMovSpeed;
        }
        if (collision.gameObject.CompareTag("BounceWall")) {
            movDir.z = -movDir.z;
        }
        if (collision.gameObject.CompareTag("DestroyWall")) {
            transform.position = new Vector3(0, 0.7f, 0);
            movDir.x = -movDir.x;
            movDir.z = 0;
            ballMovSpeed = initBallMovSpeed;
        }

    }

}
