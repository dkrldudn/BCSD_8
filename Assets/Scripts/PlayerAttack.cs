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

    [Header("Charge Settings")]
    [SerializeField] private float firstChargeTime = 0.5f;
    [SerializeField] private float secondChargeTime = 1.5f;
    [SerializeField] private int firstChargeCost = 50;
    [SerializeField] private int secondChargeCost = 100;
    [SerializeField] private int firstChargeDamage = 60;
    [SerializeField] private int secondChargeDamage = 120;

    [SerializeField] private float firstChargeKnockback = 6f;
    [SerializeField] private float secondChargeKnockback = 9f;

    [Header("Charge Effect")]
    [SerializeField] private ParticleSystem chargeAura;

    [SerializeField] private ParticleSystem chargeWavePrefab;

    [Header("Charge Feedback")]
    [SerializeField] private float firstChargeHitstop = 0.08f;
    [SerializeField] private float secondChargeHitstop = 0.12f;

    [SerializeField] private float firstChargeShakeDuration = 0.12f;
    [SerializeField] private float secondChargeShakeDuration = 0.17f;

    [SerializeField] private float firstChargeShakeStrength = 0.035f;
    [SerializeField] private float secondChargeShakeStrength = 0.055f;

    [Header("Charge Sound Effects")]
    [SerializeField] private AudioClip chargeSound;

    [SerializeField] private AudioClip firstChargeAttackSound;
    [SerializeField] private AudioClip secondChargeAttackSound;

    [SerializeField] private float chargeReadyVolume = 0.35f;
    [SerializeField] private float chargeAttackVolume = 0.6f;

    private bool hasPlayedChargeSound;

    private int currentAttackLevel = 0;

    private bool isCharging;
    private float chargeTime;

    public bool IsCharging => isCharging;

    public bool IsAttacking
    {
        get
        {
            if(animator == null)
                return false;
            
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if(state.IsName("Base Layer.Attack") || state.IsName("Base Layer.ChargeAttack"))
                return true;
            
            if(animator.IsInTransition(0))
            {
                state = animator.GetNextAnimatorStateInfo(0);

                if(state.IsName("Base Layer.Attack") || state.IsName("Base Layer.ChargeAttack"))
                    return true;
            }

            return false;
        }
    }

    private AudioSource audioSource;

    private Camera mainCamera;
    private Animator animator;

    private Vector2 attackDirection = Vector2.down;
    private float nextAttackTime = 0f;

    private Vector2 lockedAttackDirection = Vector2.down;
    private bool hasHit = false;
    
    private Hitstop hitstop;

    private CameraShake cameraShake;

    private PlayerParry playerParry;

    private PlayerEnergy playerEnergy;

    private void Awake()
    {
        mainCamera = Camera.main;
        animator = GetComponent<Animator>();
        hitstop = GetComponent<Hitstop>();
        audioSource = GetComponent<AudioSource>();
        playerParry = GetComponent<PlayerParry>();
        playerEnergy = GetComponent<PlayerEnergy>();

        if(mainCamera != null)
        {
            cameraShake = mainCamera.GetComponent<CameraShake>();
        }
    }

    private void Update()
    {
        if(GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            isCharging = false;
            chargeTime = 0f;

            UpdateChargeEffect();

            return;
        }

        if(Mouse.current == null || mainCamera == null)
            return;

        UpdateAttackDirection();

        HandleChargeInput();
        UpdateChargeSound();

        UpdateChargeEffect();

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

    private void UpdateChargeSound()
    {
        if(!isCharging)
        {
            hasPlayedChargeSound = false;
            return;
        }

        // 에너지가 부족하면 충전을 재생하지 않음
        if(playerEnergy == null || playerEnergy.CurrentEnergy < firstChargeCost)
            return;

        // 0.3초 이상 충전했을 때 한 번만 재생
        if(chargeTime >= 0.3f && !hasPlayedChargeSound)
        {
            PlaySound(chargeSound, chargeReadyVolume);

            hasPlayedChargeSound = true;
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

    private void TryAttack(int chargeLevel)
    {
        if(playerParry != null && playerParry.IsParrying)
            return;

        if(Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return;
        
        if(Time.time < nextAttackTime)
            return;

        if(IsAttacking)
            return;

        // 2단계 차지 에너지 소모
        if(chargeLevel == 2)
        {
            if(playerEnergy == null || !playerEnergy.TrySpendEnergy(secondChargeCost))
            {
                chargeLevel = 1;
            }
        }

        // 1단계 차지 에너지 소모
        if(chargeLevel == 1)
        {
            if(playerEnergy == null || !playerEnergy.TrySpendEnergy(firstChargeCost))
            {
                chargeLevel = 0;
            }
        }

        currentAttackLevel = chargeLevel;
    
        nextAttackTime = Time.time + attackCooldown;

        lockedAttackDirection = GetAttackDirection();
        hasHit = false;
        
        animator.SetFloat("AttackX", lockedAttackDirection.x);
        animator.SetFloat("AttackY", lockedAttackDirection.y);
        
        if(chargeLevel == 0)
        {
            animator.SetTrigger("Attack");
        }
        else
        {
            animator.SetTrigger("ChargeAttack");
        }

        if(chargeLevel == 2)
        {
            PlaySound(secondChargeAttackSound, chargeAttackVolume);
        }
        else if(chargeLevel == 1)
        {
            PlaySound(firstChargeAttackSound, chargeAttackVolume);
        }
        else
        {
            PlaySound(swingSound, swingVolume);
        }
    }

    public void OnAttackHit()
    {
        if(!isActiveAndEnabled)
            return;

        if(hasHit)
            return;

        hasHit = true;

        // 차지 공격일 경우 충격파 생성
        if(currentAttackLevel > 0)
        {
            SpawnChargeWave();
        }

        if(currentAttackLevel == 2 && CombatTextSpawner.Instance != null)
        {
            CombatTextSpawner.Instance.Show("FULL CHARGE!", transform.position + Vector3.up * 1.2f, new Color(1f, 0.8f, 0.2f));
        }

        DetectEnemies(lockedAttackDirection);
    }

    private void DetectEnemies(Vector2 direction)
    {
        Vector2 attackPosition = (Vector2)transform.position + direction * attackOffset;

        float range = attackRange;
        int damage = attackDamage;
        float force = knockbackForce;

        // 1단계 차지 공격 설정
        if(currentAttackLevel == 1)
        {
            attackPosition = transform.position;
            range = attackRange * 2f;
            damage = firstChargeDamage;
            force = firstChargeKnockback;
        }

        // 2단계 차지 공격 설정
        else if(currentAttackLevel == 2)
        {
            attackPosition = transform.position;
            range = attackRange * 3f;
            damage = secondChargeDamage;
            force = secondChargeKnockback;
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPosition, range, enemyLayer);

        bool hitSuccess = false;

        AudioClip selectedHitSound = hitSound;
        float closestDistance = float.MaxValue;

        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponentInParent<EnemyHealth>();

            if(enemyHealth != null && !enemyHealth.IsDead && damagedEnemies.Add(enemyHealth))
            {
                Vector2 knockbackDirection = (Vector2)enemyHealth.transform.position - (Vector2)transform.position;

                float distance = Vector2.Distance(transform.position, enemyHealth.transform.position);

                if(distance < closestDistance)
                {
                    closestDistance = distance;

                    selectedHitSound = enemyHealth.HitSound != null ? enemyHealth.HitSound : hitSound;
                }

                SpawnHitParticle(enemyHealth.transform.position);

                Color damageColor = Color.white;

                if(currentAttackLevel == 1)
                {
                    damageColor = new Color(0.2f, 0.8f, 1f);
                }
                else if (currentAttackLevel == 2)
                {
                    damageColor = new Color(1f, 0.8f, 0.2f);
                }

                if(CombatTextSpawner.Instance != null)
                {
                    CombatTextSpawner.Instance.Show(damage.ToString(), enemyHealth.transform.position + Vector3.up * 0.7f, damageColor);
                }

                enemyHealth.TakeDamage(damage);

                enemyHealth.ApplyKnockback(knockbackDirection, force);

                hitSuccess = true;
            }
        }

        if(hitSuccess)
        {
            PlaySound(selectedHitSound, hitVolume);

            float duration = hitstopDuration;
            float cameraDuration = shakeDuration;
            float strength = shakeStrength;

            if(currentAttackLevel == 1)
            {
                duration = firstChargeHitstop;
                cameraDuration = firstChargeShakeDuration;
                strength = firstChargeShakeStrength;
            }
            else if(currentAttackLevel == 2)
            {
                duration = secondChargeHitstop;
                cameraDuration = secondChargeShakeDuration;
                strength = secondChargeShakeStrength;
            }

            if(hitstop != null)
            {
                hitstop.PlayHitstop(duration);
            }

            if(cameraShake != null)
            {
                cameraShake.Shake(cameraDuration, strength);
            }

            // 일반 공격에서만 에너지 획득 적용
            if(currentAttackLevel == 0 && playerEnergy != null)
            {
                playerEnergy.AddEnergy(5);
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

    private void HandleChargeInput()
    {
        //패링 중이거나 Space를 누르면 충전 취소
        if((playerParry != null && playerParry.IsParrying) || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame))
        {
            isCharging = false;
            chargeTime = 0f;
            return;
        }

        //마우스 버튼을 누르면 충전 시작
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            if(Time.time < nextAttackTime)
                return;

            if(IsAttacking)
                return;

            isCharging = true;
            chargeTime = 0f;
            hasPlayedChargeSound = false;
        }

        if(!isCharging)
            return;

        //마우스 버튼 유지 중 충전 시간 누적
        if(Mouse.current.leftButton.isPressed)
        {
            chargeTime += Time.deltaTime;
        }

        //마우스 버튼 해제 시 공격 단계 결정
        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            int chargeLevel = GetChargeLevel();

            isCharging = false;
            chargeTime = 0f;

            TryAttack(chargeLevel);
        }
    }

    private int GetChargeLevel()
    {
        if(playerEnergy == null)
            return 0;

        int energy = playerEnergy.CurrentEnergy;

        if(chargeTime >= secondChargeTime && energy >= secondChargeCost)
        {
            return 2;
        }

        if(chargeTime >= firstChargeTime && energy >= firstChargeCost)
        {
            return 1;
        }

        return 0;
    }

    private void UpdateChargeEffect()
    {
        if(chargeAura == null)
            return;

        //짧은 클릭이나 충전 종료 시 파티클 제거
        if(!isCharging || chargeTime < 0.15f)
        {
            if(chargeAura.isPlaying)
            {
                chargeAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            return;
        }

        int chargeLevel = GetChargeLevel();

        var main = chargeAura.main;

        if(chargeLevel == 2)
        {
            main.startColor = new Color(1f, 0.8f, 0.2f);
            main.startSize = 0.18f;
        }
        else if(chargeLevel == 1)
        {
            main.startColor = new Color(0.2f, 0.8f, 1f);
            main.startSize = 0.14f;
        }
        else
        {
            main.startColor = Color.white;
            main.startSize = 0.08f;
        }

        if(!chargeAura.isPlaying)
        {
            chargeAura.Play();
        }
    }

    private void SpawnChargeWave()
    {
        if(chargeWavePrefab == null || currentAttackLevel == 0)
            return;

        ParticleSystem wave = Instantiate(chargeWavePrefab, transform.position, Quaternion.identity);

        var main = wave.main;

        //공격 반경에 맞춰 충격파 크기 설정
        if(currentAttackLevel == 1)
        {
            main.startSize = attackRange * 4f;
            main.startColor = new Color(0.2f, 0.8f, 1f);
        }
        else
        {
            main.startSize = attackRange * 6f;
            main.startColor = new Color(1f, 0.8f, 0.2f);
        }

        //시간이 지날수록 크기 증가
        var size = wave.sizeOverLifetime;

        size.enabled = true;
        size.separateAxes = false;

        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.1f, 1f, 1f));

        //시간이 지날수록 투명해짐
        var color = wave.colorOverLifetime;
        color.enabled = true;

        Gradient gradient = new Gradient();

        gradient.SetKeys(new GradientColorKey[] {new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f)}, new GradientAlphaKey[] {new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f)});

        color.color = new ParticleSystem.MinMaxGradient(gradient);

        wave.Play();
    }

    private void OnDisable()
    {
        isCharging = false;
        chargeTime = 0f;

        if(chargeAura != null)
        {
            chargeAura.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
