using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text gameWonText;
    public TMP_Text gameLostText;
    public Button replayButton;

    public float time = 20;

    int red = 0;
    int blue = 0;

    public bool gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;

        time = 20;
        red = 0;
        blue = 0;
        gameOver = false;

        gameWonText.gameObject.SetActive(false);
        gameLostText.gameObject.SetActive(false);
        replayButton.gameObject.SetActive(false);

        timerText.text = "TIME: 20";
        scoreText.text = "RED: 0 / 3\nBLUE: 0 / 3";

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (gameOver)
            return;

        time -= Time.deltaTime;

        timerText.text = "TIME: " + Mathf.Ceil(time);

        if (time <= 0)
        {
            time = 0;
            GameLost();
        }
    }

    public void RedHit()
    {
        if (gameOver || red >= 3)
            return;

        red++;
        time += 5;

        scoreText.text =
            "RED: " + red + " / 3\nBLUE: " + blue + " / 3";

        if (red == 3 && blue == 3)
            GameWon();
    }

    public void BlueHit()
    {
        if (gameOver || blue >= 3)
            return;

        blue++;
        time += 5;

        scoreText.text =
            "RED: " + red + " / 3\nBLUE: " + blue + " / 3";

        if (red == 3 && blue == 3)
            GameWon();
    }

    void GameWon()
    {
        gameOver = true;

        gameWonText.gameObject.SetActive(true);
        gameLostText.gameObject.SetActive(false);
        replayButton.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0;
    }

    void GameLost()
    {
        gameOver = true;

        gameWonText.gameObject.SetActive(false);
        gameLostText.gameObject.SetActive(true);
        replayButton.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0;
    }

    public void Replay()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}