using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private Rigidbody2D rigidBody;

	[SerializeField]
	private GameObject touchingSurface;

	[Header("Variables")]
	[SerializeField]
	private float jumpForce;

	[Header("Variables")]
	[SerializeField]
	private float jumpForceMultiplier;

	[SerializeField]
	private LayerMask groundMask;

	[SerializeField]
	private float fl_raycastMultiplier;

	[SerializeField]
	public Vector3 Position;

	private float jumpForceFlag;

	public bool isTouchingTheGround;

	private void Start()
	{
		jumpForceFlag = jumpForce;
	}

	private void Update()
	{
		isTouchingTheGround = !IsTouchingTheGround();
		Position = base.transform.position;
		Debug.DrawRay(base.transform.position, Vector2.down * fl_raycastMultiplier, Color.blue);
	}

	public void Jump(InputAction.CallbackContext value)
	{
		if (value.started)
		{
			JumpAction();
		}
	}

	public void JumpAction()
	{
		if (IsTouchingTheGround())
		{
			if (IsTouchingPlatform())
			{
				jumpForce *= jumpForceMultiplier;
			}
			else
			{
				jumpForce = jumpForceFlag;
			}
			rigidBody.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
			jumpForce = jumpForceFlag;
		}
	}

	private bool IsTouchingTheGround()
	{
		if ((bool)Physics2D.Raycast(base.transform.position, Vector2.down, fl_raycastMultiplier, groundMask))
		{
			return true;
		}
		return false;
	}

	private bool IsTouchingPlatform()
	{
		touchingSurface = Physics2D.Raycast(base.transform.position, Vector2.down, fl_raycastMultiplier, groundMask).transform.gameObject;
		if (touchingSurface.name == "Platform(Clone)")
		{
			return true;
		}
		return false;
	}
}
