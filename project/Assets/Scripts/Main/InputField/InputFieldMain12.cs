using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain12 : MonoBehaviour {

	public InputField IF12;
	public float length3;
	public int i12;

	public void ChangeScaleOnEndEdit12()
	{
		if (IF12.text != "")
		{
			length3 = System.Convert.ToSingle(IF12.text);
			i12 = 1;
			PlayerPrefs.SetFloat("Length3", length3);

		}
		else
			i12 = 0;
		PlayerPrefs.SetInt("i12", i12);
		PlayerPrefs.Save();
	}
}
