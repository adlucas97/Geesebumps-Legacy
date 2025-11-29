using UnityEngine;
using UnityEngine.EventSystems;

public class Button_Hold_Manager : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[SerializeField]
	private GameObject GO_playerManager;

	public void OnPointerDown(PointerEventData eventData)
	{
		GO_playerManager.GetComponent<PlayerManager>().bl_buttonWasPressed = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		GO_playerManager.GetComponent<PlayerManager>().bl_buttonWasReleased = true;
	}
}
