using UnityEngine;

public class LampManager : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private GameObject lightSprite;

	[Header("Dependencies")]
	[SerializeField]
	private GameObject lightCollider;

	[Header("Variables")]
	[SerializeField]
	private float ammoUsedTime;

	private float ammoTimeLimit;

	private void Awake()
	{
		ammoTimeLimit = GameManager.sharedInstance.ammoTimeLimit;
	}

	private void Update()
	{
		ammoUsedTime = GameManager.sharedInstance.ammoUsedTime;
		if (ammoUsedTime < ammoTimeLimit)
		{
			ammoUsedTime += Time.deltaTime;
			GameManager.sharedInstance.ammoUsedTime = ammoUsedTime;
			lightSprite.SetActive(value: true);
			lightCollider.SetActive(value: true);
		}
		else
		{
			lightSprite.SetActive(value: false);
			lightCollider.SetActive(value: false);
		}
	}
}
