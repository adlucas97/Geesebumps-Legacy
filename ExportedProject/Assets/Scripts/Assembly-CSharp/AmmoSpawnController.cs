using System.Collections;
using UnityEngine;

public class AmmoSpawnController : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private GameObject ammoPrefab;

	[Header("Variables")]
	[SerializeField]
	private int spawnAmmoProbability;

	[SerializeField]
	private int fiveSecProbability;

	[SerializeField]
	private int sevenSecProbability;

	[SerializeField]
	private int ammoSpawnTime;

	private int spawnAmmoProbabilityFlag;

	private void Start()
	{
		spawnAmmoProbabilityFlag = spawnAmmoProbability;
		StartCoroutine(SpawnAmmo());
	}

	private void Update()
	{
		if (GameManager.sharedInstance.ammoUsedTime > 5f && GameManager.sharedInstance.ammoUsedTime < 7f)
		{
			spawnAmmoProbability = fiveSecProbability;
		}
		else if (GameManager.sharedInstance.ammoUsedTime > 7f)
		{
			spawnAmmoProbability = sevenSecProbability;
		}
		else
		{
			spawnAmmoProbability = spawnAmmoProbabilityFlag;
		}
	}

	private IEnumerator SpawnAmmo()
	{
		yield return new WaitForSeconds(ammoSpawnTime);
		while (GameManager.sharedInstance.currentGameState == gameState.inGame)
		{
			if (CalcProbability.CalculateProbability(spawnAmmoProbability))
			{
				Object.Instantiate(ammoPrefab);
			}
			yield return new WaitForSeconds(ammoSpawnTime);
		}
	}
}
