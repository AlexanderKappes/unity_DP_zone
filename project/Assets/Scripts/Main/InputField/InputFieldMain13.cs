using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain13 : MonoBehaviour {

	public InputField IF13;
	public float alpha1;
	public int i13;

	public void ChangeAngleOnEndEdit13()
	{
		if (IF13.text != "")
		{
			alpha1 = System.Convert.ToSingle(IF13.text);
			i13 = 1;
			PlayerPrefs.SetFloat("Alpha1", alpha1);

		}
		else
			i13 = 0;
		PlayerPrefs.SetInt("i13", i13);
		PlayerPrefs.Save();
	}
}
