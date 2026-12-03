using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public AudioSource winAudioSource;
    public AudioClip winSound;

    public TMP_Text player1Text;
    public TMP_Text player2Text;
    public TMP_Text timerText;
    public TMP_Text winText;

    public GameObject restartButton;

    public float timeLeft = 60f;

    private int player1coins = 0;
    private int player2coins = 0;

    private bool gameOver = false;

  
    public int coinsToWin = 8;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = OptionsManager.gameSpeed;

        player1Text.text = "PLAYER 1 : 0";
        player2Text.text = "PLAYER 2 : 0";

        timerText.text = "TIME : " + Mathf.Ceil(timeLeft);
        winText.text = "";

        restartButton.SetActive(false);
    }

    void Update()
    {
        if (gameOver)
            return;

        timeLeft -= Time.deltaTime;

        timerText.text = "TIME : " + Mathf.Ceil(timeLeft);

        if (timeLeft <= 0)
        {
            gameOver = true;

            timerText.text = "TIME : 0";

            if (player1coins > player2coins)
            {
                winText.text = "PLAYER 1 WINS!";
                winAudioSource.PlayOneShot(winSound);
            }
            else if (player2coins > player1coins)
            {
                winText.text = "PLAYER 2 WINS!";
                winAudioSource.PlayOneShot(winSound);
            }
            else
            {
                winText.text = "DRAW!";
            }

            restartButton.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void AddCoin(int player)
    {
        if (gameOver)
            return;

        if (player == 1)
        {
            player1coins++;
            player1Text.text = "PLAYER 1 : " + player1coins;

            if (player1coins >= coinsToWin)
            {
                gameOver = true;
                winText.text = "PLAYER 1 WINS!";
                winAudioSource.PlayOneShot(winSound);
                restartButton.SetActive(true);
                Time.timeScale = 0f;
            }
        }

        else if (player == 2)
        {
            player2coins++;
            player2Text.text = "PLAYER 2 : " + player2coins;

            if (player2coins >= coinsToWin)
            {
                gameOver = true;
                winText.text = "PLAYER 2 WINS!";
                winAudioSource.PlayOneShot(winSound);
                restartButton.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = OptionsManager.gameSpeed;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}