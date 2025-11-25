using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain18: MonoBehaviour {

	public InputField IF18;
	public int i18;
	public float tgMainNumber3;

	void Awake()
	{
		tgMainNumber3 = 1.1f;
		PlayerPrefs.SetFloat("inputFieldKch3", tgMainNumber3);
	}

	void Update () {
		if (IF18.text != "")
		{
			i18 = 1;
		}
		else
			i18 = 0;
		PlayerPrefs.SetInt("i18", i18);
		PlayerPrefs.Save();
	}

	public void  ChangeScaleOnEndEdit18()
	{
		if (IF18.text != "")
		{
			tgMainNumber3 = System.Convert.ToSingle(IF18.text);
			i18 = 1;
			PlayerPrefs.SetFloat("inputFieldKch3", tgMainNumber3);

		}
		else
			i18 = 0;
		PlayerPrefs.SetInt("i18", i18);
		PlayerPrefs.Save();
	}
}
