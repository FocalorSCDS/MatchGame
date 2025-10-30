using UnityEngine;

public class Click : MonoBehaviour
{
    [Header("Scoring Settings")]
    public int baseValue = 10;
    
    [Header("Player-Specific Bonuses")]
    public bool isPlayer1Special = false;
    public bool isPlayer2Special = false;
    
    [Header("Trap Settings")]
    public bool isTrap = false;
    
    [Header("Optional: Auto-detect settings")]
    public bool autoDetectPlayerSpecial = true;
    public bool autoDetectTrap = true;

    [Header("Spawner Reference")]
    public ObjectSpawner spawner; // Reference to the spawner

    void Start()
    {
        // Auto-detect player-specific items if enabled
        if (autoDetectPlayerSpecial)
        {
            string itemName = gameObject.name.ToLower();
            isPlayer1Special = itemName.Contains("player1") || itemName.Contains("p1") || itemName.Contains("blue");
            isPlayer2Special = itemName.Contains("player2") || itemName.Contains("p2") || itemName.Contains("red");
        }

        // Auto-detect trap items if enabled
        if (autoDetectTrap)
        {
            string itemName = gameObject.name.ToLower();
            isTrap = itemName.Contains("trap") || itemName.Contains("bomb") || itemName.Contains("danger");
        }
    }

    void OnMouseDown()
    {
        // Check if this is a trap item
        if (isTrap)
        {
            HandleTrap();
        }
        else
        {
            HandleNormalItem();
        }

        // Hide the object (don't respawn individually anymore)
        gameObject.SetActive(false);
        
        // Notify spawner that item was collected
        if (spawner != null)
        {
            spawner.OnItemCollected();
        }
    }

    void HandleTrap()
    {
        Debug.Log("TRAP! Player hit a trap - resetting without boss damage!");
        
        if (ScoreManager.instance != null)
        {
            int currentPlayer = ScoreManager.instance.GetCurrentPlayer();
            
            if (currentPlayer == 1)
            {
                ScoreManager.instance.ResetPlayer1();
            }
            else
            {
                ScoreManager.instance.ResetPlayer2();
            }
            
            ScoreManager.instance.UpdateAllUI();
        }
    }

    void HandleNormalItem()
    {
        int points = baseValue;
        
        if (ScoreManager.instance != null)
        {
            int currentPlayer = ScoreManager.instance.GetCurrentPlayer();
            
            if ((currentPlayer == 1 && isPlayer1Special) || (currentPlayer == 2 && isPlayer2Special))
            {
                points *= 2;
                Debug.Log("Player " + currentPlayer + " got their special item! Double points!");
            }
        }
        
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(points);
        }
    }
}