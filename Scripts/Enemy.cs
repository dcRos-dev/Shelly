using UnityEngine;


public enum EnemyState { Idle, MoveToTarget, Attack }

public class Enemy : MonoBehaviour
{
    public EnemyState currentState = EnemyState.Idle;

    public GameObject currentTarget;
    public GameObject VFX_spawn;
    public AudioSource audioSFX;

    public float speed = 1.5f;
    public float stoppingDistance = 1.5f;
    public float attackRange = 2.5f;
    public float attackRate = 1.5f;
    public int damage = 10;
    public int health = 100;
    public int goldByKill = 10;

    private float lastAttackTime;
    private Animator animator;
    private GameHandler gameHandler;

    void Start()
    {
        animator = transform.GetChild(0).GetComponent<Animator>();
        audioSFX = GetComponent<AudioSource>();
        gameHandler = FindFirstObjectByType<GameHandler>();

        if (VFX_spawn != null)
        {
            var vfx = Instantiate(VFX_spawn, transform.position, VFX_spawn.transform.rotation);
            Destroy(vfx, 2f);
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            currentTarget = player;
            currentState = EnemyState.MoveToTarget;
        }
    }

    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Idle:
                SearchForTarget();
                break;

            case EnemyState.MoveToTarget:
                if (MoveTo(currentTarget))
                {
                    currentState = EnemyState.Attack;
                    lastAttackTime = Time.time - attackRate;
                }
                break;

            case EnemyState.Attack:
                AttackTarget();
                break;
        }
    }

    void SearchForTarget()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Debug.Log("current target " + player);
            currentTarget = player;
            currentState = EnemyState.MoveToTarget;
        }
    }

    public bool MoveTo(GameObject target)
    {
        if (target == null) return false;

        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0;

        float distance = direction.magnitude;

        if (distance <= stoppingDistance)
        {
            animator?.SetBool("run", false);
            return true;
        }

        Vector3 moveDir = direction.normalized;
        transform.position += moveDir * speed * Time.deltaTime;

        if (moveDir != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 5f * Time.deltaTime);
        }

        animator?.SetBool("run", true);
        return false;
    }

    void AttackTarget()
    {
        if (currentTarget == null)
        {
            currentState = EnemyState.Idle;
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.transform.position);
        if (distance > attackRange)
        {
            currentState = EnemyState.MoveToTarget;
            return;
        }

        transform.LookAt(currentTarget.transform.position);

        if (Time.time - lastAttackTime >= attackRate)
        {
            int rand = Random.Range(0, 2);
            if (rand == 0)
                animator?.SetTrigger("Attack1");
            else
                animator?.SetTrigger("Attack2");

            Player player  = currentTarget.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            lastAttackTime = Time.time;
        }
    }

    public void TakeDamage(int damageDealt)
    {
        health -= damageDealt;
        if (health <= 0)
        {
            gameHandler.RemoveEnemy(this.gameObject);
            Destroy(gameObject);
        }
    }
}
