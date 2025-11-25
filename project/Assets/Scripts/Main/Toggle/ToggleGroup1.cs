using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ToggleGroup1 : MonoBehaviour {

	public string tgMainName1;
	public ToggleGroup group1;
	public float tgMainNumber1;

	void Awake()
	{
		tgMainNumber1 = 1;
	}

	public void GetActiveToggleMain1(ToggleGroup group1)
	{
		// get first active toggle (and actually there should be only one in a group)
		foreach (var item in group1.ActiveToggles()) 
		{
			tgMainName1= item.name; 
			break;
		}
		switch (tgMainName1)
		{
		case "TG11":
			tgMainNumber1 = 1.7f;
			break;
		case "TG12":
			tgMainNumber1 = 1.5f;
			break;
		case "TG13":
			tgMainNumber1 = 1.2f;
			break;
		}
		PlayerPrefs.SetFloat("tgMainNumber1", tgMainNumber1);
		PlayerPrefs.Save();
	}
}
