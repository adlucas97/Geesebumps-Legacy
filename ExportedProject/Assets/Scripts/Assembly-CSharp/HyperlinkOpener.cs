using UnityEngine;

public class HyperlinkOpener : MonoBehaviour
{
	public void OpenLink(string link)
	{
		Application.OpenURL(link);
	}
}
