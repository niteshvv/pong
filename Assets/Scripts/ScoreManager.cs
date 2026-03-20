using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour {
    private int p1 = 0;
    private int p2 = 0;

    [SerializeField] private TextMeshProUGUI scoreP1;
    [SerializeField] private TextMeshProUGUI scoreP2;

    [SerializeField] private BallController ball;

    public void Player1Score() {
        p1++;
        scoreP1.text = p1.ToString();
        ball.ResetBall(-1);
    }

    public void Player2Score() {
        p2++;
        scoreP2.text = p2.ToString();
        ball.ResetBall(1);
    }
}