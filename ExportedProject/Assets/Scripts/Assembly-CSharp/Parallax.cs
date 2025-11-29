using UnityEngine;

public class Parallax : MonoBehaviour
{
	[SerializeField]
	private float parallaxMultiplier;

	[SerializeField]
	private GameObject complementaryBackgroundLayer;

	private float complementaryBackgroundSize;

	private void Start()
	{
		complementaryBackgroundSize = GetComponentInChildren<SpriteRenderer>().bounds.size.x * 2f;
	}

	private void Update()
	{
		base.transform.Translate(new Vector2(-1f, 0f) * parallaxMultiplier * Time.deltaTime * GameManager.sharedInstance.groundSpeed);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("parallaxCollider"))
		{
			base.transform.position = new Vector2(complementaryBackgroundLayer.transform.position.x + complementaryBackgroundSize, base.transform.position.y);
		}
	}
}
