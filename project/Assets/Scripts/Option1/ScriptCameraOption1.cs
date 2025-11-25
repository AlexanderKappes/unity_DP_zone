using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScriptCameraOption1 : MonoBehaviour {

	public string tg2name;
	public ToggleGroup group2;
	public int tg2number;

	public void GetActiveToggle2(ToggleGroup group2)
	{
		// get first active toggle (and actually there should be only one in a group)
		foreach (var item in group2.ActiveToggles()) 
		{
			Debug.Log(item.name);
			tg2name = item.name; 
			break;
		}
		switch (tg2name)
		{
		case "ToggleCircle2":
			tg2number = 6;
			break;
		case "ToggleEllipse2":
			tg2number = 7;
			break;
		case "TogglePentagon2":
			tg2number = 8;
			break;
		case "ToggleQuadrilateral2":
			tg2number = 9;
			break;
		case "ToggleTriangle2":
			tg2number = 10;
			break;
		}
		PlayerPrefs.SetInt("tg2Number", tg2number);
		PlayerPrefs.Save();
	}

	public void ClickContinue2Button()
	{
		SceneManager.LoadScene("Optionscene2");
	}
	public void ClickBack2Button()
	{
		SceneManager.LoadScene("Optionscene");
	}
}
