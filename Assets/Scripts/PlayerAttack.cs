using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float attackRange = 0.7f;
    [SerializeField] private float attackOffset = 0.8f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int attackDamage = 20;
    [SerializeField] private float knockbackForce = 4f;
    [SerializeField] private float hitstopDuration = 0.03f;
    [SerializeField] private float shakeDuration = 0.1f;
    [SerializeField] private float shakeStrength = 0.05f;
    
    [Header("Particle Effect")]
    [SerializeField] private GameObject hitParticlePrefab;

    [Header("Sound Effect")]
    [SerializeField] private AudioClip swingSound;
    [SerializeField] private AudioClip hitSound;

    [SerializeField] private float swingVolume = 0.3f;
    [SerializeField] private float hitVolume = 0.5f;

    private AudioSource audioSource;

    private Camera mainCamera;
    private Animator animator;

    private Vector2 attackDirection = Vector2.down;
    private float nextAttackTime = 0f;

    private Vector2 lockedAttackDirection = Vector2.down;
    private bool hasHit = false;
    
    private Hitstop hitstop;

    private CameraShake cameraShake;

    private void Awake()
    {
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();
        hitstop = GetComponent<Hitstop>();
        audioSource = GetComponent<AudioSource>();

        if(mainCamera != null)
        {
            cameraShake = mainCamera.GetComponent<CameraShake>();
        }
    }

    private void Update()
    {
        if(Mouse.current == null || mainCamera == null)
            return;

        UpdateAttackDirection();

        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryAttack();
        }

        Debug.DrawRay(transform.position, attackDirection * 2f, Color.red);
    }

    private void UpdateAttackDirection()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector2 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mousePosition);

        Vector2 direction = mouseWorldPosition - (Vector2)transform.position;

        if(direction.sqrMagnitude > 0.0001f)
        {
            attackDirection = direction.normalized;
        }
    }
    
    private Vector2 GetAttackDirection()
    {
        if(Mathf.Abs(attackDirection.x) > Mathf.Abs(attackDirection.y))
        {
            return new Vector2(Mathf.Sign(attackDirection.x), 0);
        }
        return new Vector2(0, Mathf.Sign(attackDirection.y));
    }

    private void TryAttack()
    {
        if(Time.time < nextAttackTime)
            return;

        if(animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Attack"))
            return;
        
        nextAttackTime = Time.time + attackCooldown;

        lockedAttackDirection = GetAttackDirection();
        hasHit = false;
        
        animator.SetFloat("AttackX", lockedAttackDirection.x);
        animator.SetFloat("AttackY", lockedAttackDirection.y);
        animator.SetTrigger("Attack");

        PlaySound(swingSound, swingVolume);
    }

    public void OnAttackHit()
    {
        if(hasHit)
            return;

        hasHit = true;

        DetectEnemies(lockedAttackDirection);
    }

    private void DetectEnemies(Vector2 direction)
    {
        Vector2 attackPosition = (Vector2)transform.position + direction * attackOffset;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, attackRange, enemyLayer);

        bool hitSuccess = false;

        AudioClip selectedHitSound = hitSound;
        float closestDistance = float.MaxValue;

        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if(enemyHealth != null && damagedEnemies.Add(enemyHealth))
            {
                Vector2 knockbackDirection = (Vector2)enemy.transform.position - (Vector2)transform.position;

                float distance = Vector2.Distance(transform.position, enemyHealth.transform.position);

                if(distance < closestDistance)
                {
                    closestDistance = distance;

                    selectedHitSound = enemyHealth.HitSound != null ? enemyHealth.HitSound : hitSound;
                }

                SpawnHitParticle(enemyHealth.transform.position);

                enemyHealth.TakeDamage(attackDamage);

                enemyHealth.ApplyKnockback(knockbackDirection, knockbackForce);

                hitSuccess = true;
            }
        }

        if(hitSuccess)
        {
            PlaySound(selectedHitSound, hitVolume);

            if(hitstop != null)
            {
                hitstop.PlayHitstop(hitstopDuration);
            }

            if(cameraShake != null)
            {
                cameraShake.Shake(shakeDuration, shakeStrength);
            }
        }
    }

    private void SpawnHitParticle(Vector2 position)
    {
        if(hitParticlePrefab == null)
            return;

        Instantiate(hitParticlePrefab, position, Quaternion.identity);
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 attackPosition = (Vector2)transform.position + GetAttackDirection() * attackOffset;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPosition, attackRange);        
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if(audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip, volume);
    }
}
