using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Windows;

public class BallMoving : MonoBehaviour {

    private Rigidbody rb;
    private Vector3 movDir;
    private float ballMovSpeed;
    private int point_P1 = 0;
    private int point_P2 = 0;

    [SerializeField] private TextMeshProUGUI Score_P1;
    [SerializeField] private TextMeshProUGUI Score_P2;

    [SerializeField] private float initBallMovSpeed = 10f;
    [SerializeField] private float playBallMovSpeed = 15f;
    [SerializeField] private float movDirX = 1f;
    [SerializeField] private float movDirZ = 0.5f;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
    }

    private void Start() {
        ResetBall(movDirX);
    }

    private void FixedUpdate() {
        rb.velocity = movDir * ballMovSpeed;
    }

    private void OnCollisionEnter(Collision collision) {

        if (collision.gameObject.CompareTag("Paddle")) {

            movDir.x = -movDir.x;

            if (movDir.z == 0) {
                movDir.z = Random.value < 0.5f ? movDirZ : -movDirZ;
            }

            ballMovSpeed = playBallMovSpeed;

            movDir = movDir.normalized;
        }

        if (collision.gameObject.CompareTag("BounceWall")) {
            movDir.z = -movDir.z;
        }

        if (collision.gameObject.CompareTag("DestroyWall_1")) {
            point_P2++;
            Score_P2.text = point_P2.ToString();
            ResetBall(-movDirX);
        }

        if (collision.gameObject.CompareTag("DestroyWall_2")) {
            point_P1++;
            Score_P1.text = point_P1.ToString();
            ResetBall(movDirX);
        }
    }

    private void ResetBall(float dirX) {
        transform.position = new Vector3(0, 0.7f, 0);
        ballMovSpeed = initBallMovSpeed;
        movDir = new Vector3(dirX, 0, 0).normalized;
        Debug.Log("P1: " + point_P1 + "\t" + "P2: " + point_P2);
    }

}
