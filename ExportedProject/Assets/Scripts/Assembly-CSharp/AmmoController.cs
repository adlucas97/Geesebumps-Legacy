using UnityEngine;

public class AmmoController : MonoBehaviour
{
	private float fl_GameSpeed;

	private void Update()
	{
		fl_GameSpeed = 0f - GameManager.sharedInstance.groundSpeed;
		base.transform.Translate(new Vector2(1f, 0f) * fl_GameSpeed * Time.deltaTime);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Enemy Destroyer"))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
