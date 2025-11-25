using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptAxis : MonoBehaviour {

	public LineRenderer axisOfCoordinates;
	int yMax;
	int yMin;
	int xMax;
	int xMin;
	float axisWidth;
	float arrowSize;

	void Start () {
	}

	void Update () {
		axisOfCoordinates.numPositions = 12;
		axisOfCoordinates.endWidth = axisWidth;
		axisOfCoordinates.startWidth = axisWidth;
		GetSavedComponent ();

		arrowSize = (xMax + yMax) / 50;

		Vector3 yBegin = new Vector3 (0, yMin,-1);
		Vector3 yEnd = new Vector3 (0,yMax,-1);
		Vector3 yArrowLeft = new Vector3 (-10, yMax - arrowSize,-1);
		Vector3 yArrowRight = new Vector3 (10, yMax - arrowSize,-1);
		Vector3 xArrowTop = new Vector3 (xMax - arrowSize, 10,-1);
		Vector3 xArrowBottom = new Vector3 (xMax - arrowSize, -10,-1);
		Vector3 center = new Vector3 (0, 0,-1);
		Vector3 xBegin = new Vector3 (xMin, 0,-1);
		Vector3 xEnd = new Vector3 (xMax,0,-1);

		axisOfCoordinates.SetPosition (0, yBegin);
		axisOfCoordinates.SetPosition (1, yEnd);
		axisOfCoordinates.SetPosition (2, yArrowLeft);
		axisOfCoordinates.SetPosition (3, yEnd);
		axisOfCoordinates.SetPosition (4, yArrowRight);
		axisOfCoordinates.SetPosition (5, yEnd);
		axisOfCoordinates.SetPosition (6, center);
		axisOfCoordinates.SetPosition (7, xBegin);
		axisOfCoordinates.SetPosition (8, xEnd);
		axisOfCoordinates.SetPosition (9, xArrowTop);
		axisOfCoordinates.SetPosition (10, xEnd);
		axisOfCoordinates.SetPosition (11, xArrowBottom);
	}
	public void GetSavedComponent (){
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		xMax = camera.xMax;
		xMin = camera.xMin;
		yMax = camera.yMax;
		yMin = camera.yMin;
		axisWidth = camera.axisWidth;
	}
}
