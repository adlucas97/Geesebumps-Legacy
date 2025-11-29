using UnityEngine;
using UnityEngine.UI;

public class HS_Heart : MonoBehaviour
{
	[SerializeField]
	private Image MedalImage;

	[SerializeField]
	private int highScore = GameManager.sharedInstance.highScore;

	[SerializeField]
	private int points = GameManager.sharedInstance.points;

	private void Start()
	{
		MedalImage = GetComponent<Image>();
	}

	private void Update()
	{
		NewHighScore();
	}

	private void NewHighScore()
	{
		if (points > highScore)
		{
			MedalImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		if (points <= highScore)
		{
			MedalImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
		}
	}
}
