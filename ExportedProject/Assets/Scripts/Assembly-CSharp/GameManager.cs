using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
	public static GameManager sharedInstance;

	[Header("Scenes")]
	private const string GAME_SCENE = "GameScene";

	private const string START_SCENE = "StartScene";

	public gameState currentGameState;

	[Header("Canvas Dependencies")]
	[SerializeField]
	private GameObject buttonsCanvas;

	[SerializeField]
	private GameObject gameOverCanvas;

	[SerializeField]
	private GameObject pauseCanvas;

	[SerializeField]
	private GameObject Background;

	[SerializeField]
	private GameObject Background1;

	[SerializeField]
	private Text livesText;

	[SerializeField]
	private Text ammoAvailableText;

	[SerializeField]
	private Text levelText;

	[SerializeField]
	private Text pointsText;

	[SerializeField]
	private Text gameOverPoints;

	[SerializeField]
	private Text gameOverProbability;

	[SerializeField]
	private Text gameOverLevel;

	[SerializeField]
	private Text highScoreText;

	[SerializeField]
	private Text totalPointsText;

	[Header("Game Object Dependencies")]
	[SerializeField]
	private GameObject player;

	[SerializeField]
	private GameObject platformSpawner;

	[SerializeField]
	private GameObject componentsAudioController;

	[Header("Game Flow Variables")]
	[SerializeField]
	public float groundSpeed;

	[SerializeField]
	private float gameFlowSpeed;

	[SerializeField]
	private float gameFlowIncrement;

	[SerializeField]
	public int level;

	[SerializeField]
	public int totalLevels;

	[SerializeField]
	private float changeLevelTime;

	[Header("Ammo Variables")]
	[SerializeField]
	public float ammoUsedTime;

	[Header("Ammo Variables")]
	[SerializeField]
	public float ammoTimeLimit;

	[Header("Public Variables")]
	public int dieProbability;

	[Header("PlayerPrefs")]
	[SerializeField]
	public int points;

	[SerializeField]
	public int highScore;

	[SerializeField]
	private int totalPoints;

	[SerializeField]
	private Image MedalImage;

	private const string HIGHSCORE = "highScore";

	private const string TOTAL_POINTS = "totalPoints";

	private bool increaseGameSpeed = true;

	private gameState actualGameState;

	private void Awake()
	{
		if (sharedInstance == null)
		{
			sharedInstance = this;
		}
		SetGameState(gameState.inGame);
	}

	private void Start()
	{
		ammoUsedTime = 0f;
		level = 0;
		points = 0;
		dieProbability = 1;
		gameFlowSpeed = 1f;
		increaseGameSpeed = true;
		StartCoroutine(GameFlow());
		if (PlayerPrefs.HasKey("highScore"))
		{
			highScore = PlayerPrefs.GetInt("highScore", 0);
		}
		if (PlayerPrefs.HasKey("totalPoints"))
		{
			totalPoints = PlayerPrefs.GetInt("totalPoints", 0);
		}
	}

	private void Update()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			if (Input.GetKeyDown(KeyCode.Escape) && actualGameState == gameState.inGame)
			{
				SetGameState(gameState.pauseGame);
			}
			else if (Input.GetKeyDown(KeyCode.Escape) && (actualGameState == gameState.gameOver || actualGameState == gameState.pauseGame))
			{
				ExitGame();
			}
		}
		GetSetAmmoPercentage();
		SetPoints();
		SetDieProbability();
	}

	public void StartGame()
	{
		SetGameState(gameState.inGame);
	}

	public void GameOver()
	{
		SetGameState(gameState.gameOver);
	}

	public void PauseGame()
	{
		SetGameState(gameState.pauseGame);
	}

	public void ExitGame()
	{
		Application.Quit();
	}

	private void SetGameState(gameState newGameState)
	{
		actualGameState = newGameState;
		switch (newGameState)
		{
		case gameState.inGame:
			Time.timeScale = gameFlowSpeed;
			buttonsCanvas.SetActive(value: true);
			pauseCanvas.SetActive(value: false);
			break;
		case gameState.gameOver:
			buttonsCanvas.SetActive(value: false);
			gameOverCanvas.SetActive(value: true);
			increaseGameSpeed = false;
			if (PlayerPrefs.HasKey("highScore"))
			{
				if (points > highScore)
				{
					highScore = points;
					MedalImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				}
				PlayerPrefs.SetInt("highScore", highScore);
			}
			else
			{
				PlayerPrefs.SetInt("highScore", points);
				highScore = points;
				MedalImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
			totalPoints += points;
			highScoreText.text = highScore.ToString();
			totalPointsText.text = totalPoints.ToString();
			PlayerPrefs.SetInt("totalPoints", totalPoints);
			SetGameOverVariables();
			break;
		case gameState.pauseGame:
			player.GetComponentInChildren<PlayerManager>().HideLampAnimation();
			Time.timeScale = 0f;
			AudioController.sharedInstance.generalMenu = pauseCanvas;
			buttonsCanvas.SetActive(value: false);
			pauseCanvas.SetActive(value: true);
			break;
		}
		currentGameState = newGameState;
	}

	public void ChangeScene(string newScene)
	{
		LevelManager.Instance.LoadScene(newScene);
	}

	private IEnumerator GameFlow()
	{
		yield return new WaitForSeconds(5f);
		while (increaseGameSpeed)
		{
			if (level + 1 > totalLevels)
			{
				increaseGameSpeed = false;
				continue;
			}
			level++;
			if (level == 10)
			{
				platformSpawner.GetComponent<PlatformSpawner>().secondPlatformProbability += 10;
			}
			BackgroundLightningEffect();
			gameFlowSpeed = 1f + (float)level * (gameFlowIncrement / 100f);
			levelText.text = level.ToString();
			Time.timeScale = gameFlowSpeed;
			changeLevelTime = 12f * Mathf.Log(level, 5f) + 5f;
			yield return new WaitForSeconds(changeLevelTime * gameFlowSpeed);
		}
	}

	private void GetSetAmmoPercentage()
	{
		float num = 100f - ammoUsedTime * 100f / ammoTimeLimit;
		ammoAvailableText.text = (int)num + "%";
	}

	private void SetPoints()
	{
		pointsText.text = points.ToString();
	}

	private void SetDieProbability()
	{
		livesText.text = (90 + dieProbability).ToString();
	}

	private void SetGameOverVariables()
	{
		gameOverLevel.text = level.ToString();
		gameOverPoints.text = points.ToString();
		gameOverProbability.text = 90 + dieProbability + " BPM";
	}

	private void BackgroundLightningEffect()
	{
		Background.GetComponentInChildren<BackgroundEffects>().ChangeSkyBackgroundColor();
		Background1.GetComponentInChildren<BackgroundEffects>().ChangeSkyBackgroundColor();
		componentsAudioController.GetComponent<AudioComponentsController>().ThunderAudio();
	}

	public void AddPoints()
	{
		points++;
	}
}
