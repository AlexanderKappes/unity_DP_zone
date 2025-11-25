using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain7 : MonoBehaviour {

	public InputField IF7;
	public float weight1;
	public int i7;

	public void ChangeScaleOnEndEdit7()
	{
		if (IF7.text != "")
		{
			weight1 = System.Convert.ToSingle(IF7.text);
			i7 = 1;
			PlayerPrefs.SetFloat("Weight1", weight1);

		}
		else
			i7 = 0;
		PlayerPrefs.SetInt("i7", i7);
		PlayerPrefs.Save();
	}
}
