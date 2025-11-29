using System.Collections;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private GameObject platformPrefab;

	[Header("Variables")]
	[SerializeField]
	private float fl_secondPlatformHeight;

	[Header("Variables")]
	[SerializeField]
	private float fl_secondPlatformSpawnTime;

	[SerializeField]
	public int secondPlatformProbability;

	private void Start()
	{
		StartCoroutine(SpawnPlatform());
	}

	private IEnumerator SpawnPlatform()
	{
		yield return new WaitForSeconds(5f);
		while (GameManager.sharedInstance.currentGameState == gameState.inGame)
		{
			int spawnSeconds = Random.Range(3, 15);
			Object.Instantiate(platformPrefab, base.transform.position, base.transform.rotation);
			if (CalcProbability.CalculateProbability(secondPlatformProbability))
			{
				yield return new WaitForSeconds(fl_secondPlatformSpawnTime);
				Object.Instantiate(platformPrefab, new Vector3(base.transform.position.x, base.transform.position.y + fl_secondPlatformHeight, base.transform.position.z), base.transform.rotation);
			}
			yield return new WaitForSeconds(spawnSeconds);
		}
	}
}
