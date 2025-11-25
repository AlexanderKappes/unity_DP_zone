using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain3 : MonoBehaviour {

	public float x2InDuring;
	public InputField IF21inDuring;
	public bool x2if;

	public void ChangeCoordinateOnEndEdit21()
	{
		if (IF21inDuring.text != "")
		{
			x2InDuring = System.Convert.ToSingle(IF21inDuring.text);
			PlayerPrefs.SetFloat("X2inDuring", x2InDuring);
			PlayerPrefs.Save();
			x2if = true;
		}
		else
			x2if = false;
	}
}
