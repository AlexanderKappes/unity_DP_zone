using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain9 : MonoBehaviour {

	public InputField IF9;
	public float weight2;
	public int i9;

	public void ChangeScaleOnEndEdit9()
	{
		if (IF9.text != "")
		{
			weight2 = System.Convert.ToSingle(IF9.text);
			i9 = 1;
			PlayerPrefs.SetFloat("Weight2", weight2);

		}
		else
			i9 = 0;
		PlayerPrefs.SetInt("i9", i9);
		PlayerPrefs.Save();
	}
}
