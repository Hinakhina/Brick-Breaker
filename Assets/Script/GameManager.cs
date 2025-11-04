using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {  get; private set; }

    public int score = 0;
    public int lives = 3;
    public int totalScore = -1;
    public int totalHit = 2;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text scoreText1;
    [SerializeField] TMP_Text livesText;
    [SerializeField] GameObject gameOverPanel;

    //public BrickGenerator brickGenerator;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        //Newgame();
        SetTotalScore(3 * 8 * 2);
    }

    public void Newgame()
    {
        score = 0;
        lives = 3;

        SceneManager.LoadScene(0);
        //brickGenerator.BuildLevel();
    }

    public void lossLive()
    {
        lives--;
        livesText.SetText($"Lives: {lives}");
        winLoseCondition();
    }

    public void addScore()
    {
        score++;
        scoreText.SetText($"Score: {score}");
        winLoseCondition();
    }

    public void gameOver()
    {
        Time.timeScale = 0;
        scoreText1.SetText($"Score: {score}");
        gameOverPanel.SetActive(true);
    }

    public void SetTotalScore(int value)
    {
        totalScore = value*2;
    }

    public void winLoseCondition()
    {
        if(score == totalScore)
        {
            gameOver();
        }

        if(lives == 0)
        {
            gameOver();
        }
    }

}
