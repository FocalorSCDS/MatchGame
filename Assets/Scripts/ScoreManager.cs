using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    
    [Header("UI Elements")]
    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;
    public TextMeshProUGUI currentPlayerText;
    
    [Header("Game Settings")]
    public KeyCode switchPlayerKey = KeyCode.Space;
    public bool autoSwitchTurns = false;    
    public int clicksToReset = 3;
    
    private int player1Score = 0;
    private int player2Score = 0;
    private int currentPlayer = 1;
    private int player1Clicks = 0;
    private int player2Clicks = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateAllUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(switchPlayerKey))
        {
            SwitchPlayer();
        }
    }

    public void AddScore(int points)
    {
        if (currentPlayer == 1)
        {
            player1Score += points;
            player1Clicks++;
            
            if (player1Clicks >= clicksToReset)
            {
                int damageToDealt = player1Score; // Use the score as damage
                ResetPlayer1();
                // Deal damage to boss equal to the points they earned
                if (BossHP.instance != null)
                {
                    BossHP.instance.TakeDamage(damageToDealt);
                    Debug.Log("Player 1 dealt " + damageToDealt + " damage to boss!");
                }
            }
        }
        else
        {
            player2Score += points;
            player2Clicks++;
            
            if (player2Clicks >= clicksToReset)
            {
                int damageToDealt = player2Score; // Use the score as damage
                ResetPlayer2();
                // Deal damage to boss equal to the points they earned
                if (BossHP.instance != null)
                {
                    BossHP.instance.TakeDamage(damageToDealt);
                    Debug.Log("Player 2 dealt " + damageToDealt + " damage to boss!");
                }
            }
        }
        
        UpdateAllUI();
        
        if (autoSwitchTurns)
        {
            SwitchPlayer();
        }
    }

    public void SwitchPlayer()
    {
        currentPlayer = (currentPlayer == 1) ? 2 : 1;
        UpdateCurrentPlayerUI();
    }

    public void UpdateAllUI()
    {
        UpdateScoreUI();
        UpdateCurrentPlayerUI();
    }

    void UpdateScoreUI()
    {
        if (player1ScoreText != null)
            player1ScoreText.text = player1Score.ToString();
        
        if (player2ScoreText != null)
            player2ScoreText.text = player2Score.ToString();
    }

    void UpdateCurrentPlayerUI()
    {
        if (currentPlayerText != null)
        {
            if (currentPlayer == 1)
            {
                currentPlayerText.text = "Pigeonton";
            }
            else
            {
                currentPlayerText.text = "Squeaks";
            }
        }
    }

    public void ResetPlayer1()
    {
        player1Score = 0;
        player1Clicks = 0;
        Debug.Log("Player 1 score reset after " + clicksToReset + " clicks!");
    }

    public void ResetPlayer2()
    {
        player2Score = 0;
        player2Clicks = 0;
        Debug.Log("Player 2 score reset after " + clicksToReset + " clicks!");
    }

    public void ResetScores()
    {
        ResetPlayer1();
        ResetPlayer2();
        Debug.Log("Both players' scores reset!");
    }

    public int GetPlayer1Score() { return player1Score; }
    public int GetPlayer2Score() { return player2Score; }
    public int GetCurrentPlayer() { return currentPlayer; }
    public void SetCurrentPlayer(int player) 
    { 
        currentPlayer = Mathf.Clamp(player, 1, 2); 
        UpdateCurrentPlayerUI();
    }
}