using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain2 : MonoBehaviour {

	public float y1InDuring;
	public InputField IF12inDuring;
	public bool y1if;

	public void ChangeCoordinateOnEndEdit12()
	{
        if (IF12inDuring.text != "")
        {
            y1InDuring = System.Convert.ToSingle(IF12inDuring.text);
			PlayerPrefs.SetFloat("Y1inDuring", y1InDuring) ;
			PlayerPrefs.Save();
			Debug.Log(y1InDuring);
			y1if = true;
		}
		else
			y1if = false;
	}
}
