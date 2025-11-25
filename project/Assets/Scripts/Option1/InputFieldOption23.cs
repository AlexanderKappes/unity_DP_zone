using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption23 : MonoBehaviour {

	public float k2;
	public InputField IF23;

	public void ClickApply2Button3()
	{
		k2 = System.Convert.ToSingle(IF23.text);
		PlayerPrefs.SetFloat("K2", k2);
		PlayerPrefs.Save();
		Debug.Log(k2);
	}
}
