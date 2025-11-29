using UnityEngine;

public class PlatformController : MonoBehaviour
{
	private float platformSpeed;

	[SerializeField]
	private GameObject enemyPrefab;

	[SerializeField]
	private GameObject ammoPrefab;

	[SerializeField]
	private int spawnEnemyProbability;

	[SerializeField]
	private int spawnAmmoProbability;

	[SerializeField]
	private int spawnObjectProbability;

	private void Start()
	{
		if (GameManager.sharedInstance.ammoUsedTime > 7f)
		{
			spawnAmmoProbability = 70;
		}
		if (CalcProbability.CalculateProbability(spawnObjectProbability))
		{
			if (GameManager.sharedInstance.level > 10)
			{
				spawnEnemyProbability += 10;
				spawnAmmoProbability += 10;
			}
			else if (GameManager.sharedInstance.level > 20)
			{
				spawnEnemyProbability += 20;
				spawnAmmoProbability += 10;
			}
			if (CalcProbability.CalculateProbability(spawnEnemyProbability))
			{
				Transform transform = base.transform.Find("EnemySpawner");
				Object.Instantiate(enemyPrefab, transform.position, base.transform.rotation);
			}
			else if (CalcProbability.CalculateProbability(spawnAmmoProbability))
			{
				Transform transform2 = base.transform.Find("EnemySpawner");
				Object.Instantiate(ammoPrefab, transform2.position, base.transform.rotation);
			}
		}
	}

	private void Update()
	{
		platformSpeed = 0f - GameManager.sharedInstance.groundSpeed;
		base.transform.Translate(new Vector2(1f, 0f) * platformSpeed * Time.deltaTime);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Floor Destroyer"))
		{
			Object.Destroy(base.gameObject);
		}
	}

	public float GetPlatformSpeed()
	{
		return platformSpeed;
	}
}
