using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptFrame : MonoBehaviour {

	public LineRenderer axisOfCoordinates;
	int yMax;
	int yMin;
	int xMax;
	int xMin;
	float frameWidth;

	void Start () {
	}

	void Update () {
		
		axisOfCoordinates.numPositions = 5;
		axisOfCoordinates.endWidth = frameWidth;
		axisOfCoordinates.startWidth = frameWidth;
		GetSavedComponent ();

		Vector3 pointOne = new Vector3 (xMin, yMin,-1);
		Vector3 pointTwo = new Vector3 (xMax,yMin,-1);
		Vector3 pointThree = new Vector3 (xMax, yMax,-1);
		Vector3 pointFour = new Vector3 (xMin, yMax,-1);

		axisOfCoordinates.SetPosition (0, pointOne);
		axisOfCoordinates.SetPosition (1, pointTwo);
		axisOfCoordinates.SetPosition (2, pointThree);
		axisOfCoordinates.SetPosition (3, pointFour);
		axisOfCoordinates.SetPosition (4, pointOne);

	}
	public void GetSavedComponent (){
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		xMax = camera.xMax;
		xMin = camera.xMin;
		yMax = camera.yMax;
		yMin = camera.yMin;
		frameWidth = camera.frameWidth;
	}
}
