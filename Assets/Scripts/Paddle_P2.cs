using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle_P2 : MonoBehaviour {

    
    private float boundary = 12f;

    [SerializeField] private Transform ball;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private MainMenu mainMenu;

    private enum Mode {
        OnePlayer,
        TwoPlayer
    }

    private Mode mode;

    private void Awake() {
        moveAction.action.Enable();
        mainMenu.StartTwoPlayer += MainMenu_StartTwoPlayer;
        mainMenu.StartOnePlayer += MainMenu_StartOnePlayer;
    }

    private void Update() {

        switch (mode) {
            case Mode.TwoPlayer:
                Vector2 input = moveAction.action.ReadValue<Vector2>();
                input = input.normalized;

                Vector3 moveDir = new Vector3(0f, 0f, input.y);
                transform.position += moveDir * moveSpeed * Time.deltaTime;

                Vector3 pos = transform.position;
                pos.z = Mathf.Clamp(pos.z, -boundary, boundary);
                transform.position = pos;

                break;

            case Mode.OnePlayer:
                Vector3 targetPosition = new Vector3(transform.position.x, transform.position.y, ball.position.z);

                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

                float clamped = Mathf.Clamp(transform.position.z, -boundary, boundary);
                transform.position = new Vector3(transform.position.x, transform.position.y, clamped);

                break;
        }
    }

    private void MainMenu_StartOnePlayer(object sender, System.EventArgs e) {
        mode = Mode.OnePlayer;
    }

    private void MainMenu_StartTwoPlayer(object sender, System.EventArgs e) {
        mode = Mode.TwoPlayer;
    }
}
