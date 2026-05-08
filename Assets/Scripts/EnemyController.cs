using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, ILockable
{
    protected NavMeshAgent agent;
    protected Transform player;
    public LayerMask whatIsGround;
    public LayerMask whatIsPlayer;
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;
    public float timeBetweenAttacks;
    protected bool alreadyAttacked;
    public float sightRange;
    public float attackRange;
    public bool playerInSightRange;
    public bool playerInAttackRange;
    private Rigidbody body;
    protected Animator animator;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;
    [SerializeField] private Transform lockOnPoint;
    [SerializeField] protected EnemyWeapon weaponHitbox;
    [SerializeField] [Range(0f, 1f)] protected float hitboxStartNormalized = 0.2f;
    [SerializeField] [Range(0f, 1f)] protected float hitboxEndNormalized = 0.7f;
    protected bool wasInHitWindow = false;
    protected bool isDead = false;
    public bool IsAlive => !isDead;
    public Transform LockOnPoint => lockOnPoint != null ? lockOnPoint : transform;

    protected virtual void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        body = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        if (isDead) return;

        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange) Patrolling();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInAttackRange && playerInSightRange) AttackPlayer();

        bool isMoving = !alreadyAttacked && agent.velocity.magnitude > 0.1f;
        animator.SetBool("isWalking", isMoving);

        UpdateWeaponHitbox();
    }

    private void Patrolling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;
        }
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    protected virtual void AttackPlayer()
    {
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            agent.isStopped = true;
            animator.SetTrigger("Attack1");
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    protected void ResetAttack()
    {
        alreadyAttacked = false;
        agent.isStopped = false;
        animator.ResetTrigger("Attack1");
        animator.SetBool("isWalking", false);
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;
 
        currentHealth -= amount;
        if (currentHealth <= 0f)
            Die();
    }

    public virtual void Die()
    {
        isDead = true;
        agent.isStopped = true;
        agent.enabled = false;
 
        //animator.SetTrigger("Die");
 
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;
 
        Destroy(gameObject);
    }

    protected virtual void UpdateWeaponHitbox()
    {
        if (weaponHitbox == null) return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        bool inAttack = stateInfo.IsName("Attack1");
        float normalizedTime = stateInfo.normalizedTime % 1f;
        bool inHitWindow = inAttack && normalizedTime >= hitboxStartNormalized && normalizedTime <= hitboxEndNormalized;

        if (inHitWindow && !wasInHitWindow)
        {
            weaponHitbox.EnableHitbox();
        }
        else if (!inHitWindow && wasInHitWindow) {
            weaponHitbox.DisableHitbox();
        }

        wasInHitWindow = inHitWindow;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
