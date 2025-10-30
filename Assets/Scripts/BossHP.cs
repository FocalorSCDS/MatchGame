using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BossHP : MonoBehaviour
{
    public static BossHP instance;
    
    public int maxHP = 100;
    public int currentHP;
    public TextMeshProUGUI bossHPText;
    public Slider hpBarSlider; // Reference to the HP bar slider
    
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
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        
        UpdateUI();
        
        if (currentHP <= 0)
        {
            Debug.Log("BOSS DEFEATED!");
        }
    }

    // NEW METHOD: Heal the boss when player matches danger items
    public void HealBoss(int amount)
    {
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
}