using UnityEngine;

public class FinalBoss : Boss
{
    [SerializeField] private Victory victoryScreen;

    public override void Die()
    {
        isDead = true;
        agent.isStopped = true;
        agent.enabled = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (victoryScreen != null)
            victoryScreen.ShowVictory();
    }
}
