using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ToggleGroup3 : MonoBehaviour {

	public string tgMainName3;
	public ToggleGroup group3;
	public float tgMainNumber3;

	void Awake()
	{
		tgMainNumber3 = 1;
	}

	public void GetActiveToggleMain3(ToggleGroup group3)
	{
		// get first active toggle (and actually there should be only one in a group)
		foreach (var item in group3.ActiveToggles()) 
		{
			tgMainName3 = item.name; 
			break;
		}
		switch (tgMainName3)
		{
		case "TG31":
			tgMainNumber3 = 1.7f;
			break;
		case "TG32":
			tgMainNumber3 = 1.5f;
			break;
		case "TG33":
			tgMainNumber3 = 1.2f;
			break;
		}
		PlayerPrefs.SetFloat("tgMainNumber3", tgMainNumber3);
		PlayerPrefs.Save();
	}
}
