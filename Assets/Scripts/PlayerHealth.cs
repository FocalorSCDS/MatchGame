using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player 1 Health UI")]
    public TextMeshProUGUI player1HealthText;
    public Slider player1HealthBar; // Optional health bar
    public Color player1HealthyColor = Color.green;
    public Color player1WarningColor = Color.yellow;
    public Color player1DangerColor = Color.red;
    
    [Header("Player 2 Health UI")]
    public TextMeshProUGUI player2HealthText;
    public Slider player2HealthBar; // Optional health bar
    public Color player2HealthyColor = Color.green;
    public Color player2WarningColor = Color.yellow;
    public Color player2DangerColor = Color.red;
    
    [Header("References")]
    public Match3Grid match3Grid; // Reference to your Match3Grid script
    
    [Header("Health Thresholds")]
    public float warningThreshold = 0.5f; // 50% HP = yellow
    public float dangerThreshold = 0.25f; // 25% HP = red
    
    private int maxHealth = 100;

    void Start()
    {
        // Initialize health bars if they exist
        if (player1HealthBar != null)
        {
            player1HealthBar.maxValue = maxHealth;
            player1HealthBar.value = maxHealth;
        }
        
        if (player2HealthBar != null)
        {
            player2HealthBar.maxValue = maxHealth;
            player2HealthBar.value = maxHealth;
        }
        
        UpdateHealthDisplays();
    }

    void Update()
    {
        // Update health displays every frame
        UpdateHealthDisplays();
    }

    void UpdateHealthDisplays()
    {
        if (match3Grid == null) return;
        
        // Update Player 1 Health
        if (player1HealthText != null)
        {
            player1HealthText.text = $"HP: {match3Grid.player1Health}";
            
            // Change color based on health percentage
            float healthPercent = (float)match3Grid.player1Health / maxHealth;
            player1HealthText.color = GetHealthColor(healthPercent, 1);
        }
        
        if (player1HealthBar != null)
        {
            player1HealthBar.value = match3Grid.player1Health;
        }
        
        // Update Player 2 Health
        if (player2HealthText != null)
        {
            player2HealthText.text = $"HP: {match3Grid.player2Health}";
            
            // Change color based on health percentage
            float healthPercent = (float)match3Grid.player2Health / maxHealth;
            player2HealthText.color = GetHealthColor(healthPercent, 2);
        }
        
        if (player2HealthBar != null)
        {
            player2HealthBar.value = match3Grid.player2Health;
        }
    }
    
    Color GetHealthColor(float healthPercent, int playerNum)
    {
        Color healthyColor = (playerNum == 1) ? player1HealthyColor : player2HealthyColor;
        Color warningColor = (playerNum == 1) ? player1WarningColor : player2WarningColor;
        Color dangerColor = (playerNum == 1) ? player1DangerColor : player2DangerColor;
        
        if (healthPercent <= dangerThreshold)
            return dangerColor; // Red when below 25%
        else if (healthPercent <= warningThreshold)
            return warningColor; // Yellow when below 50%
        else
            return healthyColor; // Green when above 50%
    }
}