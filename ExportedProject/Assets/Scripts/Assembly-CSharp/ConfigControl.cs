using UnityEngine;

public class ConfigControl : MonoBehaviour
{
	public void ConfigButton()
	{
		AudioController.sharedInstance.ConfigCanvas(activate: true);
	}
}
