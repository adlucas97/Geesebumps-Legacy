using System.Collections.Generic;
using UnityEngine;

public class CalcProbability : MonoBehaviour
{
	public static bool CalculateProbability(int probability)
	{
		List<int> list = new List<int>();
		int minInclusive = 1;
		int maxExclusive = 101;
		while (list.Count < probability)
		{
			int item = Random.Range(minInclusive, maxExclusive);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		int item2 = Random.Range(minInclusive, maxExclusive);
		if (list.Contains(item2))
		{
			return true;
		}
		return false;
	}
}
