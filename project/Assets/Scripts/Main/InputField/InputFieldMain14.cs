using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain14 : MonoBehaviour {

	public InputField IF14;
	public float alpha2;
	public int i14;

	public void  ChangeAngleOnEndEdit14()
	{
		if (IF14.text != "")
		{
			alpha2 = System.Convert.ToSingle(IF14.text);
			i14 = 1;
			PlayerPrefs.SetFloat("Alpha2", alpha2);

		}
		else
			i14 = 0;
		PlayerPrefs.SetInt("i14", i14);
		PlayerPrefs.Save();
	}
}
