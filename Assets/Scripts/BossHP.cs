using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ADD THIS

public class BossHP : MonoBehaviour
{
    public static BossHP instance;
    
    public int maxHP = 1000;
    public int currentHP;
    public TextMeshProUGUI bossHPText;
    public Slider hpBarSlider; // Reference to the HP bar slider
    
    // Scene transition settings
    public string nextSceneName = "NextLevel"; // Set this in Inspector
    public float transitionDelay = 2f; // Delay before loading next scene
    
    private bool isDead = false; // Prevent multiple death triggers
    
    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentHP = maxHP;
        
        // Initialize the slider
        if (hpBarSlider != null)
        {
            hpBarSlider.maxValue = maxHP;
            hpBarSlider.value = currentHP;
        }
        
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return; // Prevent damage after death
        
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        
        UpdateUI();
        
        if (currentHP <= 0)
        {
            Die();
        }
    }

    // NEW METHOD: Heal the boss when player matches danger items
    public void HealBoss(int amount)
    {
        if (isDead) return; // Prevent healing after death
        
        currentHP += amount;
        
        // Cap at max HP - boss can't heal beyond maximum
        if (currentHP > maxHP) 
            currentHP = maxHP;
        
        UpdateUI();
        
        Debug.Log($"💚 Boss healed {amount} HP! Current HP: {currentHP}/{maxHP}");
    }

    void UpdateUI()
    {
        // Update text
        if (bossHPText != null)
        {
            bossHPText.text = "HP" + currentHP;
        }
        
        // Update slider value to reflect damage or healing
        if (hpBarSlider != null)
        {
            hpBarSlider.value = currentHP;
        }
    }
    
    // NEW METHOD: Handle boss death
    void Die()
    {
        if (isDead) return; // Prevent multiple calls
        
        isDead = true;
        
        Debug.Log("🎉 BOSS DEFEATED! Loading next scene...");
        
        // Optional: Add death effects here
        // - Play death animation
        // - Play victory sound
        // - Show victory UI
        // - Disable boss components
        
        // Load next scene after delay
        Invoke("LoadNextScene", transitionDelay);
    }
    
    // NEW METHOD: Load the next scene
    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);

    }
}