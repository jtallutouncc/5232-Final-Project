using UnityEngine;
using System.Collections.Generic;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] float damage = 20f;
    private Collider hitBoxCollider;
    private HashSet<Enemy> hitEnemiesThisSwing = new HashSet<Enemy>();

    private void Awake()
    {
        hitBoxCollider = GetComponent<Collider>();
        DisableHitbox();
    }

    public void EnableHitbox()
    {
        if (!hitBoxCollider.enabled)
        {
            hitEnemiesThisSwing.Clear();
            hitBoxCollider.enabled = true;
        }
    }

    public void DisableHitbox()
    {
        hitBoxCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy == null) return;
 
        if (hitEnemiesThisSwing.Contains(enemy)) return;
 
        hitEnemiesThisSwing.Add(enemy);
        enemy.TakeDamage(damage);
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    public float GetDamage()
    {
        return damage;
    }
}
