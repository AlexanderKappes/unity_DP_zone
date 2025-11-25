using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain5 : MonoBehaviour {

	public float x3InDuring;
	public InputField IF31inDuring;
	public bool x3if;

	public void ChangeCoordinateOnEndEdit31()
	{
		if (IF31inDuring.text != "")
		{
			x3InDuring = System.Convert.ToSingle(IF31inDuring.text);
			PlayerPrefs.SetFloat("X3inDuring", x3InDuring);
			PlayerPrefs.Save();
			x3if = true;
		}
		else
			x3if = false;
	}
}
