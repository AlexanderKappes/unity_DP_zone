using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ToggleGroup4 : MonoBehaviour {

	public string tgMainName4;
	public ToggleGroup group4;
	public int tgMainNumber4;

	public void GetActiveToggleMain4(ToggleGroup group4)
	{

		foreach (var item in group4.ActiveToggles()) 
		{
			tgMainName4 = item.name; 
			break;
		}
		switch (tgMainName4)
		{
		case "TG41":
			tgMainNumber4 = 1;
			break;
		case "TG42":
			tgMainNumber4 = 2;
			break;
		case "TG43":
			tgMainNumber4 = 3;
			break;
		case "TG44":
			tgMainNumber4 = 4;
			break;
		}
		PlayerPrefs.SetInt("tgMainNumber4", tgMainNumber4);
		PlayerPrefs.Save();
	}
}
