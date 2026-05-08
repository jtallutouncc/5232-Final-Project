using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class HealingItem : MonoBehaviour
{
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private TextMeshProUGUI usesText;
    [SerializeField] private int maxUses = 3;
    [SerializeField] private float healPercent = 0.3f;
    private int currentUses;

    private void Start()
    {
        currentUses = maxUses;
        UpdateUI();
    }

    private void OnHeal(InputValue inputValue)
    {
        if (!inputValue.isPressed) return;
        if (currentUses <= 0) return;
        if (healthBar.health >= healthBar.maxHealth) return;

        float healAmount = healthBar.maxHealth * healPercent;
        healthBar.health = Mathf.Min(healthBar.health + healAmount, healthBar.maxHealth);

        currentUses --;
        UpdateUI();
    }

    public void RefillUses()
    {
        currentUses = maxUses;
        UpdateUI();
    }

    private void UpdateUI()
    {
        usesText.text = $"Heals: {currentUses}/{maxUses}";
    }
}
