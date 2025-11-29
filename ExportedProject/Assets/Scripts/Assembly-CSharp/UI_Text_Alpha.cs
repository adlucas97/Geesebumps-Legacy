using UnityEngine;
using UnityEngine.UI;

public class UI_Text_Alpha : MonoBehaviour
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
		if (HeightValue > 4.2f)
		{
			Alphatext.color = new Color32(byte.MaxValue, 210, 210, 150);
		}
		else
		{
			Alphatext.color = new Color32(byte.MaxValue, 210, 210, byte.MaxValue);
		}
	}
}
