using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputFieldMainScale : MonoBehaviour {

	public InputField IF20;
	public InputField IF21;
	public InputField IF22;
	public InputField IF23;
	public InputField IF24;
	public InputField IF25;
	public InputField IF26;
	public InputField IF27;
	public InputField IF28;
	public InputField IF29;
	public InputField IF30;
	public InputField IF31;

	public void ChangeScale()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

        if (IF20.text != "")
        {
			camera.yMin = System.Convert.ToInt32(IF20.text);
        }

		if (IF21.text != "")
		{
			camera.xMin = System.Convert.ToInt32(IF21.text);
		}

		if (IF22.text != "")
		{
			camera.frameWidth = System.Convert.ToSingle(IF22.text);
		}

		if (IF23.text != "")
		{
			camera.webWidth = System.Convert.ToSingle(IF23.text);
		}

		if (IF24.text != "")
		{
			camera.k = System.Convert.ToInt32(IF24.text);
		}

		if (IF25.text != "")
		{
			camera.jtSize = System.Convert.ToInt32(IF25.text);
		}

		if (IF26.text != "")
		{
			camera.yMax = System.Convert.ToInt32(IF26.text);
		}

		if (IF27.text != "")
		{
			camera.xMax = System.Convert.ToInt32(IF27.text);
		}

		if (IF28.text != "")
		{
			camera.axisWidth = System.Convert.ToSingle(IF28.text);
		}

		if (IF29.text != "")
		{
			camera.lineWidth = System.Convert.ToSingle(IF29.text);
		}

		if (IF30.text != "")
		{
			camera.kw = System.Convert.ToInt32(IF30.text);
		}

		if (IF31.text != "")
		{
			camera.dSize = System.Convert.ToInt32(IF31.text);
		}
    }
}
