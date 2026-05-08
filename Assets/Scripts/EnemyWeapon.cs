using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    [SerializeField] protected float damage = 10f;
    [SerializeField] private HealthBar healthBar;
    private Collider hitBoxCollider;
    private bool hasHitPlayer;

    private void Awake()
    {
        hitBoxCollider = GetComponent<Collider>();
        DisableHitbox();
    }

    public void EnableHitbox()
    {
        if (!hitBoxCollider.enabled)
        {
            hasHitPlayer = false;
            hitBoxCollider.enabled = true;
        }
    }

    public void DisableHitbox()
    {
        hitBoxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer)
        {
            return;
        }

        if (healthBar == null) return;
 
        hasHitPlayer = true;
        healthBar.TakeDamage(damage);
    }

    public void SetDamage(float updatedDamage)
    {
        damage = updatedDamage;
    }
}
