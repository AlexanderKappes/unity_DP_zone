using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ScriptCameraOption : MonoBehaviour {

	public string tg1name;
	public ToggleGroup group1;
	public int tg1number;

	public void GetActiveToggle1(ToggleGroup group1)
	{
		// get first active toggle (and actually there should be only one in a group)
		foreach (var item in group1.ActiveToggles()) 
		{
			Debug.Log(item.name);
			tg1name = item.name; 
			break;
		}
		switch (tg1name)
		{
			case "ToggleCircle1":
				tg1number = 1;
				break;
			case "ToggleEllipse1":
				tg1number = 2;
				break;
			case "TogglePentagon1":
				tg1number = 3;
				break;
			case "ToggleQuadrilateral1":
				tg1number = 4;
				break;
			case "ToggleTriangle1":
				tg1number = 5;
				break;
		}
		PlayerPrefs.SetInt("tg1Number", tg1number);
		PlayerPrefs.Save();
	}

	public void ClickContinue1Button()
	{
		SceneManager.LoadScene("Optionscene1");
	}
	public void ClickBack1Button()
	{
		SceneManager.LoadScene("FirstScene");
	}
}
