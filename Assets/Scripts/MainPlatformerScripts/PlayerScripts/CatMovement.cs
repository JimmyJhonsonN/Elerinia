using UnityEngine;
using UnityEngine.InputSystem;

public class CatMovement : MonoBehaviour
{
	private Rigidbody2D rb;

	[Header("Movement")]
	public float moveSpeed = 5f;
	private float horizontalInput;

	[Header("Jumping")]
	public float jumpPower = 7f;

	[Header("Ground Check")]
	public Transform groundCheckPos;
	public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
	public LayerMask groundLayer;

	[Header("Wall Climb")]
	public Transform wallCheckPos;
	public Vector2 wallCheckSize = new Vector2(0.2f, 0.5f);
	public LayerMask wallLayer;
	public float climbSpeed = 3f;

	private bool isClimbing = false;
	private bool isTouchingWall = false;
	private bool isGrounded = false;
	private int wallDirection = 0;

	private int climbDirection = 0; 
	
	private bool justWallJumped = false;
	private bool facingRight = true;



	private void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
	}

private void Update()
{
    isGrounded = CheckGrounded();
    isTouchingWall = CheckWall();

    // Поворот спрайта
    if (horizontalInput > 0 && !facingRight)
        Flip();
    else if (horizontalInput < 0 && facingRight)
        Flip();

    if (isTouchingWall && !isGrounded && !justWallJumped)
    {
        isClimbing = true;
        rb.gravityScale = 0;

        if (climbDirection != 0)
        {
            rb.linearVelocity = new Vector2(0f, climbDirection * climbSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, 0f);
        }
    }
    else
    {
        if (isClimbing)
        {
            isClimbing = false;
            rb.gravityScale = 1;
        }

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }
}


	public void Move(InputAction.CallbackContext context)
	{
		Vector2 input = context.ReadValue<Vector2>();
		horizontalInput = input.x;
	}

	public void Climb(InputAction.CallbackContext context)
	{
		if (context.performed)
			climbDirection = 1;
		else if (context.canceled && climbDirection == 1)
			climbDirection = 0;
	}

	public void GetDown(InputAction.CallbackContext context)
	{
		if (context.performed)
			climbDirection = -1;
		else if (context.canceled && climbDirection == -1)
			climbDirection = 0;
	}


	public void Jump(InputAction.CallbackContext context)
{
	if (context.performed)
	{
		if (isGrounded)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
		}
		else if (isTouchingWall && !isGrounded)
		{
			// Wall jump
			isClimbing = false;
			rb.gravityScale = 1;

			float jumpDir = -wallDirection;
			rb.linearVelocity = new Vector2(jumpDir * moveSpeed, jumpPower);

			justWallJumped = true;
			Invoke(nameof(ResetWallJumpFlag), 0.2f); // 0.2 секунды пауза
		}
	}

	if (context.canceled && rb.linearVelocity.y > 0)
	{
		rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
	}
}

private void ResetWallJumpFlag()
{
	justWallJumped = false;
}


	private bool CheckGrounded()
	{
		return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer);
	}

	private bool CheckWall()
	{
		RaycastHit2D hitLeft = Physics2D.BoxCast(wallCheckPos.position, wallCheckSize, 0, Vector2.left, 0.1f, wallLayer);
		RaycastHit2D hitRight = Physics2D.BoxCast(wallCheckPos.position, wallCheckSize, 0, Vector2.right, 0.1f, wallLayer);

		if (hitLeft.collider != null)
		{
			wallDirection = -1;
			return true;
		}
		else if (hitRight.collider != null)
		{
			wallDirection = 1;
			return true;
		}

		wallDirection = 0;
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawCube(groundCheckPos.position, groundCheckSize);

		Gizmos.color = Color.blue;
		Gizmos.DrawCube(wallCheckPos.position, wallCheckSize);
	}
	
	private void Flip()
{
    facingRight = !facingRight;
    Vector3 scale = transform.localScale;
    scale.x *= -1;
    transform.localScale = scale;
}

}
