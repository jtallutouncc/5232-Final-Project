using UnityEngine;
using System.Collections;

public class Boss : Enemy
{
    protected bool isSecondPhase = false;
    [SerializeField] private float secondPhaseSpeed = 1.5f;
    [SerializeField] private float secondPhaseDamage = 2f;
    [SerializeField] private float baseDamage = 10f;
    [SerializeField] protected GameManager gameManager;
    [SerializeField] private float comboDelayBetweenHits = 0.8f;
    private bool isSecondPhaseAnimation;
    private int[][] comboSequence = new int[][]
    {
        new int[] {1, 2},
        new int[] {1, 1, 2},
        new int[] {2, 1}
    };

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
        base.Update();

        if (isSecondPhase == false && currentHealth <= maxHealth / 2)
        {
            SecondPhase();
        }
    }

    protected override void AttackPlayer()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            agent.isStopped = true;
            if (isSecondPhase)
            {
                int[] sequence = comboSequence[UnityEngine.Random.Range(0, comboSequence.Length)];
                StartCoroutine(Combo(sequence));
            } else
            {
                int rand = UnityEngine.Random.Range(1, 101);
                if (rand >= 50)
                {
                    Attack2();
                    } else
                {
                    Attack1();
                }
            }
        }
    }

    private IEnumerator Combo(int[] sequence)
    {
        CancelInvoke(nameof(ResetAttack));

        foreach (int attack in sequence)
        {
            if (attack == 1)
            {
                animator.SetTrigger("Attack1");
            } else
            {
                animator.SetTrigger("Attack2");
            }

            yield return new WaitForSeconds(comboDelayBetweenHits);
        }

        yield return new WaitForSeconds(timeBetweenAttacks);
        alreadyAttacked = false;
        agent.isStopped = false;
        animator.SetBool("isWalking", false);
    }

    protected void Attack1()
    {
        //agent.isStopped = true;
        animator.SetTrigger("Attack1");
        //alreadyAttacked = true;
        Invoke(nameof(ResetAttack), timeBetweenAttacks);
    }

    protected void Attack2()
    {
        //agent.isStopped = true;
        animator.SetTrigger("Attack2");
        //alreadyAttacked = true;
        Invoke(nameof(ResetAttack), timeBetweenAttacks);
    }

    protected override void UpdateWeaponHitbox()
    {
        if (weaponHitbox == null) return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Attack1") || stateInfo.IsName("Attack2"))
        {
            float normalizedTime = stateInfo.normalizedTime % 1f;
            if (normalizedTime >= hitboxStartNormalized && normalizedTime <= hitboxEndNormalized)
                weaponHitbox.EnableHitbox();
            else
                weaponHitbox.DisableHitbox();
        }
        else
        {
            weaponHitbox.DisableHitbox();
        }
    }

    protected void SecondPhase()
    {
        isSecondPhase = true;
        isSecondPhaseAnimation = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        animator.SetTrigger("SecondPhase");
        Debug.Log("Second Phase");

        timeBetweenAttacks = 6f;
        agent.speed *= secondPhaseSpeed;
        weaponHitbox.SetDamage(baseDamage * secondPhaseDamage);
        StartCoroutine(EndSecondPhaseAnimation());
    }

    private IEnumerator EndSecondPhaseAnimation()
    {
        yield return new WaitForSeconds(0.1f);
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);
        isSecondPhaseAnimation = false;
        agent.isStopped = false;
    }

    public override void TakeDamage(float amount)
    {
        if (isSecondPhaseAnimation) return;
        base.TakeDamage(amount);
    }

    public override void Die()
    {
        base.Die();
        if (gameManager != null)
            gameManager.AddSoul();
            gameManager.RegisterBossDefeat();
    }
}
