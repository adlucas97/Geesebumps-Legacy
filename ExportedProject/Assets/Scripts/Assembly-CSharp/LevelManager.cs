using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
	public static LevelManager Instance;

	[SerializeField]
	private GameObject loaderCanvas;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	public async void LoadScene(string sceneName)
	{
		AsyncOperation scene = SceneManager.LoadSceneAsync(sceneName);
		scene.allowSceneActivation = false;
		loaderCanvas.SetActive(value: true);
		do
		{
			await Task.Delay(100);
		}
		while (scene.progress < 0.9f);
		scene.allowSceneActivation = true;
		loaderCanvas.SetActive(value: false);
	}
}
