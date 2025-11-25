using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScriptCameraOption2 : MonoBehaviour {

	public string tg3name;
	public ToggleGroup group3;
	public int tg3number;

	public void GetActiveToggle3(ToggleGroup group3)
	{
		// get first active toggle (and actually there should be only one in a group)
		foreach (var item in group3.ActiveToggles()) 
		{
			Debug.Log(item.name);
			tg3name = item.name; 
			break;
		}
		switch (tg3name)
		{
		case "ToggleCircle3":
			tg3number = 11;
			break;
		case "ToggleEllipse3":
			tg3number = 12;
			break;
		case "TogglePentagon3":
			tg3number = 13;
			break;
		case "ToggleQuadrilateral3":
			tg3number = 14;
			break;
		case "ToggleTriangle3":
			tg3number = 15;
			break;
		}
		PlayerPrefs.SetInt("tg3Number", tg3number);
		PlayerPrefs.Save();
	}
	public void ClickContinue3Button()
	{
		SceneManager.LoadScene("FirstScene");
	}
	public void ClickBack3Button()
	{
		SceneManager.LoadScene("Optionscene1");
	}
}
