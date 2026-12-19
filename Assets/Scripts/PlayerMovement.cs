using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastDirection = Vector2.down;

    private PlayerParry playerParry;
    private PlayerAttack playerAttack;

    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerParry = GetComponent<PlayerParry>();
        playerAttack = GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        if(GameManager.Instance != null && GameManager.Instance.IsPaused)
            return;

        // 공격 및 패링 중 이동 제한
        if((playerAttack != null && playerAttack.IsAttacking) || (playerParry != null && playerParry.IsParrying))
        {
            moveInput = Vector2.zero;

            UpdateAnimation();

            return;
        }

        Keyboard keyboard = Keyboard.current;

        moveInput = Vector2.zero;

        if(keyboard != null)
        {
            if(keyboard.wKey.isPressed)
                moveInput.y += 1;

            if(keyboard.sKey.isPressed)
                moveInput.y -= 1;

            if(keyboard.aKey.isPressed)
                moveInput.x -= 1;

            if(keyboard.dKey.isPressed)
                moveInput.x += 1;
        }

        moveInput = moveInput.normalized;

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if((playerParry != null && playerParry.IsParrying) || (playerAttack != null && playerAttack.IsAttacking))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void UpdateAnimation()
    {
        bool isMoving = moveInput.sqrMagnitude > 0;

        if(isMoving)
        {
            if(Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
            {
                lastDirection = new Vector2(Mathf.Sign(moveInput.x), 0);
            }
            else
            {
                lastDirection = new Vector2(0, Mathf.Sign(moveInput.y));
            }
        }

        animator.SetFloat("MoveX", lastDirection.x);
        animator.SetFloat("MoveY", lastDirection.y);
        animator.SetBool("IsMoving", isMoving);
    }
}