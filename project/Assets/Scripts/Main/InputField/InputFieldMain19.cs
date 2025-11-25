using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain19 : MonoBehaviour {

	public InputField IF19;
	public int i19;
	public float tgMainNumber4;

	void Awake()
	{
		tgMainNumber4 = 1.1f;
		PlayerPrefs.SetFloat("inputFieldKch4", tgMainNumber4);
	}

	void Update () {
		if (IF19.text != "")
		{
			i19 = 1;
		}
		else
			i19 = 0;
		PlayerPrefs.SetInt("i19", i19);
		PlayerPrefs.Save();
	}

	public void  ChangeScaleOnEndEdit19()
	{
		if (IF19.text != "")
		{
			tgMainNumber4 = System.Convert.ToSingle(IF19.text);
			i19 = 1;
			PlayerPrefs.SetFloat("inputFieldKch4", tgMainNumber4);

		}
		else
			i19 = 0;
		PlayerPrefs.SetInt("i19", i19);
		PlayerPrefs.Save();
	}
}
