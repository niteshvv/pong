using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour {
    [SerializeField] private Button onePlayerButton;
    [SerializeField] private Button twoPlayerButton;
    [SerializeField] private PongGameManager gameManager;

    void Awake() {
        Time.timeScale = 0;

        onePlayerButton.onClick.AddListener(() => {
            gameManager.StartOnePlayer();
            StartGame();
        });

        twoPlayerButton.onClick.AddListener(() => {
            gameManager.StartTwoPlayer();
            StartGame();
        });
    }

    void StartGame() {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }
}