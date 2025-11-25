using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptHorizontalWeb : MonoBehaviour {

	public LineRenderer horizontal;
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

			int amount = ((yMax - yMin) / (2*k))*4+ 1;

			horizontal.numPositions = amount;
			horizontal.endWidth = webWidth;
			horizontal.startWidth = webWidth;

			int j = amount;
			for (int i = yMin; i < yMax; i = i + 2*k) {
				Vector3 dot0 = new Vector3 (xMax, i, -0.5f);
				Vector3 dot1 = new Vector3 (xMin, i, -0.5f);
				Vector3 dot2 = new Vector3 ( xMin, i+ k, -0.5f);
				Vector3 dot3 = new Vector3 (xMax, i+ k, -0.5f);
				Vector3 dot4 = new Vector3 (xMax, i + 2*k, -0.5f);
				horizontal.SetPosition (j - amount, dot0);
				j++;
				horizontal.SetPosition (j - amount, dot1);
				j++;
				horizontal.SetPosition (j - amount, dot2);
				j++;
				horizontal.SetPosition (j - amount, dot3);
				j++;
				horizontal.SetPosition (j - amount, dot4);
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
