using UnityEngine;
using UnityEngine.UI;

public class Oil_Level : MonoBehaviour
{
	[SerializeField]
	private Image oilLevel;

	private void Start()
	{
		oilLevel = GetComponent<Image>();
	}

	private void Update()
	{
		OilLevel();
	}

	private void OilLevel()
	{
		float ammoTimeLimit = GameManager.sharedInstance.ammoTimeLimit;
		float ammoUsedTime = GameManager.sharedInstance.ammoUsedTime;
		float num = 100f - ammoUsedTime * 100f / ammoTimeLimit;
		oilLevel.fillAmount = num / 100f;
	}
}
