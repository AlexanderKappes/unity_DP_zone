using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption22 : MonoBehaviour {

	public float y2;
	public InputField IF22;

	public void ClickApply2Button2()
	{
		y2 = System.Convert.ToSingle(IF22.text);
		PlayerPrefs.SetFloat("Y2", y2) ;
		PlayerPrefs.Save();
		Debug.Log(y2);
	}
}

