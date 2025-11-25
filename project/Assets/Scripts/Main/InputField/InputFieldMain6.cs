using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain6 : MonoBehaviour {

	public float y3InDuring;
	public InputField IF32inDuring;
	public bool y3if;

	public void ChangeCoordinateOnEndEdit32()
	{
		if (IF32inDuring.text != "")
		{
			y3InDuring = System.Convert.ToSingle(IF32inDuring.text);
			PlayerPrefs.SetFloat("Y3inDuring", y3InDuring);
			PlayerPrefs.Save();
			y3if = true;
		}
		else
			y3if = false;
	}
}
