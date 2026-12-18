using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerParry : MonoBehaviour
{
    [Header("Parry Settings")]
    [SerializeField] private float parryDuration = 0.2f;
    [SerializeField] private float parryCooldown = 1f;
    [SerializeField] private float stunDuration = 0.5f;

    [Header("Parry Effects")]
    [SerializeField] private GameObject parryParticlePrefab;
    [SerializeField] private AudioClip parrySound;

    [Header("Hit Feedback")]
    [SerializeField] private float hitstopDuration = 0.07f;
    [SerializeField] private float shakeDuration = 0.1f;
    [SerializeField] private float shakeStrength = 0.03f;

    private Hitstop hitstop;
    private CameraShake cameraShake;

    private AudioSource audioSource;

    private float parryEndTime;
    private float nextParryTime;

    private PlayerHealth playerHealth;
    private Animator animator;
    private Camera mainCamera;

    private PlayerEnergy playerEnergy;

    private PlayerAttack playerAttack;

    public bool IsParrying => Time.time < parryEndTime;

    public float CooldownRemaining => Mathf.Max(0f, nextParryTime - Time.time);

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        hitstop = GetComponent<Hitstop>();
        playerEnergy = GetComponent<PlayerEnergy>();
        playerAttack = GetComponent<PlayerAttack>();

        if(mainCamera != null)
        {
            cameraShake = mainCamera.GetComponent<CameraShake>();
        }
    }

    private void Update()
    {
        if(GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        if(playerHealth != null && playerHealth.IsDead)
        {
            animator.SetBool("IsParrying", false);
            return;
        }

        if(Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartParry();
        }

        animator.SetBool("IsParrying", IsParrying);
    }

    private void StartParry()
    {
        if(Time.time < nextParryTime)
            return;

        // 일반 공격 및 차지 공격 중 패링 제한
        if(playerAttack != null && playerAttack.IsAttacking)
            return;

        Vector2 direction = GetParryDirection();

        animator.SetFloat("ParryX", direction.x);
        animator.SetFloat("ParryY", direction.y);

        parryEndTime = Time.time + parryDuration;
        nextParryTime = Time.time + parryCooldown;

        Debug.Log("패링 시도");
    }

    private Vector2 GetParryDirection()
    {
        Vector2 direction = new Vector2(animator.GetFloat("MoveX"), animator.GetFloat("MoveY"));

        if(Mouse.current != null && mainCamera != null)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Vector2 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mousePosition);

            Vector2 mouseDirection = mouseWorldPosition - (Vector2)transform.position;

            if(mouseDirection.sqrMagnitude > 0.0001f)
            {
                direction = mouseDirection;
            }
        }

        if(direction.sqrMagnitude < 0.0001f)
            return Vector2.down;

        if(Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            return new Vector2(Mathf.Sign(direction.x), 0);
        }

        return new Vector2(0, Mathf.Sign(direction.y));
    }

    public bool TryParry(EnemyAI attacker)
    {
        if(!IsParrying || attacker == null)
            return false;
        
        attacker.Stun(stunDuration);

        if(playerEnergy != null)
        {
            int previousEnergy = playerEnergy.CurrentEnergy;

            playerEnergy.AddEnergy(25);

            int gainedEnergy = playerEnergy.CurrentEnergy - previousEnergy;

            if (gainedEnergy > 0 && CombatTextSpawner.Instance != null)
            {
                CombatTextSpawner.Instance.Show("ENERGY +" + gainedEnergy, transform.position + Vector3.up * 0.7f, new Color(0.4f, 1f, 1f));
            }
        }

        if(CombatTextSpawner.Instance != null)
        {
            CombatTextSpawner.Instance.Show("PARRY!", transform.position + Vector3.up * 1.2f, new Color(0.2f, 0.8f, 1f));
        }

        //플레이어와 몬스터 사이에 파티클 생성
        Vector3 effectPosition = (transform.position + attacker.transform.position) * 0.5f;

        if(parryParticlePrefab != null)
        {
            Instantiate(parryParticlePrefab, effectPosition, Quaternion.identity);
        }

        //패링 효과음 재생
        if(audioSource != null && parrySound != null)
        {
            audioSource.PlayOneShot(parrySound);
        }

        // 히트스톱
        if(hitstop != null)
            {
                hitstop.PlayHitstop(hitstopDuration);
            }

        // 화면 흔들림
        if(cameraShake != null)
        {
            cameraShake.Shake(shakeDuration, shakeStrength);
        }

        Debug.Log("패링 성공!");

        return true;
    }

    private void OnDisable()
    {
        parryEndTime = 0f;

        if(animator != null)
        {
            animator.SetBool("IsParrying", false);
        }
    }
}
