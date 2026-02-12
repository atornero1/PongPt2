using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int winScore = 11;
    private int leftScore = 0;
    private int rightScore = 0;

    [Header("UI References")]
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;
    public TextMeshProUGUI winText;

    [HideInInspector] public bool gameOver = false;

    private BallMovement ball;
    private MonoBehaviour[] paddleScripts;

    private void Awake()
    {
        ball = FindFirstObjectByType<BallMovement>();
        
        // will be used to disable the paddles at game over to keep things from moving
        GameObject[] paddles = GameObject.FindGameObjectsWithTag("Paddle");
        paddleScripts = new MonoBehaviour[paddles.Length];
        for (int i = 0; i < paddles.Length; i++)
        {
            paddleScripts[i] = paddles[i].GetComponent<MonoBehaviour>();
        }
    }

    private void Start()
    {
        UpdateScoreUI();
        winText.gameObject.SetActive(false);
    }

    public void LeftPlayerScores()
    {
        if (gameOver) return;
        leftScore++;
        // Logs score and winner to console
        Debug.Log($"Left Player Scores! {leftScore} - {rightScore}"); 
        UpdateScoreUI();
        CheckWin("Left");
    }

    public void RightPlayerScores()
    {
        if (gameOver) return;
        rightScore++;
        Debug.Log($"Right Player Scores! {leftScore} - {rightScore}"); 
        UpdateScoreUI();
        CheckWin("Right");
    }

    // New logic to reset the field after a goal
    public void ResetBoardForNewRound()
    {
        // Respawn the power-ups (Finds them by tag even if they were disabled)
        Object[] allItems = Resources.FindObjectsOfTypeAll(typeof(GameObject));
        foreach (GameObject t in allItems)
        {
            if (t.CompareTag("PowerUp_Speed") || t.CompareTag("PowerUp_Stealth"))
            {
                t.SetActive(true);
            }
        }
    }

    void UpdateScoreUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
        
        // makes the text flash
        StartCoroutine(FlashScoreText());
    }

    private IEnumerator FlashScoreText()
    {
        leftScoreText.color = Color.yellow;
        rightScoreText.color = Color.yellow;
        yield return new WaitForSeconds(0.2f);
        leftScoreText.color = Color.white;
        rightScoreText.color = Color.white;
    }

    void CheckWin(string winnerName)
    {
        // checks if score isnt over the winscore of 11
        if (leftScore >= winScore || rightScore >= winScore)
        {
            EndGame($"Game Over — {winnerName} Wins!");
        }
    }

    void EndGame(string message)
    {
        gameOver = true;
        Debug.Log(message); 
        ball?.StopBall();

        // stops movement for both paddles when the game ends
        foreach (var script in paddleScripts)
        {
            if (script != null) script.enabled = false;
        }

        winText.text = message;
        winText.gameObject.SetActive(true);

        // Score is reset
        leftScore = 0;
        rightScore = 0;
    }
}