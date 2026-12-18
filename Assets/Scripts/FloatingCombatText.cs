using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FloatingCombatText : MonoBehaviour
{
    [Header("Text Settings")]
    [SerializeField] private float moveSpeed = 0.8f;
    [SerializeField] private float lifeTime = 0.8f;

    private TMP_Text textMesh;
    private Color originalColor;
    private float elapsedTime;

    private void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
        originalColor = textMesh.color;
    }

    public void Initialize(string message, Color color)
    {
        textMesh.text = message;
        textMesh.color = color;

        originalColor = color;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        //텍스트를 위로 이동
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        //시간이 지날수록 투명하게 변경
        float progress = Mathf.Clamp01(elapsedTime / lifeTime);

        Color color = originalColor;
        color.a = originalColor.a * (1f-progress);

        textMesh.color = color;

        //수명이 끝나면 삭제
        if(elapsedTime >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
