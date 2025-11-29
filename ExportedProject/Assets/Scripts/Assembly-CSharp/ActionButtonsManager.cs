using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ActionButtonsManager : MonoBehaviour
{
	[Header("Images")]
	[SerializeField]
	private GameObject attackButtonImage;

	[SerializeField]
	private GameObject jumpButtonImage;

	[Header("Buttons")]
	[SerializeField]
	private GameObject attackButton;

	[SerializeField]
	private GameObject jumpButton;

	[Header("Positions")]
	[SerializeField]
	private List<Vector3> jumpPositions;

	[SerializeField]
	private List<Vector3> attackPositions;

	[Header("UI Dependencies")]
	[SerializeField]
	private GameObject savedText;

	[Range(0f, 3f)]
	private int positionsIndex;

	public static ActionButtonsManager sharedInstance;

	private const string POSITION_VECTOR_INDEX = "PositionVectorIndex";

	private void Awake()
	{
		if (sharedInstance == null)
		{
			sharedInstance = this;
		}
		if (PlayerPrefs.HasKey("PositionVectorIndex"))
		{
			positionsIndex = PlayerPrefs.GetInt("PositionVectorIndex", 0);
			SetButtonsImagesPosition(positionsIndex);
		}
		else
		{
			positionsIndex = 0;
		}
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "GameScene")
		{
			attackButton = GameObject.FindGameObjectWithTag("AttackButton");
			jumpButton = GameObject.FindGameObjectWithTag("JumpButton");
			SetGameButtonsPosition();
		}
	}

	private void SetButtonsImagesPosition(int configNumber)
	{
		jumpButtonImage.GetComponent<RectTransform>().localPosition = jumpPositions[configNumber] + new Vector3(50f, -50f, 0f);
		attackButtonImage.GetComponent<RectTransform>().localPosition = attackPositions[configNumber] + new Vector3(50f, -50f, 0f);
	}

	public void ChangePositionsIndex()
	{
		if (positionsIndex == 2)
		{
			positionsIndex = 0;
		}
		else
		{
			positionsIndex++;
		}
		SetButtonsImagesPosition(positionsIndex);
	}

	public void SaveGameButtonIndex()
	{
		PlayerPrefs.SetInt("PositionVectorIndex", positionsIndex);
		if (SceneManager.GetActiveScene().name == "GameScene")
		{
			SetGameButtonsPosition();
		}
		StartCoroutine(ShowSavedText());
	}

	private void SetGameButtonsPosition()
	{
		attackButton.GetComponent<RectTransform>().localPosition = attackPositions[positionsIndex] + new Vector3(50f, -50f, 0f);
		jumpButton.GetComponent<RectTransform>().localPosition = jumpPositions[positionsIndex] + new Vector3(50f, -50f, 0f);
	}

	public void SetPositionIndex()
	{
		if (PlayerPrefs.HasKey("PositionVectorIndex"))
		{
			positionsIndex = PlayerPrefs.GetInt("PositionVectorIndex", 0);
		}
		else
		{
			positionsIndex = 0;
		}
		SetButtonsImagesPosition(positionsIndex);
	}

	private IEnumerator ShowSavedText()
	{
		savedText.SetActive(value: true);
		yield return new WaitForSecondsRealtime(1.5f);
		savedText.SetActive(value: false);
	}
}
