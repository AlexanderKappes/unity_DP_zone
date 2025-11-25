using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption32 : MonoBehaviour {

	public float y3;
	public InputField IF32;

	public void ClickApply3Button2()
	{
		y3 = System.Convert.ToSingle(IF32.text);
		PlayerPrefs.SetFloat("Y3", y3);
		PlayerPrefs.Save();
		Debug.Log(y3);
	}
}
