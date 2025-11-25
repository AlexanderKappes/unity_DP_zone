using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptVerticalWeb : MonoBehaviour {

	public LineRenderer vertical;
	public int k;
	public int xMax;
	public int xMin;
	public int yMax;
	public int yMin;
	float webWidth;

	void Start () {
	}

	void Update () {
		if (k != 0) {
			GetSavedComponent ();
			int amount = ((xMax - xMin) / (2*k))*4+ 1; 

			vertical.numPositions = amount;
			vertical.endWidth = webWidth;
			vertical.startWidth = webWidth;

			int j = amount;
			for (int i = xMin; i < xMax; i = i + 2*k) {
				Vector3 dot0 = new Vector3 (i, yMax, -0.5f);
				Vector3 dot1 = new Vector3 (i, yMin, -0.5f);
				Vector3 dot2 = new Vector3 (i+ k , yMin, -0.5f);
				Vector3 dot3 = new Vector3 (i + k, yMax, -0.5f);
				Vector3 dot4 = new Vector3 (i + 2*k, yMax, -0.5f);
				vertical.SetPosition (j - amount, dot0);
				j++;
				vertical.SetPosition (j - amount, dot1);
				j++;
				vertical.SetPosition (j - amount, dot2);
				j++;
				vertical.SetPosition (j - amount, dot3);
				j++;
				vertical.SetPosition (j - amount, dot4);
			}
		}
	}
	public void GetSavedComponent (){
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		k = camera.kw;
		xMax = camera.xMax;
		xMin = camera.xMin;
		yMax = camera.yMax;
		yMin = camera.yMin;
		webWidth = camera.webWidth;
	}
}
