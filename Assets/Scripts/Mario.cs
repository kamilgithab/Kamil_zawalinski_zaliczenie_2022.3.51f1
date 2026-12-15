using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class Mario : MonoBehaviour
{
    Rigidbody2D rb;
    public float InputHorizontal;
    public bool facingRight = true;
    public float runSpeed = 5f;
    public float airRunSpeed = 2f;
    public float jumpForce = 2f;
    public float AirMultiplier = 0.7f;
    public bool grounded;
    public LayerMask groundLayer;
    public Animator anim;
    public float groundDrag = 5f;
    public float airDrag = 0f;
    public float maxSpeed = 5f;
    public bool isDashing = false;
    public float dashCooldown = 3f;
    public float dashPower;
    public float dashDuration;
    public float dashMaxSpeed;
    public bool canDash;
    public Vector2 dashDir;

    public float coyoteTime = 0.2f;
    public float coyoteTimeCounter;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        canDash = true;
        
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    void FixedUpdate()
    {
        
    }
    void Update()
    {
        grounded = Physics2D.Raycast(transform.position, Vector2.down, 0.7f, groundLayer);
        
        //coyoteTime
        if (grounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
        //coyoteTime


        
        //movement
        InputHorizontal = Input.GetAxisRaw("Horizontal");
        if (!isDashing)
        {
            if (grounded)
            {
                rb.AddForce(new Vector2(InputHorizontal, 0) * runSpeed * Time.deltaTime);
            }
            else
            {
                rb.AddForce(new Vector2(InputHorizontal, 0) * airRunSpeed * Time.deltaTime);
            }
        
            //movement
            if (grounded)
            {
                rb.drag = groundDrag;
            }
            else
            {
                rb.drag = airDrag;
            }
        }

        //animation
        if (InputHorizontal != 0)
        {
            anim.SetBool("isRunning", true);
        }
        else
        {
            anim.SetBool("isRunning", false);
        }
        //animation

        //jumping
        if (Input.GetKeyDown(KeyCode.Space) && coyoteTimeCounter > 0 && !isDashing)
        {
            //rb.drag = groundDrag;
            rb.velocity = new Vector2(rb.velocity.x, 0);
            if(rb.drag == airDrag)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce * AirMultiplier);
            }
            else
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            //rb.AddForce(new Vector2(0, jumpForce * 10), ForceMode2D.Impulse);
            coyoteTimeCounter = 0;
        }
        //jumping

        if (Input.GetAxisRaw("Horizontal") > 0 && !facingRight)
        {
            Flip();
        }
        if (Input.GetAxisRaw("Horizontal") < 0 && facingRight)
        {
            Flip();
        }

        //speed limit
        Vector2 flatVel = new Vector2(rb.velocity.x, 0);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector2 limitedVel = flatVel.normalized * maxSpeed;
            rb.velocity = new Vector2(limitedVel.x, rb.velocity.y);
        }
        //speed limit

        //dashing
        dashDir = new Vector2(
        (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
        (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));



        if (Input.GetKeyDown(KeyCode.UpArrow) && canDash && !isDashing)
        {
            StartCoroutine(Dash());
        }

    }
    void Flip()
    {
        Vector2 currentScale = this.transform.localScale;
        currentScale.x *= -1;
        this.transform.localScale = currentScale;

        facingRight = !facingRight;
    }
    public IEnumerator Dash()
    {
        isDashing = true;
        canDash = false;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        float currentMaxSpeed = maxSpeed;
        maxSpeed = dashMaxSpeed;
        rb.drag = 0;

        rb.velocity = Vector2.zero;
        if(dashDir == Vector2.zero)
        {
            dashDir = new Vector2(facingRight ? 1 : -1, 0);
            rb.AddForce(dashDir.normalized * dashPower, ForceMode2D.Impulse);
        }
        else if (dashDir == new Vector2(0,1))
        {
            rb.AddForce(dashDir.normalized * dashPower * 0.9f, ForceMode2D.Impulse);
        }
        else
        {
            rb.AddForce(dashDir.normalized * dashPower, ForceMode2D.Impulse);
        }
        
        yield return new WaitForSeconds(dashDuration);
        rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.35f);

        rb.drag = groundDrag;
        maxSpeed = currentMaxSpeed;
        isDashing = false;
        rb.gravityScale = originalGravity;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
    void OCollisionEnter2D(Collision2D collision)
    {
        if (isDashing)
        {
            //collision.gameObject.GetComponent<Goomba>().
        }
    }
}
