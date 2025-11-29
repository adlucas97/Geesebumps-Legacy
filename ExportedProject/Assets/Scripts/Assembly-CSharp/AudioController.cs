using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
	public static AudioController sharedInstance;

	[Header("Audio Source Dependencies")]
	[SerializeField]
	private AudioSource musicAudioSource;

	[SerializeField]
	private AudioSource componentsAudioSource;

	[Header("Audio Canvas Dependencies")]
	[SerializeField]
	private Slider musicVolumeSlider;

	[SerializeField]
	private Slider componentsVolumeSlider;

	[SerializeField]
	private GameObject configCanvas;

	[SerializeField]
	private Button backButton;

	[SerializeField]
	public GameObject generalMenu;

	private const string MUSIC_VOLUME_VALUE = "MusicVolumeValue";

	private const string COMPONENTS_VOLUME_VALUE = "ComponentsVolumeValue";

	private void Awake()
	{
		if (sharedInstance == null)
		{
			sharedInstance = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
		if (PlayerPrefs.HasKey("MusicVolumeValue"))
		{
			musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolumeValue", 0f);
		}
		if (PlayerPrefs.HasKey("MusicVolumeValue"))
		{
			componentsVolumeSlider.value = PlayerPrefs.GetFloat("ComponentsVolumeValue", 0f);
		}
	}

	private void Update()
	{
		musicAudioSource.volume = musicVolumeSlider.value;
		if (componentsAudioSource != null)
		{
			componentsAudioSource.volume = componentsVolumeSlider.value * 0.8f;
		}
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		musicAudioSource = GameObject.FindGameObjectWithTag("Music Audio Source").GetComponent<AudioSource>();
		componentsAudioSource = GameObject.FindGameObjectWithTag("Audio Components").GetComponent<AudioSource>();
	}

	public void ConfigCanvas(bool activate)
	{
		configCanvas.SetActive(activate);
		generalMenu.SetActive(!activate);
		PlayerPrefs.SetFloat("MusicVolumeValue", musicVolumeSlider.value * 0.8f);
		PlayerPrefs.SetFloat("ComponentsVolumeValue", componentsVolumeSlider.value);
	}

	public void PlaySoundEffects()
	{
		componentsAudioSource.Play();
	}
}
