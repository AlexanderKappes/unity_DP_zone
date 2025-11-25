using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMain1 : MonoBehaviour {

	public float x1InDuring;
	public InputField IF11inDuring;
	public bool x1if;

	public void ChangeCoordinateOnEndEdit11()
	{
        if (IF11inDuring.text != "")
        {
            x1InDuring = System.Convert.ToSingle(IF11inDuring.text);
            PlayerPrefs.SetFloat("X1inDuring", x1InDuring);
            PlayerPrefs.Save();
            Debug.Log(x1InDuring);
            x1if = true;
        }
        else
            x1if = false;
    }
}
