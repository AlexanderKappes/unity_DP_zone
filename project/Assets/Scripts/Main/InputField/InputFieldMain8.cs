using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain8 : MonoBehaviour {

	public InputField IF8;
	public float length1;
	public int i8;

	public void ChangeScaleOnEndEdit8()
	{
		if (IF8.text != "")
		{
			length1 = System.Convert.ToSingle(IF8.text);
			i8 = 1;
			PlayerPrefs.SetFloat("Length1", length1);

		}
		else
			i8 = 0;
		PlayerPrefs.SetInt("i8", i8);
		PlayerPrefs.Save();
	}
}
