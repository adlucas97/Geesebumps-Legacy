using UnityEngine;

public class FloorController : MonoBehaviour
{
	private float movingSpeed;

	[SerializeField]
	private GameObject complementaryFloor;

	[SerializeField]
	private float complementaryFloorSize;

	private void Start()
	{
		complementaryFloorSize = 2f * complementaryFloor.GetComponentInChildren<SpriteRenderer>().bounds.size.x;
	}

	private void Update()
	{
		movingSpeed = 0f - GameManager.sharedInstance.groundSpeed;
		base.transform.Translate(new Vector2(1f, 0f) * movingSpeed * Time.deltaTime);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Floor Destroyer"))
		{
			base.transform.position = new Vector2(complementaryFloor.transform.position.x + complementaryFloorSize, base.transform.position.y);
		}
	}
}
