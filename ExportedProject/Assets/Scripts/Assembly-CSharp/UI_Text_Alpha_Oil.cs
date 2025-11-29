using UnityEngine;
using UnityEngine.UI;

public class UI_Text_Alpha_Oil : MonoBehaviour
{
	[SerializeField]
	private Text Alphatext;

	public PlayerController playercontrollervalue;

	[SerializeField]
	private float HeightValue;

	private void Start()
	{
		Alphatext = GetComponent<Text>();
		playercontrollervalue = Object.FindObjectOfType<PlayerController>();
	}

	private void Update()
	{
		UITextAlpha();
		HeightValue = playercontrollervalue.Position.y;
	}

	private void UITextAlpha()
	{
		if (HeightValue > 3.8f)
		{
			Alphatext.color = new Color32(byte.MaxValue, 246, 162, 150);
		}
		else
		{
			Alphatext.color = new Color32(byte.MaxValue, 246, 162, byte.MaxValue);
		}
	}
}
