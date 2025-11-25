using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain11 : MonoBehaviour {

	public InputField IF11;
	public float weight3;
	public int i11;

	public void ChangeScaleOnEndEdit11()
	{
		if (IF11.text != "")
		{
			weight3 = System.Convert.ToSingle(IF11.text);
			i11 = 1;
			PlayerPrefs.SetFloat("Weight3", weight3);

		}
		else
			i11 = 0;
		PlayerPrefs.SetInt("i11", i11);
		PlayerPrefs.Save();
	}
}
