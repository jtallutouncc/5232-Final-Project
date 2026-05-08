using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Died died;
    public Slider healthSlider;
    public Slider easeHealthSlider;
    public float maxHealth = 100f;
    public float health;
    private float lerpSpeed = 0.05f;
    public ThirdPersonController thirdPersonController;

    void Start()
    {
        health = maxHealth;
        healthSlider.value = maxHealth;
        thirdPersonController = GameObject.FindFirstObjectByType<ThirdPersonController>();
    }

    void Update()
    {
        if (healthSlider.value != health)
        {
            healthSlider.value = health;
        }

        if (healthSlider.value != easeHealthSlider.value)
        {
            easeHealthSlider.value = Mathf.Lerp(easeHealthSlider.value, health, lerpSpeed);
        }
    }

    public void TakeDamage(float damage)
    {
        if (!thirdPersonController.isRolling)
        {
            health -= damage;
        }

        if (health <= 0)
        {
            health = 0;
            died.ShowYouDied();
        }
    }
}
