using UnityEngine;

public class CombatTextSpawner : MonoBehaviour
{
    public static CombatTextSpawner Instance { get; private set; }

    [SerializeField] private FloatingCombatText combatTextPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void Show(string message, Vector3 position, Color color)
    {
        if(combatTextPrefab == null)
            return;

        FloatingCombatText combatText = Instantiate(combatTextPrefab, position, Quaternion.identity);

        combatText.Initialize(message, color);
    }

    private void Oestroy()
    {
        if(Instance == this)
            Instance = null;     
    }
}
