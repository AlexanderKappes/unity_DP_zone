using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption33 : MonoBehaviour {

	public float k3;
	public InputField IF33;

	public void ClickApply3Button3()
	{
		k3 = System.Convert.ToSingle(IF33.text);
		PlayerPrefs.SetFloat("K3", k3);
		PlayerPrefs.Save();
		Debug.Log(k3);
	}
}
