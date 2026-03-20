using UnityEngine;

public class PongGameManager : MonoBehaviour {
    [SerializeField] private GameObject aiPaddle;
    [SerializeField] private GameObject player2Paddle;

    public void StartOnePlayer() {
        aiPaddle.SetActive(true);
        player2Paddle.SetActive(false);
    }

    public void StartTwoPlayer() {
        aiPaddle.SetActive(false);
        player2Paddle.SetActive(true);
    }
}