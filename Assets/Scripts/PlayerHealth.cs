using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    [Header("UI")]
    [SerializeField] private Slider hpBar;
    [SerializeField] private TMP_Text hpText;

    private int currentHealth;

    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;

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

        currentHealth = Mathf.Max(0, currentHealth - damage);

        UpdateHealthUI();

        Debug.Log("플레이어 피격: " + currentHealth);

        if(IsDead)
        {
            Die();
        }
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

    private void Die()
    {
        Debug.Log("플레이어 사망");
    }
}
