using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Yapay Zeka Ayarlarý")]
    public float patrolRadius = 10f;
    public float viewDistance = 15f;
    public float attackDistance = 2f;
    public float chaseSpeed = 5f;
    public float patrolSpeed = 2f;

    [Header("Saldýrý Ayarlarý")]
    public float damageToPlayer = 10f;
    public float attackCooldown = 2f;
    private float nextAttackTime = 0f;

    [Header("Can Sistemi")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private Image enemyHealthBar; // Düþman tepesindeki bar

    private NavMeshAgent agent;
    private Transform player;
    private Animator animator;
    private HealthController playerHealth;

    private enum EnemyState { Patrolling, Chasing, Attacking }
    private EnemyState currentState;

    [SerializeField] private TextMeshProUGUI EnemyText;
    private static int EnemyCount = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<HealthController>();

        currentHealth = maxHealth;
        currentState = EnemyState.Patrolling;
        SetRandomPatrolPoint();

        EnemyText.text = EnemyCount.ToString();
    }

    void Update()
    {
        if (currentHealth <= 0) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Durum Geçiþleri
        if (distanceToPlayer <= attackDistance)
            currentState = EnemyState.Attacking;
        else if (distanceToPlayer <= viewDistance)
            currentState = EnemyState.Chasing;
        else if (currentState == EnemyState.Chasing)
            currentState = EnemyState.Patrolling;

        HandleStates();
        UpdateAnimations();
    }

    void HandleStates()
    {
        switch (currentState)
        {
            case EnemyState.Patrolling:
                PatrolLogic();
                break;
            case EnemyState.Chasing:
                ChaseLogic();
                break;
            case EnemyState.Attacking:
                AttackLogic();
                break;
        }
    }

    void UpdateAnimations()
    {
        bool isWalking = agent.velocity.magnitude > 0.1f;
        animator.SetBool("IsWalking", isWalking);
    }

    void PatrolLogic()
    {
        agent.speed = patrolSpeed;
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            SetRandomPatrolPoint();
    }

    void SetRandomPatrolPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += transform.position;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, 1);
        agent.SetDestination(hit.position);
    }

    void ChaseLogic()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void AttackLogic()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        if (Time.time >= nextAttackTime)
        {
            animator.SetTrigger("Throw");
            if (playerHealth != null) playerHealth.TakeDamage(damageToPlayer);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (enemyHealthBar != null) enemyHealthBar.fillAmount = currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            animator.SetTrigger("Death");
            agent.enabled = false;
            EnemyCount++;
            EnemyText.text = EnemyCount.ToString();
            Destroy(gameObject, 3f);

          
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}