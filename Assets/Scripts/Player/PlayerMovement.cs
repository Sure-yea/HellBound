using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    private Rigidbody2D body;
    private Animator Anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;
    

    [SerializeField] private float dashingVelocity = 14f;
    [SerializeField] private float dashingTime = 0.5f;
    private UnityEngine.Vector2 dashingDir;
    private bool isDashing;
    private bool canDash = true;

    [SerializeField] TrailRenderer trailRenderer;
    private bool dashInput;
    private void Awake()
    {
        //grabbinn the references
        body = GetComponent<Rigidbody2D>();
        Anim= GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        
        trailRenderer.emitting = false; //start me dashing dikh rha tha

        
        //default
        
        
 
        speed=7f;
        jumpPower=10f;
    }
    
    private void Update()
    {
        if (!enabled)
    {
        Debug.LogError("PlayerMovement is DISABLED!");
    }
    
    
        //setting up basic variables
        horizontalInput = Input.GetAxis("Horizontal");
        float VerticalInput= Input.GetAxis("Vertical");
        Anim.SetBool("Grounded", isGrounded());
        dashInput= Input.GetKeyDown(KeyCode.LeftShift);
        //need to fix: kinda tps to the opposite side when flipping;  somehow it got fixed (idk man)




        

        //kab and konsi Animation
        //run=2, combat=1, idle=0, x
        if(isGrounded())
        {
            if (horizontalInput == 0f)
            Anim.SetInteger("AnimState",0);

            if (horizontalInput > 0.01f)
            {
            transform.localScale = Vector3.one;
            Anim.SetInteger("AnimState",2);
            }
            
            if (horizontalInput < -0.01f)
            {
            transform.localScale = new Vector3(-1, 1, 1);
            Anim.SetInteger("AnimState",2);
            }
        }
        if(!isGrounded())
            Anim.SetTrigger("Jump");
        


        
        

        //Wall jump logic
        if (wallJumpCooldown > 0.2f)
        {   
            body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

            if (onWall() && !isGrounded())
            {
                body.gravityScale = 0.2f;
                //body.velocity = Vector2.zero;
                body.velocity = new Vector2(body.velocity.x, Mathf.Min(body.velocity.y, 0));

                
            }
            else
                body.gravityScale = 2.85f;

            if (Input.GetKey(KeyCode.Space))
                Jump();
        }
        else
            wallJumpCooldown += Time.deltaTime;

        
            
    //dash
    if (dashInput && canDash)
        {
            isDashing = true;
            canDash = false;
            trailRenderer.emitting = true;
            //dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
            dashingDir = new Vector2(Input.GetAxisRaw("Horizontal"),0);
            if (dashingDir == Vector2.zero)
            {
                dashingDir = new Vector2(-transform.localScale.x, 0f);
            }
            StartCoroutine(StopDashing());
        }

        if (isDashing)
        {
            body.velocity = dashingDir.normalized * dashingVelocity;
            return;
        }
        
        if(!onWall() && isGrounded())
        {
            canDash = true;
        }
    }
    private IEnumerator StopDashing()
    {
        yield return new WaitForSeconds(dashingTime);
        trailRenderer.emitting = false;
        isDashing = false;
    }
   
    

    private void Jump()
    {
        if (isGrounded())
        {
            body.velocity = new Vector2(body.velocity.x, jumpPower);
            Anim.SetTrigger("Jump");
        }
        else if (onWall() && !isGrounded())
        {
            if (horizontalInput == 0)
            {
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 13,7);
                //body.velocity= new Vector2(transform.localScale.x*speed,20);
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
                body.velocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 2, 8);

            wallJumpCooldown = 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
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
        //return horizontalInput == 0 && isGrounded() && !onWall();
        return !onWall();
    }
    
    // NEW METHOD! ⭐
    public bool IsDashing()
    {
        return isDashing;
    }

}
