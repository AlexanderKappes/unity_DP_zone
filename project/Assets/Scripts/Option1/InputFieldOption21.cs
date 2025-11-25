using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption21 : MonoBehaviour {

    public float x2;
    public InputField IF21;

    public void ClickApply2Button1()
    {
        x2 = System.Convert.ToSingle(IF21.text);
        PlayerPrefs.SetFloat("X2", x2);
        PlayerPrefs.Save();
        Debug.Log(x2);
    }
}
