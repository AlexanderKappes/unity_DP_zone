using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption31 : MonoBehaviour {

	public float x3;
	public InputField IF31;

	public void ClickApply3Button1()
	{
		x3 = System.Convert.ToSingle(IF31.text);
		PlayerPrefs.SetFloat("X3", x3);
		PlayerPrefs.Save();
		Debug.Log(x3);
	}
}
