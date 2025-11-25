using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldOption2 : MonoBehaviour {

    public float y1;
    public InputField IF2;

    public void ClickApply1Button2()
    {
        y1 = System.Convert.ToSingle(IF2.text);
        PlayerPrefs.SetFloat("Y1", y1);
        PlayerPrefs.Save();
        float Y1save = PlayerPrefs.GetFloat("Y1");
        Debug.Log("Y1="+Y1save);
    }
}
