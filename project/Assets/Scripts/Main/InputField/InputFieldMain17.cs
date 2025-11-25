using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain17 : MonoBehaviour {

	public InputField IF17;
	public int i17;
	public float tgMainNumber2;

	void Awake()
	{
		tgMainNumber2 = 1.25f;
		PlayerPrefs.SetFloat("inputFieldKch2", tgMainNumber2);
	}

	void Update () {
		if (IF17.text != "")
		{
			i17 = 1;
		}
		else
			i17 = 0;
		PlayerPrefs.SetInt("i17", i17);
		PlayerPrefs.Save();
	}

	public void  ChangeScaleOnEndEdit17()
	{
		if (IF17.text != "")
		{
			tgMainNumber2 = System.Convert.ToSingle(IF17.text);
			i17 = 1;
			PlayerPrefs.SetFloat("inputFieldKch2", tgMainNumber2);

		}
		else
			i17 = 0;
		PlayerPrefs.SetInt("i17", i17);
		PlayerPrefs.Save();
	}
}
