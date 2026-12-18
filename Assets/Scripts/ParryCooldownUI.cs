using UnityEngine;
using TMPro;

public class ParryCooldownUI : MonoBehaviour
{
    [SerializeField] private PlayerParry playerParry;

    private TMP_Text cooldownText;

    private void Awake()
    {
        cooldownText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if(playerParry == null)
            return;

        float remaining = playerParry.CooldownRemaining;

        if(playerParry.IsParrying)
        {
            cooldownText.text = "[SPACE] PARRY ACTIVE";
            cooldownText.color = Color.white;
        }
        else if (remaining <= 0f)
        {
            cooldownText.text = "[SPACE] PARRY READY";
            cooldownText.color = new Color(0.4f, 0.9f, 1f);
        }
        else
        {
            float displayTime = Mathf.Ceil(remaining * 10f) / 10f;

            cooldownText.text = $"[SPACE] PARRY {displayTime:F1}s";

            cooldownText.color = Color.gray;
        }
    }
}
