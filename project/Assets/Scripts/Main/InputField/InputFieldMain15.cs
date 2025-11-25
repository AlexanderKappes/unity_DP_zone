using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain15 : MonoBehaviour {

	public InputField IF15;
	public float alpha3;
	public int i15;

	public void  ChangeAngleOnEndEdit15()
	{
		if (IF15.text != "")
		{
			alpha3 = System.Convert.ToSingle(IF15.text);
			i15 = 1;
			PlayerPrefs.SetFloat("Alpha3", alpha3);

		}
		else
			i15 = 0;
		PlayerPrefs.SetInt("i15", i15);
		PlayerPrefs.Save();
	}
}
