using System.Collections;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private GameObject lamp;

	[Header("Variables")]
	[SerializeField]
	public bool bl_buttonWasPressed;

	[SerializeField]
	private long vibrationMilliSeconds;

	[SerializeField]
	private long dieVibrationMilliSeconds;

	public bool bl_buttonWasReleased;

	public int enemyContact;

	private float hideLampAnimation;

	private Animator playerAnimator;

	private bool alive = true;

	private const string STATE_ALIVE = "isAlive";

	private const string STATE_IS_JUMPING = "isJumping";

	private void Awake()
	{
		playerAnimator = GetComponentInChildren<Animator>();
	}

	private void Start()
	{
		playerAnimator.SetBool("isAlive", value: true);
		enemyContact = 3;
		alive = true;
	}

	private void Update()
	{
		playerAnimator.SetBool("isJumping", GetComponentInParent<PlayerController>().isTouchingTheGround);
		if (Input.GetKeyDown(KeyCode.E) || bl_buttonWasPressed)
		{
			bl_buttonWasPressed = false;
			lamp.SetActive(value: true);
		}
		else if (Input.GetKeyUp(KeyCode.E) || bl_buttonWasReleased)
		{
			bl_buttonWasReleased = false;
			StartCoroutine(HideLampAnimation());
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Enemy") && alive)
		{
			int num = GameManager.sharedInstance.dieProbability;
			if (CalcProbability.CalculateProbability(num))
			{
				playerAnimator.SetBool("isAlive", value: false);
				Vibration.Vibrate(dieVibrationMilliSeconds);
				alive = false;
				StartCoroutine(IsDead());
				return;
			}
			switch (num)
			{
			case 1:
				num = 5;
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			case 63:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 76:
			case 77:
			case 78:
			case 79:
			case 80:
			case 81:
			case 82:
			case 83:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
				num += 5;
				break;
			default:
				if (num >= 90 && num < 99)
				{
					num++;
				}
				else if (num >= 99)
				{
					num = 99;
				}
				break;
			}
			vibrationMilliSeconds += 10L;
			GameManager.sharedInstance.dieProbability = num;
			Vibration.Vibrate(vibrationMilliSeconds);
			playerAnimator.SetTrigger("gooseBump");
		}
		else if (collision.CompareTag("Ammo"))
		{
			if (GameManager.sharedInstance.ammoUsedTime <= 0f)
			{
				GameManager.sharedInstance.ammoUsedTime = 0f;
			}
			else
			{
				GameManager.sharedInstance.ammoUsedTime = GameManager.sharedInstance.ammoUsedTime - GameManager.sharedInstance.ammoUsedTime * 0.5f;
			}
			Object.Destroy(collision.gameObject);
		}
	}

	public IEnumerator HideLampAnimation()
	{
		lamp.GetComponent<Animator>().SetBool("hide", value: true);
		AnimatorClipInfo[] currentAnimatorClipInfo = lamp.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
		hideLampAnimation = currentAnimatorClipInfo[0].clip.length;
		yield return new WaitForSeconds(hideLampAnimation);
		lamp.SetActive(value: false);
	}

	private IEnumerator IsDead()
	{
		yield return new WaitForEndOfFrame();
		GameManager.sharedInstance.groundSpeed = 0f;
		Time.timeScale = 1f;
		float length = playerAnimator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		yield return new WaitForSeconds(length);
		GameManager.sharedInstance.GameOver();
	}
}
