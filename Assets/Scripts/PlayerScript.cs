using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    float moveInput;
    public Vector3 spawnPoint;

    [Header("Ground Check Settings")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.3f;
    public bool isGrounded;
    public bool isJumping = false;

    bool facingRight = false;
    public bool isCrouching = false;
    public bool canInteract = false;
    public bool canFlip = true;
    public GameObject obj = null;

    Rigidbody2D rb2d;
    //Animator anim;

    //public AudioSource jumpSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPoint = transform.position;
        rb2d = GetComponent<Rigidbody2D>();
        //anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //moves player
        rb2d.linearVelocity = new Vector2(moveInput * moveSpeed, rb2d.linearVelocityY);

        //if (moveInput != 0)
        //{
        //    anim.SetBool("isWalking", true);
        //}
        //else
        //{
        //    anim.SetBool("isWalking", false);
        //}

        //flips player 
        if (moveInput < 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput > 0 && facingRight)
        {
            Flip();
        }

        //performs ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && rb2d.linearVelocityY < 0.1f)
        {
            //anim.SetBool("Jump", false);
            isJumping = false;
        }
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        if (!isCrouching)
        {
            Debug.Log(ctx.ReadValue<Vector2>());
            moveInput = ctx.ReadValue<Vector2>().x;
        }
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (isGrounded && isJumping == false)
        {
            isJumping = true;
            isGrounded = false;
            // rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpForce);
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, 0);
            rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            //anim.SetBool("Jump", true);
        }
    }

    public void Idle(InputAction.CallbackContext ctx)
    {
        moveInput = 0;
        //anim.SetBool("isWalking", false);
    }

    public void Crouch(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if (isGrounded)
            {
                isCrouching = true;
                //anim.SetBool("Crouch", true);
            }
        }
        else if (ctx.canceled)
        {
            isCrouching = false;
            //anim.SetBool("Crouch", false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Interactable"))
        {
            canInteract = true;
            obj = collision.gameObject;
        }
    }

    public void Interact(InputAction.CallbackContext ctx)
    {
        if (ctx.started && canInteract)
        {
            canFlip = false;
            obj.transform.SetParent(this.transform, false);
        }
        if (ctx.canceled)
        { 
            canFlip = true;
            obj.transform.SetParent(null, true);
        }
    }

    void Flip()
    {
        if (canFlip)
        {
            facingRight = !facingRight;
            transform.Rotate(0f, 180f, 0f);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
