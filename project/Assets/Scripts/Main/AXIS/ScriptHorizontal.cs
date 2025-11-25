using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptHorizontal : MonoBehaviour {

	public LineRenderer horizontal;
	public int k;
	public float size;
	public int yMax;
	public int yMin;
	float axisWidth;

	void Start () {
	}

	void Update () {
		if (k != 0) {
			GetSavedComponent ();
			horizontal.endWidth = axisWidth;
			horizontal.startWidth = axisWidth;

			int amount = ((yMax - yMin)/ k)*4+ 1;

			horizontal.numPositions = amount;

			int j = amount;
			for (int i = yMin; i < yMax; i = i + k) {
				Vector3 center = new Vector3 (0, i, -1);
				Vector3 left = new Vector3 (-size, i, -1);
				Vector3 right = new Vector3 (size, i, -1);
				Vector3 top = new Vector3 (0, i + k, -1);
				horizontal.SetPosition (j - amount, center);
				j++;
				horizontal.SetPosition (j - amount, left );
				j++;
				horizontal.SetPosition (j - amount, right);
				j++;
				horizontal.SetPosition (j - amount, center);
				j++;
				horizontal.SetPosition (j - amount, top);
			}
		}
	}
	public void GetSavedComponent (){
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		size = camera.dSize;
		k = camera.k;
		yMax = camera.yMax;
		yMin = camera.yMin;
		axisWidth = camera.axisWidth;
	}
}
