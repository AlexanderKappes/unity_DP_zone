using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain10 : MonoBehaviour {

	public InputField IF10;
	public float length2;
	public int i10;

	public void ChangeScaleOnEndEdit10()
	{
		if (IF10.text != "")
		{
			length2 = System.Convert.ToSingle(IF10.text);
			i10 = 1;
			PlayerPrefs.SetFloat("Length2", length2);

		}
		else
			i10 = 0;
		PlayerPrefs.SetInt("i10", i10);
		PlayerPrefs.Save();
	}
}
