using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ToggleGroup2 : MonoBehaviour {

	public string tgMainName2;
	public ToggleGroup group3;
	public float tgMainNumber2;

	void Awake()
	{
		tgMainNumber2 = 1;
	}

	public void GetActiveToggleMain2(ToggleGroup group2)
	{
		foreach (var item in group2.ActiveToggles()) 
		{
			tgMainName2= item.name; 
			break;
		}
		switch (tgMainName2)
		{
		case "TG21":
			tgMainNumber2 = 1.7f;
			break;
		case "TG22":
			tgMainNumber2 = 1.5f;
			break;
		case "TG23":
			tgMainNumber2 = 1.2f;
			break;
		}
		PlayerPrefs.SetFloat("tgMainNumber2", tgMainNumber2);
		PlayerPrefs.Save();
	}
}
