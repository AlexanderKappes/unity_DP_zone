using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptVertical : MonoBehaviour {

	public LineRenderer vertical;
	public int k;
	public float size;
	public int xMax;
	public int xMin;
	float axisWidth;

	void Start () {
	}

	void Update () {
		if (k != 0) {
			GetSavedComponent ();
			vertical.endWidth = axisWidth;
			vertical.startWidth = axisWidth;

			int amount = ((xMax - xMin) / k)*4+ 1;

			vertical.numPositions = amount;

			int j = amount;
			for (int i = xMin; i < xMax; i = i + k) {
				Vector3 center = new Vector3 (i, 0, -1);
				Vector3 top = new Vector3 (i, size, -1);
				Vector3 bottom = new Vector3 (i, -size, -1);
				Vector3 right = new Vector3 (i + k, 0, -1);
				vertical.SetPosition (j - amount, center);
				j++;
				vertical.SetPosition (j - amount, top);
				j++;
				vertical.SetPosition (j - amount, bottom);
				j++;
				vertical.SetPosition (j - amount, center);
				j++;
				vertical.SetPosition (j - amount, right);
			}
		}
	}
	public void GetSavedComponent (){
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		size = camera.dSize;
		k = camera.k;
		xMax = camera.xMax;
		xMin = camera.xMin;
		axisWidth = camera.axisWidth;
	}
}
