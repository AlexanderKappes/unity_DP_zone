using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain4 : MonoBehaviour {

	public float y2InDuring;
	public InputField IF22inDuring;
	public bool y2if;

	public void ChangeCoordinateOnEndEdit22()
	{
		if (IF22inDuring.text != "")
		{
			y2InDuring = System.Convert.ToSingle(IF22inDuring.text);
			PlayerPrefs.SetFloat("Y2inDuring", y2InDuring);
			PlayerPrefs.Save();
			y2if = true;
		}
		else
			y2if = false;
	}
}
