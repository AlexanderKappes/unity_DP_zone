using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class ScriptCreateZonaDZ : MonoBehaviour {
	public GameObject ZonaDZ;
	public GameObject ZonaDZ2;
	public GameObject ZonaDZ3;

	public GameObject Joint1;
	public GameObject Joint2;
	public GameObject Joint3;

	public GameObject JointEllipse1;
	public GameObject JointEllipse2;
	public GameObject JointEllipse3;

	public GameObject Line11;
	public GameObject Line12;
	public GameObject Line13;

	public GameObject Line21;
	public GameObject Line22;
	public GameObject Line23;

	public GameObject Line31;
	public GameObject Line32;
	public GameObject Line33;

	public GameObject LineEllipse1;
	public GameObject LineEllipse2;
	public GameObject LineEllipse3;

	public int segments = 32;
	public float angle = 270;
	public float xRadius = 60;
	public float yRadius = 20;

	float K2save;
	float K3save;

	float X1save;
	float Y1save;

	float X2save;
	float Y2save;

	float X3save;
	float Y3save;

	int tg1Save;
	int tg2Save;
	int tg3Save;

	public GameObject [] Ellipse1 = new GameObject[32];
	public GameObject [] Ellipse2 = new GameObject[32];
	public GameObject [] Ellipse3 = new GameObject[32];

	public float xRadius1;
	public float yRadius1;

	public float xRadius2;
	public float yRadius2;

	public float xRadius3;
	public float yRadius3;

	public float alphaBegin = 0;
	public float alpha1;
	public float alpha2;
	public float alpha3;

	public int i7;
	public int i8;
	public int i9;
	public int i10;
	public int i11;
	public int i12;
	public int i13;
	public int i14;
	public int i15;

	public float weight1;
	public float length1;
	public float alphaSave1;

	public float weight2;
	public float length2;
	public float alphaSave2;

	public float weight3;
	public float length3;
	public float alphaSave3;

	Vector3 centerObject;

	public GameObject [] Circle1 = new GameObject[32];
	public GameObject [] Circle2 = new GameObject[32];
	public GameObject [] Circle3 = new GameObject[32];

	public float Radius1;
	public float Radius2;
	public float Radius3;

	public GameObject JointCircle1;
	public GameObject JointCircle2;
	public GameObject JointCircle3;

	public GameObject LineCircle1;
	public GameObject LineCircle2;
	public GameObject LineCircle3;

	public float radiusCircleBegin = 50;

	void Awake () {

		for (int i = 7; i < 16; i++ ){
			PlayerPrefs.SetInt("i"+i.ToString(), 0);
		}
		K2save = PlayerPrefs.GetFloat("K2");
		K3save = PlayerPrefs.GetFloat("K3");

		X1save = PlayerPrefs.GetFloat("X1");
		Y1save = PlayerPrefs.GetFloat("Y1");

		X2save = PlayerPrefs.GetFloat("X2");
		Y2save = PlayerPrefs.GetFloat("Y2");

		X3save = PlayerPrefs.GetFloat("X3");
		Y3save = PlayerPrefs.GetFloat("Y3");

		tg1Save = PlayerPrefs.GetInt("tg1Number");
		tg2Save = PlayerPrefs.GetInt("tg2Number");
		tg3Save = PlayerPrefs.GetInt("tg3Number");

		xRadius1 = xRadius;
		yRadius1 = yRadius;

		xRadius2 = xRadius * K2save;
		yRadius2 = yRadius * K2save;

		xRadius3 = xRadius * K3save;
		yRadius3 = yRadius * K3save;

		Radius1 = radiusCircleBegin;
		Radius2 = radiusCircleBegin*K2save;
		Radius3 = radiusCircleBegin*K3save;

		// ПЕРВАЯ СТУПЕНЬ
		switch (tg1Save)
		{
		case 1:
			//Instantiate(ZonaDZ, new Vector3(X1save, Y1save, -1), Quaternion.identity);

			Circle1 = CreateCircle (angle, Radius1, 1, JointCircle1, Circle1, "JointCircle1");

			GameObject clonelineCircle;
			clonelineCircle = Instantiate(LineCircle1, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineCircle.name = "LineCircle1";
			break;
		case 2: //Эллипс LineIllipse

			Ellipse1 = CreateEllipse (angle, xRadius1, yRadius1, alphaBegin, 1, JointEllipse1, Ellipse1, "JointEllipse1");

			GameObject clonelineEllipse;
			clonelineEllipse = Instantiate(LineEllipse1, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineEllipse.name = "LineEllipse1";

			break;
		case 3: //Пятиугольник Line3
			GameObject cloneJoint31;
			cloneJoint31 = Instantiate(Joint1, new Vector3(X1save-30, Y1save + 50, -1), Quaternion.identity);
			cloneJoint31.name = "1Corner31";

			GameObject cloneJoint32;
			cloneJoint32 = Instantiate(Joint1, new Vector3(X1save+50, Y1save+50, -1), Quaternion.identity);
			cloneJoint32.name = "1Corner32";

			GameObject cloneJoint33;
			cloneJoint33 = Instantiate(Joint1, new Vector3(X1save+50,Y1save +20, -1), Quaternion.identity);
			cloneJoint33.name = "1Corner33";

			GameObject cloneJoint34; //БАЗОВАЯ ТОЧКА
			cloneJoint34 = Instantiate(Joint1, new Vector3(X1save, Y1save, -1), Quaternion.identity);
			cloneJoint34.name = "1Corner34";

			GameObject cloneJoint35;
			cloneJoint35 = Instantiate(Joint1, new Vector3(X1save-30, Y1save+20, -1), Quaternion.identity);
			cloneJoint35.name = "1Corner35";

			GameObject cloneline3;
			cloneline3 = Instantiate(Line13, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline3.name = "Line13";

			break;
		case 4: //Четырехугольник Line 1
			GameObject cloneJoint41; //БАЗОВАЯ ТОЧКА
			cloneJoint41 = Instantiate(Joint1, new Vector3(X1save, Y1save, -1), Quaternion.identity);
			cloneJoint41.name = "1Corner11";

			GameObject cloneJoint42;
			cloneJoint42 = Instantiate(Joint1, new Vector3(X1save+50, Y1save, -1), Quaternion.identity);
			cloneJoint42.name = "1Corner12";

			GameObject cloneJoint43;
			cloneJoint43 = Instantiate(Joint1, new Vector3(X1save+50, Y1save+50, -1), Quaternion.identity);
			cloneJoint43.name = "1Corner13";

			GameObject cloneJoint44;
			cloneJoint44 = Instantiate(Joint1, new Vector3(X1save, Y1save+50, -1), Quaternion.identity);
			cloneJoint44.name = "1Corner14";

			GameObject cloneline4;
			cloneline4 = Instantiate(Line11, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline4.name = "Line11";
			break;
		case 5: //Треугольник
			GameObject cloneJoint21;
			cloneJoint21 = Instantiate(Joint1, new Vector3(X1save-20, Y1save+50, -1), Quaternion.identity);
			cloneJoint21.name = "1Corner21";

			GameObject cloneJoint22;
			cloneJoint22 = Instantiate(Joint1, new Vector3(X1save+50, Y1save+60, -1), Quaternion.identity);
			cloneJoint22.name = "1Corner22";

			GameObject cloneJoint23;//БАЗОВАЯ ТОЧКА
			cloneJoint23 = Instantiate(Joint1, new Vector3(X1save, Y1save, -1), Quaternion.identity);
			cloneJoint23.name = "1Corner23";

			GameObject cloneline5;
			cloneline5 = Instantiate(Line12, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline5.name = "Line12";
			break;
		}

		// ВТОРАЯ СТУПЕНЬ
		switch (tg2Save)
		{
		case 6:
			//Instantiate(ZonaDZ2, new Vector3(X2save, Y2save, -1), Quaternion.identity);

			Circle2 = CreateCircle (angle, Radius2, 2, JointCircle2, Circle2, "JointCircle2");

			GameObject clonelineCircle;
			clonelineCircle = Instantiate(LineCircle2, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineCircle.name = "LineCircle2";
			break;
		case 7: //Эллипс LineIllipse

			Ellipse2 = CreateEllipse (angle, xRadius2, yRadius2, alphaBegin, 2, JointEllipse2, Ellipse2, "JointEllipse2");

			GameObject clonelineEllipse;
			clonelineEllipse = Instantiate(LineEllipse2, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineEllipse.name = "LineEllipse2";

			break;
		case 8: //Пятиугольник Line3
			
			float x1 = -30 * K2save;
			float x2 = 50 * K2save;
			float y1 = 20 * K2save;
			float y2 = 50 * K2save;

			GameObject cloneJoint31;
			cloneJoint31 = Instantiate(Joint2, new Vector3(X2save+x1,Y2save+y2, -1), Quaternion.identity);
			cloneJoint31.name = "2Corner31";

			GameObject cloneJoint32;
			cloneJoint32 = Instantiate(Joint2, new Vector3(X2save+x2, Y2save+y2, -1), Quaternion.identity);
			cloneJoint32.name = "2Corner32";

			GameObject cloneJoint33;
			cloneJoint33 = Instantiate(Joint2, new Vector3(X2save+x2, Y2save+y1, -1), Quaternion.identity);
			cloneJoint33.name = "2Corner33";

			GameObject cloneJoint34;
			cloneJoint34 = Instantiate(Joint2, new Vector3(X2save, Y2save, -1), Quaternion.identity);
			cloneJoint34.name = "2Corner34";

			GameObject cloneJoint35;
			cloneJoint35 = Instantiate(Joint2, new Vector3(X2save+x1, Y2save+y1, -1), Quaternion.identity);
			cloneJoint35.name = "2Corner35";

			GameObject cloneline3;
			cloneline3 = Instantiate(Line23, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline3.name = "Line23";

			break;
		case 9: //Четырехугольник Line 1
			GameObject cloneJoint41;
			cloneJoint41 = Instantiate(Joint2, new Vector3(X2save, Y2save, -1), Quaternion.identity);
			cloneJoint41.name = "2Corner11";

			GameObject cloneJoint42;
			cloneJoint42 = Instantiate(Joint2, new Vector3(X2save+50*K2save, Y2save, -1), Quaternion.identity);
			cloneJoint42.name = "2Corner12";

			GameObject cloneJoint43;
			cloneJoint43 = Instantiate(Joint2, new Vector3(X2save+50*K2save, Y2save+50*K2save, -1), Quaternion.identity);
			cloneJoint43.name = "2Corner13";

			GameObject cloneJoint44;
			cloneJoint44 = Instantiate(Joint2, new Vector3(X2save, Y2save+50*K2save, -1), Quaternion.identity);
			cloneJoint44.name = "2Corner14";

			GameObject cloneline4;
			cloneline4 = Instantiate(Line21, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline4.name = "Line21";
			break;
		case 10: //Треугольник
			GameObject cloneJoint21;
			cloneJoint21 = Instantiate(Joint2, new Vector3(X2save-20*K2save, Y2save+50*K2save, -1), Quaternion.identity);
			cloneJoint21.name = "2Corner21";

			GameObject cloneJoint22;
			cloneJoint22 = Instantiate(Joint2, new Vector3(X2save+50*K2save, Y2save+60*K2save, -1), Quaternion.identity);
			cloneJoint22.name = "2Corner22";

			GameObject cloneJoint23;
			cloneJoint23 = Instantiate(Joint2, new Vector3(X2save, Y2save, -1), Quaternion.identity);
			cloneJoint23.name = "2Corner23";

			GameObject cloneline5;
			cloneline5 = Instantiate(Line22, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline5.name = "Line22";
			break;
		}

		// ТРЕТЬЯ СТУПЕНЬ
		switch (tg3Save)
		{
		case 11:
			//Instantiate(ZonaDZ3, new Vector3(X3save, Y3save, -1), Quaternion.identity);

			Circle3 = CreateCircle (angle, Radius3, 3, JointCircle3, Circle3, "JointCircle3");

			GameObject clonelineCircle;
			clonelineCircle = Instantiate(LineCircle3, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineCircle.name = "LineCircle3";
			break;
		case 12: //Эллипс LineIllipse

			Ellipse3 = CreateEllipse (angle, xRadius3, yRadius3, alphaBegin, 3, JointEllipse3, Ellipse3, "JointEllipse3");

			GameObject clonelineEllipse;
			clonelineEllipse = Instantiate(LineEllipse3, new Vector3(0, 0, 0), Quaternion.identity);
			clonelineEllipse.name = "LineEllipse3";

			break;
		case 13: //Пятиугольник Line3

			float x1 = -30 * K3save;
			float x2 = 50 * K3save;
			float y1 = 20 * K3save;
			float y2 = 50 * K3save;

			GameObject cloneJoint31;
			cloneJoint31 = Instantiate(Joint3, new Vector3(X3save+x1,Y3save+y2, -1), Quaternion.identity);
			cloneJoint31.name = "3Corner31";

			GameObject cloneJoint32;
			cloneJoint32 = Instantiate(Joint3, new Vector3(X3save+x2, Y3save+y2, -1), Quaternion.identity);
			cloneJoint32.name = "3Corner32";

			GameObject cloneJoint33;
			cloneJoint33 = Instantiate(Joint3, new Vector3(X3save+x2, Y3save+y1, -1), Quaternion.identity);
			cloneJoint33.name = "3Corner33";

			GameObject cloneJoint34;
			cloneJoint34 = Instantiate(Joint3, new Vector3(X3save, Y3save, -1), Quaternion.identity);
			cloneJoint34.name = "3Corner34";

			GameObject cloneJoint35;
			cloneJoint35 = Instantiate(Joint3, new Vector3(X3save+x1, Y3save+y1, -1), Quaternion.identity);
			cloneJoint35.name = "3Corner35";

			GameObject cloneline3;
			cloneline3 = Instantiate(Line33, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline3.name = "Line33";

			break;
		case 14: //Четырехугольник Line 1
			GameObject cloneJoint41;
			cloneJoint41 = Instantiate(Joint3, new Vector3(X3save, Y3save, -1), Quaternion.identity);
			cloneJoint41.name = "3Corner11";

			GameObject cloneJoint42;
			cloneJoint42 = Instantiate(Joint3, new Vector3(X3save+50*K3save, Y3save, -1), Quaternion.identity);
			cloneJoint42.name = "3Corner12";

			GameObject cloneJoint43;
			cloneJoint43 = Instantiate(Joint3, new Vector3(X3save+50*K3save, Y3save+50*K3save, -1), Quaternion.identity);
			cloneJoint43.name = "3Corner13";

			GameObject cloneJoint44;
			cloneJoint44 = Instantiate(Joint3, new Vector3(X3save, Y3save+50*K3save, -1), Quaternion.identity);
			cloneJoint44.name = "3Corner14";
		
			GameObject cloneline4;
			cloneline4 = Instantiate(Line31, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline4.name = "Line31";
			break;
		case 15: //Треугольник
			GameObject cloneJoint21;
			cloneJoint21 = Instantiate (Joint3, new Vector3 (X3save - 20 * K3save, Y3save + 50 * K3save, -1), Quaternion.identity);
			cloneJoint21.name = "3Corner21";

			GameObject cloneJoint22;
			cloneJoint22 = Instantiate (Joint3, new Vector3 (X3save + 50 * K3save, Y3save + 60 * K3save, -1), Quaternion.identity);
			cloneJoint22.name = "3Corner22";

			GameObject cloneJoint23;
			cloneJoint23 = Instantiate(Joint3, new Vector3(X3save, Y3save, -1), Quaternion.identity);
			cloneJoint23.name = "3Corner23";

			GameObject cloneline5;
			cloneline5 = Instantiate(Line32, new Vector3(0, 0, 0), Quaternion.identity);
			cloneline5.name = "Line32";
			break;
		}
	}

	void Start () {
		alpha1 = 0;
		alpha2 = 0;
		alpha3 = 0;
	}

	void Update () {
		
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		GetSavedComponent ();

		if (i7 == 1) 
		{
			yRadius1 = weight1/2;
			Radius1 = weight1;
		}
		if (i8 == 1) 
		{
			xRadius1 = length1/2;
		}
		if (i9 == 1) 
		{
			yRadius2 = weight2/2;
			Radius2 = weight2;
		}
		if (i10 == 1) 
		{
			xRadius2 = length2/2;
		}

		if (i11 == 1) 
		{
			yRadius3 = weight3/2;
			Radius3 = weight3;
		}
		if (i12 == 1) 
		{
			xRadius3 = length3/2;
		}

		float alpha01 = alpha1;
		float alpha02 = alpha2; 
		float alpha03 = alpha3; 

		if (i13 == 1) 
		{
			alpha1 = alphaSave1;
		}

		if (i14 == 1) 
		{
			alpha2 = alphaSave2;
		}

		if (i15 == 1) 
		{
			alpha3 = alphaSave3;
		}
		if (tg1Save == 2) {
			DrawEllipse (angle, xRadius1, yRadius1, alpha1, camera.centerEllipse1.x, camera.centerEllipse1.y, Ellipse1, alpha01, 1);
		}

		if (tg1Save == 1) {
			DrawCircle (angle, Radius1, camera.centerCircle1.x, camera.centerCircle1.y, Circle1);
		}

		angle = 270;

		if (tg2Save == 7) {
			DrawEllipse (angle, xRadius2, yRadius2, alpha2, camera.centerEllipse2.x, camera.centerEllipse2.y, Ellipse2, alpha02, 2);
		}
		if (tg2Save == 6) {
			DrawCircle (angle, Radius2, camera.centerCircle2.x, camera.centerCircle2.y, Circle2);
		}
		angle = 270;

		if (tg3Save == 11) {
			DrawCircle (angle, Radius3, camera.centerCircle3.x, camera.centerCircle3.y, Circle3);
		}
		if (tg3Save == 12) {
			DrawEllipse (angle, xRadius3, yRadius3, alpha3, camera.centerEllipse3.x, camera.centerEllipse3.y, Ellipse3, alpha03, 3);
		}
		angle = 270;
	}

	public void DrawEllipse (float angle, float radiusX, float radiusY, float alphaEllipse, float centerX, float centerY, GameObject [] arrayEllipse, float alpha0, int N )
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		for (int i = 0; i < (segments); i++)
		{
			float xo = Mathf.Sin (Mathf.Deg2Rad * angle) * radiusX;
			float yo = Mathf.Cos (Mathf.Deg2Rad * angle) * radiusY;
			float xr =  Mathf.Cos (Mathf.Deg2Rad * alphaEllipse);
			float yr =  Mathf.Sin (Mathf.Deg2Rad * alphaEllipse);
			Complex Rot = new Complex (xr, yr);
			Complex Zo = new Complex (xo, yo);
			Complex Z = Rot * Zo;
			float X = (float)Z.Real;
			float Y = (float)Z.Imag;
			Vector3 pointOfAnEllipse = new Vector3 (X + centerX, Y + centerY, 10);
			arrayEllipse [i].transform.position = pointOfAnEllipse;
			angle += (360f / segments);
		}

		if (N == 1) {
			GameObject jte1 = GameObject.Find("JointEllipse10");
			ScriptJointEllipse1 sje1 = jte1.GetComponent<ScriptJointEllipse1>();

			if (N == 1 && i13 == 1) {
				camera.AngleCoordinateAfter1 = sje1.jt.transform.position;
				if (alpha0 != alphaEllipse) { 
					for (int i = 0; i < (segments); i++) {
						ScriptJointEllipse1 goEllipse = arrayEllipse [i].GetComponent<ScriptJointEllipse1> ();
						goEllipse.AngleBasePosition ();
					}
				} 
			}
			if (N == 1 && i13 == 1) {
				camera.AngleCoordinateBefore1 = sje1.jt.transform.position;
			}
		}

		if (N == 2) {
			GameObject jte2 = GameObject.Find ("JointEllipse20");
			ScriptJointEllipse2 sje2 = jte2.GetComponent<ScriptJointEllipse2> ();

			if (N == 2 && i14 == 1) {
				camera.AngleCoordinateAfter2 = sje2.jt.transform.position;
				if (alpha0 != alphaEllipse) { 
					for (int i = 0; i < (segments); i++) {
						ScriptJointEllipse2 goEllipse = arrayEllipse [i].GetComponent<ScriptJointEllipse2> ();
						goEllipse.AngleBasePosition ();
					}
				} 
			}
			if (N == 2 && i14 == 1) {
				camera.AngleCoordinateBefore2 = sje2.jt.transform.position;
			}
		}

		if (N == 3) {
			GameObject jte3 = GameObject.Find("JointEllipse30");
			ScriptJointEllipse3 sje3 = jte3.GetComponent<ScriptJointEllipse3>();
			if (N == 3 && i15 == 1) {
				camera.AngleCoordinateAfter3 = sje3.jt.transform.position;
				if (alpha0 != alphaEllipse) { 
					for (int i = 0; i < (segments); i++) {
						ScriptJointEllipse3 goEllipse = arrayEllipse [i].GetComponent<ScriptJointEllipse3> ();
						goEllipse.AngleBasePosition ();
					}
				} 
			}
			if (N == 3 && i15 == 1) {
				camera.AngleCoordinateBefore3 = sje3.jt.transform.position;
			}
		}
	}

	public void DrawCircle (float angle, float radius, float centerX, float centerY, GameObject [] arrayCircle)
	{

		for (int i = 0; i < (segments); i++)
		{
			float xo = Mathf.Sin (Mathf.Deg2Rad * angle) * radius;
			float yo = Mathf.Cos (Mathf.Deg2Rad * angle) * radius;
			Vector3 pointOfAnCircle = new Vector3 (xo + centerX, yo + centerY, 10);
			arrayCircle [i].transform.position = pointOfAnCircle;
			angle += (360f / segments);
		}
	}

	public void GetSavedComponent (){
		
		i7 = PlayerPrefs.GetInt("i7");
		i8 = PlayerPrefs.GetInt("i8");
		i9 = PlayerPrefs.GetInt("i9");
		i10 = PlayerPrefs.GetInt("i10");
		i11 = PlayerPrefs.GetInt("i11");
		i12 = PlayerPrefs.GetInt("i12");
		i13 = PlayerPrefs.GetInt("i13");
		i14 = PlayerPrefs.GetInt("i14");
		i15 = PlayerPrefs.GetInt("i15");

		weight1 = PlayerPrefs.GetFloat("Weight1");
		weight2 = PlayerPrefs.GetFloat("Weight2");
		weight3 = PlayerPrefs.GetFloat("Weight3");

		length1 = PlayerPrefs.GetFloat("Length1");
		length2 = PlayerPrefs.GetFloat("Length2");
		length3 = PlayerPrefs.GetFloat("Length3");

		alphaSave1 = PlayerPrefs.GetFloat("Alpha1");
		alphaSave2 = PlayerPrefs.GetFloat("Alpha2");
		alphaSave3 = PlayerPrefs.GetFloat("Alpha3");

	}

	public GameObject [] CreateEllipse ( float angleObjects, float radiusX, float radiusY, float beginAlpha, int a, GameObject JointObject, GameObject [] ArrayObjects, string nameThisObjects)
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		for (int i = 0; i < (segments); i++)
		{
			float xo = Mathf.Sin (Mathf.Deg2Rad * angleObjects) * radiusX;
			float yo = Mathf.Cos (Mathf.Deg2Rad * angleObjects) * radiusY;
			float xr =  Mathf.Cos (Mathf.Deg2Rad * beginAlpha);
			float yr =  Mathf.Sin (Mathf.Deg2Rad * beginAlpha);
			Complex Rot = new Complex (xr, yr);
			Complex Zo = new Complex (xo, yo);
			Complex Z = Rot * Zo;
			float X = (float)Z.Real;
			float Y = (float)Z.Imag;

				if (a == 1) {
					camera.centerEllipse1 = new Vector3 (radiusX, 0, -1);
					centerObject = camera.centerEllipse1;
				}
				if (a == 2) {
					camera.centerEllipse2 = new Vector3 (radiusX, 0, -1);
					centerObject = camera.centerEllipse2;
				}
				if (a == 3) {
					camera.centerEllipse3 = new Vector3 (radiusX, 0, -1);
					centerObject = camera.centerEllipse3;
				}
			
			Vector3 pointOfAnEllipse = new Vector3 (X + centerObject[0], Y, -1 );
			ArrayObjects [i] = Instantiate(JointObject, pointOfAnEllipse, Quaternion.identity);
			ArrayObjects [i].transform.eulerAngles= new Vector3 (90,0,0);
			string I = i.ToString();
			ArrayObjects [i].name = nameThisObjects+I;
			angleObjects += (360f / segments);
		}
		return ArrayObjects;
	}
		

	public GameObject [] CreateCircle ( float angleObjects, float radiusCircle, int a, GameObject JointObject, GameObject [] ArrayObjects, string nameThisObjects)
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		for (int i = 0; i < (segments); i++)
		{
			float xo = Mathf.Sin (Mathf.Deg2Rad * angleObjects) * radiusCircle;
			float yo = Mathf.Cos (Mathf.Deg2Rad * angleObjects) * radiusCircle;

				if (a == 1) {
				camera.centerCircle1 = new Vector3 (radiusCircle, radiusCircle, -1);
					centerObject = camera.centerCircle1;
				}
				if (a == 2) {
				camera.centerCircle2 = new Vector3 (radiusCircle, radiusCircle, -1);
					centerObject = camera.centerCircle2;
				}
				if (a == 3) {
				camera.centerCircle3 = new Vector3 (radiusCircle, radiusCircle, -1);
					centerObject = camera.centerCircle3;
				}

			Vector3 pointOfAnCircle= new Vector3 (xo + centerObject[0], yo+ centerObject[1], -1 );
			ArrayObjects [i] = Instantiate(JointObject, pointOfAnCircle, Quaternion.identity);
			ArrayObjects [i].transform.eulerAngles= new Vector3 (90,0,0);
			string I = i.ToString();
			ArrayObjects [i].name = nameThisObjects+I;
			angleObjects += (360f / segments);
		}
		return ArrayObjects;
	}
}
