using System;
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 40;
    [SerializeField] private int scoreValue = 100;

    [Header("Hit Effect")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float hitFlashDuration = 0.1f;

    [Header("Sound Effect")]
    [SerializeField] private AudioClip hitSound;

    [SerializeField] private float knockbackDuration = 0.2f;

    private float knockbackUntil;

    public bool IsKnockedBack => Time.time < knockbackUntil;
    public AudioClip HitSound => hitSound;

    private int currentHealth;
    private bool isDead = false;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine hitFlashCoroutine;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if(spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void TakeDamage(int damage)
    {
        if(isDead)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(gameObject.name + "남은 체력: " + currentHealth + " / " + maxHealth);

        if(currentHealth <= 0)
        {
            Die();
            return;
        }

        PlayHitFlash();
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if(isDead || rb == null)
            return;

        knockbackUntil = Time.time + knockbackDuration;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }

    private void PlayHitFlash()
    {
        if(spriteRenderer == null)
            return;

        if(hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        spriteRenderer.color = hitColor;

        yield return new WaitForSeconds(hitFlashDuration);

        spriteRenderer.color = originalColor;

        hitFlashCoroutine = null;
    }

    private void Die()
    {
        isDead = true;

        Debug.Log(gameObject.name + "처치! 점수: " + scoreValue);

        Destroy(gameObject);
    }
}
