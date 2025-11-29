using UnityEngine;

public static class Vibration
{
	public static AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");

	public static AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

	public static AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", new object[1] { "vibrator" });

	public static void Vibrate(long milliSeconds = 250L)
	{
		if (IsAndroid())
		{
			vibrator.Call("vibrate", milliSeconds);
		}
		else
		{
			Handheld.Vibrate();
		}
	}

	public static void Cancel()
	{
		if (IsAndroid())
		{
			vibrator.Call("cancel");
		}
	}

	public static bool IsAndroid()
	{
		return true;
	}
}
