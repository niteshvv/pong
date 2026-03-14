using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour {

    [SerializeField] private Button OnePlayerButton;
    [SerializeField] private Button TwoPlayerButton;

    public event EventHandler StartOnePlayer;
    public event EventHandler StartTwoPlayer;

    private void Awake() {
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        OnePlayerButton.onClick.AddListener(() => {
            Time.timeScale = 1f;
            StartOnePlayer?.Invoke(this, EventArgs.Empty);
            gameObject.SetActive(false);
        });
        TwoPlayerButton.onClick.AddListener(() => {
            Time.timeScale = 1f;
            StartTwoPlayer?.Invoke(this, EventArgs.Empty);
            gameObject.SetActive(false);
        });
    }

}
