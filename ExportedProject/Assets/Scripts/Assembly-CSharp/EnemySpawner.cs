using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private GameObject enemyPrefab;

	[Header("Variables")]
	[SerializeField]
	private bool spawnEnemy;

	[SerializeField]
	private int initialSpawnTime;

	[SerializeField]
	private int limitSpawnTime;

	[SerializeField]
	private int level;

	private Vector3 spawnpointPosition;

	private void Start()
	{
		StartCoroutine(SpawnEnemy());
	}

	private void Update()
	{
		level = GameManager.sharedInstance.level;
		if (level > 3 && level < 5)
		{
			limitSpawnTime = 5;
		}
		else if (level > 5 && level <= 8)
		{
			initialSpawnTime = 2;
			limitSpawnTime = 4;
		}
		else if (level > 8)
		{
			initialSpawnTime = 1;
			limitSpawnTime = 3;
		}
	}

	private IEnumerator SpawnEnemy()
	{
		yield return new WaitForSeconds(3f);
		while (spawnEnemy && GameManager.sharedInstance.currentGameState == gameState.inGame)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("SpawnPoint");
			spawnpointPosition = gameObject.transform.position;
			int num = Random.Range(initialSpawnTime, limitSpawnTime + 1);
			Object.Instantiate(enemyPrefab, spawnpointPosition, gameObject.transform.rotation);
			yield return new WaitForSeconds(num);
		}
	}
}
