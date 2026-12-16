using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energy Settings")]
    [SerializeField] private int maxEnergy = 100;

    [Header("UI")]
    [SerializeField] private Slider energyBar;
    [SerializeField] private TMP_Text energyText;

    private int currentEnergy;

    public int CurrentEnergy => currentEnergy;

    private void Awake()
    {
        currentEnergy = 0;

        if(energyBar != null)
        {
            energyBar.minValue = 0;
            energyBar.maxValue = maxEnergy;
        }

        UpdateEnergyUI();
    }

    public void AddEnergy(int amount)
    {
        if(amount <= 0)
            return;

        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);

        UpdateEnergyUI();
    }

    public bool TrySpendEnergy(int amount)
    {
        if(amount < 0 || currentEnergy < amount)
            return false;

        currentEnergy -= amount;

        UpdateEnergyUI();

        return true;
    }

    private void UpdateEnergyUI()
    {
        if(energyBar != null)
        {
            energyBar.value = currentEnergy;
        }

        if(energyText != null)
        {
            energyText.text = $"ENERGY {currentEnergy} / {maxEnergy}";
        }
    }
}
