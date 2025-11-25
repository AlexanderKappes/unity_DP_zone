using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption1 : MonoBehaviour {

    public float x1;
    public InputField IF1;

    public void ClickApply1Button1()
    {
        x1 = System.Convert.ToSingle(IF1.text);
        PlayerPrefs.SetFloat("X1", x1) ;
        PlayerPrefs.Save();
        float X1save = PlayerPrefs.GetFloat("X1");
        Debug.Log("X1="+X1save);
    }
}

