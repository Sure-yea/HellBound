


using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    
    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private bool enableDoubleJump = true;
    [SerializeField] private float doubleJumpForce = 11f;
    [SerializeField] private float jumpHorizontalBoost = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float x_wall = 4f;
    [SerializeField] private float y_wall = 15f;

    [Header("Dash")]
    [SerializeField] private float dashForce = 70f;
    [SerializeField] private float dashDuration = 0.05f;
    [SerializeField] private float upwardDashMultiplier = 0.2f; // NEW! Reduce upward dash ⭐
    [SerializeField] private TrailRenderer trailRenderer;
    
    private Rigidbody2D body;
    private Animator Anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;
    
    private bool isDashing;
    private bool canDash = true;
    private float dashTimeRemaining;
    private Vector2 dashDirection;
    private float currentDashForce; // Store actual dash force! ⭐
    
    private int jumpsRemaining;
    
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        
        trailRenderer.emitting = false;
        
        // Defaults
        speed = 6f;
        jumpForce = 12f;
        doubleJumpForce=11f;
        upwardDashMultiplier = 0.2f;
        acceleration = 50f;
        deceleration = 50f;
        dashDuration = 0.05f;
        dashForce = 70f;
        x_wall = 4f;
        y_wall = 15f;
    }
    
    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        Anim.SetBool("Grounded", isGrounded());
        
        // Reset jumps when landing!
        if (isGrounded())
        {
            jumpsRemaining = enableDoubleJump ? 1 : 0;
        }
        
        // Flipping - works in air AND on ground!
        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        
        if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        
        // Animations - only on ground
        if(isGrounded())
        {
            if (horizontalInput == 0f)
                Anim.SetInteger("AnimState", 0);
            else
                Anim.SetInteger("AnimState", 2);
        }
        
        if(!isGrounded())
            Anim.SetTrigger("Jump");
        
        // Wall jump logic
        if (wallJumpCooldown > 0.2f)
        {
            if (onWall() && !isGrounded())
            {
                body.gravityScale = 0.2f;
                body.velocity = new Vector2(body.velocity.x, Mathf.Min(body.velocity.y, 0));
            }
            else
            {
                body.gravityScale = 2.85f;
            }
            
            if (Input.GetKeyDown(KeyCode.Space))
                Jump();
        }
        else
        {
            wallJumpCooldown += Time.deltaTime;
        }
        
        // Dash input
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && !isDashing)
        {
            StartDash();
        }
        
        // Reset dash when grounded
        if(onWall() || isGrounded())
        {
            canDash = true;
        }
    }
    
    private void FixedUpdate()
    {
        if (isDashing)
        {
            HandleDash();
        }
        else if (wallJumpCooldown > 0.2f)
        {
            HandleMovement();
        }
    }
    
    // ACCELERATION-BASED MOVEMENT!
    private void HandleMovement()
    {
        float targetVelocityX = horizontalInput * speed;
        float velocityDifference = targetVelocityX - body.velocity.x;
        
        // Choose acceleration or deceleration
        float accelRate = (Mathf.Abs(targetVelocityX) > 0.01f) ? acceleration : deceleration;
        
        // Apply force for smooth acceleration!
        float movement = velocityDifference * accelRate;
        body.AddForce(movement * Vector2.right);
    }
    
    // DOUBLE JUMP WITH DIRECTIONAL MOMENTUM!
    private void Jump()
    {
        // Ground jump
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, 0);
            
            Vector2 jumpDirection = new Vector2(horizontalInput * jumpHorizontalBoost, jumpForce);
            body.AddForce(jumpDirection, ForceMode2D.Impulse);
            
            jumpsRemaining = enableDoubleJump ? 1 : 0;
            Anim.SetTrigger("Jump");
        }
        // Double jump in air!
        else if (jumpsRemaining > 0 && !onWall())
        {
            body.velocity = new Vector2(body.velocity.x, 0);
            
            Vector2 jumpDirection = new Vector2(horizontalInput * jumpHorizontalBoost, doubleJumpForce);
            body.AddForce(jumpDirection, ForceMode2D.Impulse);
            
            jumpsRemaining--;
            Anim.SetTrigger("Jump");
        }
        // Wall jump
        else if (onWall() && !isGrounded())
        {
            if (horizontalInput == 0)
            {
                Vector2 wallJumpForce = new Vector2(-Mathf.Sign(transform.localScale.x) * x_wall, y_wall);
                body.AddForce(wallJumpForce, ForceMode2D.Impulse);
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
            {
                Vector2 wallJumpForce = new Vector2(-Mathf.Sign(transform.localScale.x) * 2f, 8f);
                body.AddForce(wallJumpForce, ForceMode2D.Impulse);
            }
            
            jumpsRemaining = enableDoubleJump ? 1 : 0;
            wallJumpCooldown = 0;
        }
    }
    
    // DASH WITH REDUCED UPWARD FORCE! 🔥
    private void StartDash()
    {
        isDashing = true;
        canDash = false;
        dashTimeRemaining = dashDuration;
        trailRenderer.emitting = true;
        
        // Disable gravity during dash!
        body.gravityScale = 0f;
        
        // Determine dash direction
        dashDirection = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        
        if (dashDirection == Vector2.zero)
        {
            dashDirection = new Vector2(-transform.localScale.x, 0f);
        }
        
        dashDirection.Normalize();
        
        // Reduce force if dashing upward! ⭐
        currentDashForce = dashForce;
        if (dashDirection.y > 0) // If going up
        {
            currentDashForce *= upwardDashMultiplier; // Reduce to 70% (or whatever you set)
        }
        
        // Set velocity!
        body.velocity = dashDirection * currentDashForce;
    }
    
    private void HandleDash()
    {
        dashTimeRemaining -= Time.fixedDeltaTime;
        
        // Keep dash velocity constant!
        body.velocity = dashDirection * currentDashForce;
        
        if (dashTimeRemaining <= 0)
        {
            EndDash();
        }
    }
    
    private void EndDash()
    {
        isDashing = false;
        trailRenderer.emitting = false;
        
        // Re-enable gravity!
        body.gravityScale = 2.85f;
    }
    
    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }
    
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    
    public bool canAttack()
    {
        return !onWall();
    }
    
    public bool IsDashing()
    {
        return isDashing;
    }
}