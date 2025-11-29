using System.Collections;
using UnityEngine;

public class BackgroundEffects : MonoBehaviour
{
	[Header("Dependencies")]
	[SerializeField]
	private SpriteRenderer[] sprite;

	[Header("Time Parameters")]
	[SerializeField]
	private float lightningTime;

	[Header("Time Parameters")]
	[SerializeField]
	private float betweenLightningTime;

	[Header("Color Parameters")]
	[SerializeField]
	private Vector4 lightningColorParameters;

	[SerializeField]
	private Vector4 skyColor;

	private void Start()
	{
		sprite = GetComponentsInChildren<SpriteRenderer>();
	}

	public void ChangeSkyBackgroundColor()
	{
		StartCoroutine(SkyColor());
	}

	private IEnumerator SkyColor()
	{
		for (int i = 0; i < sprite.Length; i++)
		{
			sprite[i].color = lightningColorParameters / 255f;
		}
		yield return new WaitForSeconds(lightningTime);
		for (int j = 0; j < sprite.Length; j++)
		{
			sprite[j].color = skyColor / 255f;
		}
		yield return new WaitForSeconds(betweenLightningTime);
		for (int k = 0; k < sprite.Length; k++)
		{
			sprite[k].color = lightningColorParameters / 255f;
		}
		yield return new WaitForSeconds(lightningTime);
		for (int l = 0; l < sprite.Length; l++)
		{
			sprite[l].color = skyColor / 255f;
		}
	}
}
