using System.Security.Cryptography;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private enum EnemyState
    {
        Chase,
        Windup,
        Attack,
        Recovery,
        Stunned

    }

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stoppingDistance = 1f;
    [SerializeField] private Transform player;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float windupTime = 0.4f;
    [SerializeField] private float recoveryTime = 0.6f;
    [SerializeField] private GameObject attackWarning;

    private Rigidbody2D rb;
    private Animator animator;
    private EnemyHealth enemyHealth;

    private EnemyState currentState = EnemyState.Chase;
    private Vector2 facingDirection = Vector2.down;
    private float stateEndTime;
    private bool hasHit;


    public void SetTarget(Transform target)
    {
        player = target;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        enemyHealth = GetComponent<EnemyHealth>();
        SetAttackWarning(false);
    }

    private void FixedUpdate()
    {
        if(GameManager.Instance != null && GameManager.Instance.IsGameFinished)
        {
            CancelAttack();
            StopMoving();
            SetAttackWarning(false);
            return;
        }

        if(player == null)
        {
            StopMoving();
            return;
        }

        //넉백 중에는 이동 및 공격 중단
        if(enemyHealth != null && enemyHealth.IsKnockedBack)
        {
            CancelAttack();
            animator.SetBool("IsMoving", false);
            return;
        }

        switch (currentState)
        {
            case EnemyState.Chase:
                ChasePlayer();
                break;

            case EnemyState.Windup:
                StopMoving();

                if(Time.time >= stateEndTime)
                {
                    StartAttack();
                }
                break;

            case EnemyState.Attack:
                StopMoving();
                break;

            case EnemyState.Recovery:
                StopMoving();

                if(Time.time >= stateEndTime)
                {
                    currentState = EnemyState.Chase;
                }
                break;

            case EnemyState.Stunned:
                StopMoving();

                if(Time.time >= stateEndTime)
                {
                    currentState = EnemyState.Chase;
                }
                break;
        }

    }

    private void ChasePlayer()
    {
        Vector2 direction = (Vector2)player.position - rb.position;

        float distance = direction.magnitude;

        if(direction.sqrMagnitude > 0.0001f)
        {
            UpdateDirection(direction);
        }

        if(distance > stoppingDistance)
        {
            rb.linearVelocity = direction.normalized * moveSpeed;

            animator.SetBool("IsMoving", true);
        }
        else
        {
            StartWindup();
        }
    }

    private void StartWindup()
    {
        StopMoving();

        currentState = EnemyState.Windup;
        stateEndTime = Time.time + windupTime;

        SetAttackWarning(true);

        Debug.Log("공격 준비");
    }

    private void StartAttack()
    {
        currentState = EnemyState.Attack;
        hasHit = false;

        animator.SetTrigger("Attack");
    }

    //Animation Event에서 호출
    public void OnAttackHit()
    {
        if(GameManager.Instance != null && GameManager.Instance.IsGameFinished)
            return;
        
        if(!isActiveAndEnabled)
            return;

        if(currentState != EnemyState.Attack || hasHit)
            return;

        if(enemyHealth != null && enemyHealth.IsKnockedBack)
            return;

        hasHit = true;
        SetAttackWarning(false);

        if(player == null)
            return;

        Vector2 direction = (Vector2)player.position - rb.position;

        float distance = direction.magnitude;

        float dot = Vector2.Dot(facingDirection, direction.normalized);

        if(distance <= attackRange && (dot >= 0.4f || distance < 0.0001f))
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

            if(playerHealth == null || playerHealth.IsDead)
                return;
            
            PlayerParry playerParry = player.GetComponent<PlayerParry>();

            if(playerParry != null && playerParry.TryParry(this))
            {
                return;
            }

            playerHealth.TakeDamage(attackDamage);
            
        }
        else
        {
            Debug.Log("몬스터 공격 빗나감");
        }
    }

    //공격 애니메이션 마지막 프레임에서 호출
    public void OnAttackEnd()
    {
        if(currentState != EnemyState.Attack)
            return;

        currentState = EnemyState.Recovery;
        stateEndTime = Time.time + recoveryTime;

        SetAttackWarning(false);
    }

    private void CancelAttack()
    {
        if(currentState == EnemyState.Windup || currentState == EnemyState.Attack)
        {
            animator.ResetTrigger("Attack");
            animator.Play("Idle", 0, 0f);

            currentState = EnemyState.Recovery;
            stateEndTime = Time.time + recoveryTime;

            SetAttackWarning(false);
        }
    }

    private void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsMoving", false);
    }

    private void UpdateDirection(Vector2 direction)
    {
        if(Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            facingDirection = new Vector2(Mathf.Sign(direction.x), 0);
        }
        else
        {
            facingDirection = new Vector2(0, Mathf.Sign(direction.y));
        }

        animator.SetFloat("MoveX", facingDirection.x);
        animator.SetFloat("MoveY", facingDirection.y);
    }

    private void SetAttackWarning(bool visible)
    {
        if(attackWarning != null)
        {
            attackWarning.SetActive(visible);
        }
    }

    public void Stun(float duration)
    {
        currentState = EnemyState.Stunned;
        stateEndTime = Time.time + duration;

        StopMoving();

        animator.ResetTrigger("Attack");
        animator.Play("Idle", 0, 0f);

        SetAttackWarning(false);
    }

    public void StopForDeath()
    {
        StopMoving();

        SetAttackWarning(false);

        animator.ResetTrigger("Attack");

        enabled = false;
    }
}
