using UnityEngine;

public class GoalWall : MonoBehaviour {
    [SerializeField] private bool player1Goal;
    [SerializeField] private ScoreManager scoreManager;

    void OnCollisionEnter(Collision collision) {
        if (!collision.gameObject.CompareTag("Ball")) return;

        if (player1Goal)
            scoreManager.Player1Score();
        else
            scoreManager.Player2Score();
    }
}