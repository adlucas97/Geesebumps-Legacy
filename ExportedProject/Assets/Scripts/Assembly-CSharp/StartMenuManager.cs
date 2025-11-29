using UnityEngine;
using UnityEngine.UI;

public class StartMenuManager : MonoBehaviour
{
	[Header("Canvas Dependencies")]
	[SerializeField]
	private GameObject menuCanvas;

	[SerializeField]
	private GameObject alphaMessage;

	[SerializeField]
	private GameObject continueButton;

	[SerializeField]
	private Toggle messageToggle;

	[SerializeField]
	private Text highScoreText;

	[SerializeField]
	private Text totalPointsText;

	private const string MESSAGE_SHOWN = "MessageShown";

	private const string HIGHSCORE = "highScore";

	private const string TOTAL_POINTS = "totalPoints";

	private void Awake()
	{
		Time.timeScale = 1f;
		if (PlayerPrefs.HasKey("MessageShown"))
		{
			alphaMessage.SetActive(value: false);
			menuCanvas.SetActive(value: true);
		}
		else
		{
			alphaMessage.SetActive(value: true);
			menuCanvas.SetActive(value: false);
		}
	}

	private void Start()
	{
		AudioController.sharedInstance.generalMenu = menuCanvas;
		if (PlayerPrefs.HasKey("highScore"))
		{
			highScoreText.text = PlayerPrefs.GetInt("highScore", 0).ToString();
		}
		else
		{
			highScoreText.text = " - ";
		}
		if (PlayerPrefs.HasKey("totalPoints"))
		{
			totalPointsText.text = PlayerPrefs.GetInt("totalPoints", 0).ToString();
		}
		else
		{
			totalPointsText.text = " - ";
		}
	}

	public void StartGame()
	{
		LevelManager.Instance.LoadScene("GameScene");
	}

	public void ExitGame()
	{
		Application.Quit();
	}

	public void ShowMainMenu()
	{
		if (messageToggle.isOn)
		{
			PlayerPrefs.SetString("MessageShown", "MessageShown");
		}
		alphaMessage.SetActive(value: false);
		menuCanvas.SetActive(value: true);
	}
}
