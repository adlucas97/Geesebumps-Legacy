using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private List<GameObject> patrolPoints;

	[SerializeField]
	private LayerMask groundMask;

	[SerializeField]
	private GameObject currentPlatform;

	[Header("Patrol Variables")]
	[SerializeField]
	private bool avanzar;

	[Header("Patrol Variables")]
	[SerializeField]
	private bool patrol;

	[SerializeField]
	private float raycastSizeMultiplier;

	[SerializeField]
	private float changeTargetDistance;

	[SerializeField]
	private float actualrunningSpeed;

	[SerializeField]
	private float rightTargetMultiplier;

	[SerializeField]
	private float leftTargetMultiplier;

	[SerializeField]
	private Vector3 distanceVector;

	[SerializeField]
	private Vector3 targetPointPosition;

	[Range(0f, 1f)]
	[SerializeField]
	private int currentTargetPoint;

	[SerializeField]
	private float platformSpeed;

	[Header("Floor Run Variables")]
	[SerializeField]
	private float floorRunMultiplier;

	private SpriteRenderer ghostSpriteRenderer;

	private Animator ghostAnimator;

	private Rigidbody2D rigidBody;

	private void Awake()
	{
		currentPlatform = DetectPlatform();
		if (currentPlatform.name == "Platform(Clone)")
		{
			patrol = true;
			avanzar = false;
			patrolPoints[0] = currentPlatform.transform.Find("Patrol Point1").gameObject;
			patrolPoints[1] = currentPlatform.transform.Find("Patrol Point2").gameObject;
		}
		else
		{
			avanzar = true;
		}
	}

	private void Start()
	{
		rigidBody = GetComponent<Rigidbody2D>();
		ghostSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
		ghostAnimator = GetComponentInChildren<Animator>();
	}

	private void Update()
	{
		platformSpeed = GameManager.sharedInstance.groundSpeed;
		if (patrol)
		{
			avanzar = false;
			targetPointPosition = patrolPoints[currentTargetPoint].transform.position;
			distanceVector = targetPointPosition - base.transform.position;
			if (Mathf.Abs(distanceVector.x) < changeTargetDistance)
			{
				if (currentTargetPoint == 0)
				{
					currentTargetPoint = 1;
					actualrunningSpeed = platformSpeed * leftTargetMultiplier;
					ghostSpriteRenderer.flipX = true;
				}
				else
				{
					currentTargetPoint = 0;
					actualrunningSpeed = platformSpeed * rightTargetMultiplier;
					ghostSpriteRenderer.flipX = false;
				}
			}
			base.transform.position = Vector2.MoveTowards(base.transform.position, new Vector3(targetPointPosition.x, base.transform.position.y, 0f), actualrunningSpeed * Time.deltaTime);
			if (DetectPlatform() == null)
			{
				Object.Destroy(base.gameObject);
				MonoBehaviour.print("fallo ");
			}
		}
		Debug.DrawRay(base.transform.position, Vector2.down * raycastSizeMultiplier, Color.blue);
	}

	private void FixedUpdate()
	{
		if (avanzar)
		{
			rigidBody.velocity = new Vector2((0f - platformSpeed) * floorRunMultiplier, rigidBody.velocity.y);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Enemy Destroyer") || collision.CompareTag("Floor Destroyer"))
		{
			Object.Destroy(base.gameObject);
		}
		else if (collision.CompareTag("Light"))
		{
			GameManager.sharedInstance.AddPoints();
			base.transform.Find("Enemy Trigger").gameObject.SetActive(value: false);
			StartCoroutine(DieAnimation());
		}
	}

	private GameObject DetectPlatform()
	{
		RaycastHit2D raycastHit2D = Physics2D.Raycast(base.transform.position, Vector2.down, raycastSizeMultiplier, groundMask);
		if (!raycastHit2D)
		{
			return null;
		}
		return raycastHit2D.transform.gameObject;
	}

	private IEnumerator DieAnimation()
	{
		ghostAnimator.SetTrigger("DieAnimation");
		yield return new WaitForEndOfFrame();
		float length = ghostAnimator.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.length;
		yield return new WaitForSeconds(length);
		Object.Destroy(base.gameObject);
	}
}
