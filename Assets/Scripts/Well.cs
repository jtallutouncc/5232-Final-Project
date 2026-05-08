using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Well : MonoBehaviour
{
    [SerializeField] private HealingItem healingItem;
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private GameObject promptUI;
    private bool playerInRange = false;

    private void Update()
    {
        if (!playerInRange) return;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            healingItem.RefillUses();
            healthBar.health = healthBar.maxHealth;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        promptUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        promptUI.SetActive(false);
    }
}
