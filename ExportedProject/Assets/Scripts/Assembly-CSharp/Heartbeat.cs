using UnityEngine;
using UnityEngine.UI;

public class Heartbeat : MonoBehaviour
{
	[SerializeField]
	private Image heartImage;

	[SerializeField]
	private Animator heartBeat;

	private void Start()
	{
		heartImage = GetComponent<Image>();
		heartBeat = GetComponent<Animator>();
	}

	public void Update()
	{
		HeartColor();
	}

	private void HeartColor()
	{
		int dieProbability = GameManager.sharedInstance.dieProbability;
		if (dieProbability >= 1 && dieProbability < 5)
		{
			heartImage.color = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.1f;
		}
		if (dieProbability >= 5 && dieProbability < 10)
		{
			heartBeat.speed = 0.125f;
		}
		if (dieProbability >= 10 && dieProbability < 15)
		{
			heartImage.color = new Color32(225, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.15f;
		}
		if (dieProbability >= 15 && dieProbability < 20)
		{
			heartBeat.speed = 0.175f;
		}
		if (dieProbability >= 20 && dieProbability < 25)
		{
			heartImage.color = new Color32(200, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.2f;
		}
		if (dieProbability >= 25 && dieProbability < 30)
		{
			heartBeat.speed = 0.225f;
		}
		if (dieProbability >= 30 && dieProbability < 35)
		{
			heartImage.color = new Color32(175, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.25f;
		}
		if (dieProbability >= 35 && dieProbability < 40)
		{
			heartBeat.speed = 0.275f;
		}
		if (dieProbability >= 40 && dieProbability < 45)
		{
			heartImage.color = new Color32(150, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.3f;
		}
		if (dieProbability >= 45 && dieProbability < 50)
		{
			heartBeat.speed = 0.325f;
		}
		if (dieProbability >= 50 && dieProbability < 55)
		{
			heartImage.color = new Color32(125, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.35f;
		}
		if (dieProbability >= 55 && dieProbability < 60)
		{
			heartBeat.speed = 0.375f;
		}
		if (dieProbability >= 60 && dieProbability < 65)
		{
			heartImage.color = new Color32(100, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.4f;
		}
		if (dieProbability >= 65 && dieProbability < 70)
		{
			heartBeat.speed = 0.425f;
		}
		if (dieProbability >= 70 && dieProbability < 75)
		{
			heartImage.color = new Color32(80, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.45f;
		}
		if (dieProbability >= 75 && dieProbability < 80)
		{
			heartBeat.speed = 0.475f;
		}
		if (dieProbability >= 80 && dieProbability < 85)
		{
			heartImage.color = new Color32(60, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.5f;
		}
		if (dieProbability >= 85 && dieProbability < 90)
		{
			heartBeat.speed = 0.525f;
		}
		if (dieProbability >= 90 && dieProbability < 95)
		{
			heartImage.color = new Color32(40, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.55f;
		}
		if (dieProbability >= 95 && dieProbability < 99)
		{
			heartBeat.speed = 0.575f;
		}
		if (dieProbability >= 99)
		{
			heartImage.color = new Color32(20, 0, 0, byte.MaxValue);
			heartBeat.speed = 0.6f;
		}
	}
}
