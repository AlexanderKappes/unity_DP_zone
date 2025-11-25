using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain16 : MonoBehaviour {

	public InputField IF16;
	public int i16;
	public float tgMainNumber1;

	void Awake()
	{
		tgMainNumber1 = 1.25f;
		PlayerPrefs.SetFloat("inputFieldKch1", tgMainNumber1);
	}

	void Update () {
		if (IF16.text != "")
		{
			i16 = 1;
		}
		else
			i16 = 0;
		PlayerPrefs.SetInt("i16", i16);
		PlayerPrefs.Save();
	}

	public void  ChangeScaleOnEndEdit16()
	{
		if (IF16.text != "")
		{
			tgMainNumber1 = System.Convert.ToSingle(IF16.text);
			i16 = 1;
			PlayerPrefs.SetFloat("inputFieldKch1", tgMainNumber1);

		}
		else
			i16 = 0;
		PlayerPrefs.SetInt("i16", i16);
		PlayerPrefs.Save();
	}
}
