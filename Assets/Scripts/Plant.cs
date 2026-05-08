using UnityEngine;

public class Plant : MonoBehaviour
{
    public enum StatType {Health, Damage, Speed};
    [SerializeField] private StatType statType;
    [SerializeField] private GameObject promptUI;
    [SerializeField] private float healthBoostAmount = 50f;
    [SerializeField] private float damageBoostPercent = 0.25f;
    [SerializeField] private float speedBoostPercent = 0.25f;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private PlayerWeapon playerWeapon;
    [SerializeField] private ThirdPersonController playerController;
    private bool playerInRange = false;
    private bool isGrown = false;

    private void Start()
    {
        if (promptUI != null) promptUI.SetActive(false);
    }
 
    private void Update()
    {
        if (!playerInRange) return;
        if (isGrown) return;
 
        if (UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryGrow();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (isGrown) return;
        playerInRange = true;
        if (promptUI != null) promptUI.SetActive(true);
    }
 
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (promptUI != null) promptUI.SetActive(false);
    }

    private void TryGrow()
    {
        if (isGrown) return;
        isGrown = true;
        if (gameManager.GetSouls() <= 0)
        {
            isGrown = false;
            Debug.Log("Not enough souls");
            return;
        }
 
        gameManager.SpendSoul();
        ApplyStatBoost();
        Grow();
    }

    private void ApplyStatBoost()
    {
        switch (statType)
        {
            case StatType.Health:
                healthBar.maxHealth += healthBoostAmount;
                healthBar.health += healthBoostAmount;
                break;
 
            case StatType.Damage:
                float currentDamage = playerWeapon.GetDamage();
                playerWeapon.SetDamage(currentDamage * (1f + damageBoostPercent));
                break;
 
            case StatType.Speed:
                playerController.IncreaseSpeed(speedBoostPercent);
                break;
        }
    }

    private void Grow()
    {
        isGrown = true;
        if (promptUI != null) promptUI.SetActive(false);
        Destroy(gameObject);
    }
}
