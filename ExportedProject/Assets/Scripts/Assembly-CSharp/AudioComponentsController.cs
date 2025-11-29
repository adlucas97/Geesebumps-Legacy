using UnityEngine;

public class AudioComponentsController : MonoBehaviour
{
	[SerializeField]
	private AudioSource componentsAudioSource;

	[SerializeField]
	private AudioClip thunderClip;

	private void Start()
	{
		componentsAudioSource = GetComponent<AudioSource>();
	}

	public void ThunderAudio()
	{
		componentsAudioSource.PlayOneShot(thunderClip, componentsAudioSource.volume);
	}
}
