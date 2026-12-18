using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    [Header("Hit Feedback")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float hitFlashDuration = 0.12f;

    [Header("UI")]
    [SerializeField] private Slider hpBar;
    [SerializeField] private TMP_Text hpText;

    private int currentHealth;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Color originalColor;
    private Coroutine hitFlashCoroutine;

    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalColor = spriteRenderer.color;

        if(hpBar != null)
        {
            hpBar.minValue = 0;
            hpBar.maxValue = maxHealth;
        }

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if(IsDead || damage <= 0)
            return;

        if(GameManager.Instance != null && GameManager.Instance.IsGameFinished)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        //피격 피해량 텍스트 생성
        if(CombatTextSpawner.Instance != null)
        {
            CombatTextSpawner.Instance.Show("-" + damage, transform.position + Vector3.up * 0.7f, new Color(1f, 0.25f, 0.25f));
        }

        UpdateHealthUI();

        Debug.Log("플레이어 피격: " + currentHealth);

        if(IsDead)
        {
            Die();
        }
        else
        {
            PlayHitFlash();
        }
    }

    private void PlayHitFlash()
    {
        if(hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitColor;

        yield return new WaitForSeconds(hitFlashDuration);

        spriteRenderer.color = originalColor;

        hitFlashCoroutine = null;
    }

    private void UpdateHealthUI()
    {
        if(hpBar != null)
        {
            hpBar.value = currentHealth;
        }

        if(hpText != null)
        {
            hpText.text = $"HP {currentHealth} / {maxHealth}";
        }
    }

    public void StopControl()
    {
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerAttack>().enabled = false;
        GetComponent<PlayerParry>().enabled = false;

        rb.linearVelocity = Vector2.zero;

        animator.SetBool("IsMoving", false);
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("ChargeAttack");
    }

    private void Die()
    {
        StopAllCoroutines();

        spriteRenderer.color = originalColor;

        StopControl();

        rb.simulated = false;

        animator.SetBool("IsDead", true);

        if(GameManager.Instance != null)
        {
            GameManager.Instance.EndGame(false);
        }
    }
}
