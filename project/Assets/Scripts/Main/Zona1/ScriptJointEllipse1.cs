using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptJointEllipse1 : MonoBehaviour {


	public Color[] col;
	public ScriptJointEllipse1 jt;
	private float horiz;
	private float vertic;
	public float Xcheck,Ycheck;
	private Vector3 tmpMousePosition;
	public string nameUpdateJoint;
	public float Xjt, Yjt;
	public Vector3 m; 
	public Vector3 od;
	public Vector3 op;
	public Vector3 l;
	public Vector3 on;
	public Vector3 centerEllipse;

	void Start()
	{
	}
	// Update is called once per frame
	void Update()
	{
		GameObject go = GameObject.Find ("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera> ();

		GameObject ifm11 = GameObject.Find ("InputFieldMain1");
		InputFieldMain1 inputFieldMain11 = ifm11.GetComponent<InputFieldMain1> ();

		GameObject ifm12 = GameObject.Find ("InputFieldMain2");
		InputFieldMain2 inputFieldMain12 = ifm12.GetComponent<InputFieldMain2> ();

		nameUpdateJoint = jt.name;

		jt.transform.localScale = new Vector3 (camera.jtSize, transform.localScale.y, camera.jtSize);

		if (jt.name == "JointEllipse10") { 
			camera.CoordinateBefore1 = jt.transform.position;
			if (inputFieldMain11.x1if == true) {
				float X1saveInDuring = PlayerPrefs.GetFloat ("X1inDuring");
				jt.transform.position = new Vector3 (X1saveInDuring, Ycheck, -1);
				//Debug.Log ("X= " + X1saveInDuring);
				inputFieldMain11.x1if = false;
			}
			if (inputFieldMain12.y1if == true) {
				float Y1saveInDuring = PlayerPrefs.GetFloat ("Y1inDuring");
				jt.transform.position = new Vector3 (Xcheck, Y1saveInDuring, -1);
				//Debug.Log ("Y=" + Y1saveInDuring);
				inputFieldMain12.y1if = false;
			}
			camera.CoordinateAfter1 = jt.transform.position;
			Xcheck = camera.CoordinateAfter1 [0];
			Ycheck = camera.CoordinateAfter1 [1];
			TextCoordinate (Xcheck, Ycheck);
		} 

		else{
			//Debug.Log ("Имя " + jt.name);
			if (camera.CoordinateAfter1 [0] != camera.CoordinateBefore1 [0] || camera.CoordinateAfter1 [1] != camera.CoordinateBefore1 [1]) {
				//Debug.Log ("Меняем положение " + jt.name);
				Vector3 ifOd = new Vector3 (camera.CoordinateBefore1 [0], camera.CoordinateBefore1 [1], 10); // Координаты мыши
				Vector3 ifm = new Vector3 (camera.CoordinateAfter1 [0], camera.CoordinateAfter1 [1], 10);// Координата точки, за которую тянут
				Vector3 ifl = ifOd - ifm; // Величина этого перемещения
				if (ifl != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: " + jt.name + " " + ifl.ToString ());
				}
				Vector3 ifop = new Vector3 (jt.transform.position.x, jt.transform.position.y, 10); // Координата точки, за которую НЕ тянут
				Vector3 ifon = ifop - ifl; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse1 = camera.centerEllipse1 - ifl/31;
				jt.transform.position = ifon;
				ifl = new Vector3 (0, 0, 0);
			}
		}

		if ((camera.Xmouse - 5) < jt.transform.position.x && jt.transform.position.x < (camera.Xmouse + 5)) {
			if ((camera.Ymouse - 5) < jt.transform.position.y && jt.transform.position.y < (camera.Ymouse + 5)) {
				if (jt.name == "JointEllipse10" || jt.name == "JointEllipse18" || jt.name == "JointEllipse116" || jt.name == "JointEllipse124") {
					jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, -1);
					jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 20, jt.transform.localScale.z);
				}
			}
		} else {
			jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, 10);
			jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 3, jt.transform.localScale.z);
		}

		if (camera.nameMouseJoint1 == nameUpdateJoint) { // Если имя объекта совпадает с тем, на который нажали мышкой, то
			camera.Xod1 = jt.transform.position.x;
			camera.Yod1 = jt.transform.position.y; 
			if (camera.mouseDownRight == 1) {
				jt.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
				//camera.check = true;
			}
			if (Input.GetButton ("Horizontal") && camera.mouseNumber == 13) {
				horiz = Input.GetAxis ("Horizontal");
				transform.Translate (new Vector3 (horiz, 0.0f, 0.0f));
			}
			if (Input.GetButton ("Vertical") && camera.mouseNumber == 13) {
				vertic = Input.GetAxis ("Vertical");
				transform.Translate (new Vector3 (0.0f, 0.0f, -vertic));
			}

			if (camera.mouseNumber == 13 && Input.GetButton ("Jump")) {
				ChangeScale (1);
				print ("Увеличение");
			}
			if (camera.mouseNumber == 14 && Input.GetButton ("Jump")) {
				ChangeScale (2);
				print ("Уменьшение");
			}
			camera.xJtPositionCamera1 = jt.transform.position.x;
			camera.yJtPositionCamera1 = jt.transform.position.y; 
		} 
		else { //Если Имя объекта не совпадает с тем, на который нажали
			Xjt = jt.transform.position.x;
			Yjt = jt.transform.position.y;
			if (camera.mouseDownRight == 1) {
				od = new Vector3 (camera.Xod1, camera.Yod1, 10); // Координаты мыши
				m = new Vector3 (camera.xJtPositionCamera1, camera.yJtPositionCamera1, 10);// Координата точки, за которую тянут
				l = od - m; // Величина этого перемещения
				if (l != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: "+ jt.name + " " + l.ToString());
				}
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op - l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse1 = camera.centerEllipse1 - l/31;
				jt.transform.position = on;
				ChangeColorJoint (4);
				l = new Vector3 (0, 0, 0);
			}
		}
		if (jt.transform.position.x != camera.xJtPositionCamera1 && jt.transform.position.x != camera.yJtPositionCamera1) 
			ChangeColorJoint (3);
		if ((camera.mouseNumber != 13 && camera.mouseNumber != 14 && camera.mouseNumber != 15) || camera.mouseNumber == 0)
			ChangeColorJoint(3);
		if (Input.GetMouseButtonUp (0) || Input.GetMouseButtonUp (1)) {
			camera.mouseDownLeft = 0;
			camera.mouseDownRight = 0;
		}

	}

	public void ChangeColorJoint(int i)
	{
		jt.GetComponent<Renderer>().material.color = jt.GetComponent<ScriptJointEllipse1>().col[i];
	}
	void OnMouseOver()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
		{
			camera.mouseNumber = 13;
			ChangeColorJoint(0);
			//Debug.Log("Pressed left click.");
			camera.mouseDownLeft = 5;
			camera.nameMouseJoint1 = jt.name;
		}
		if (Input.GetMouseButtonDown(1))
		{
			camera.mouseNumber = 14;
			ChangeColorJoint(1);
			//Debug.Log("Pressed right click.");
			camera.mouseDownRight = 1;
			camera.nameMouseJoint1 = jt.name;
		}
		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseNumber = 15;
			ChangeColorJoint(2);
			//Debug.Log("Pressed middle click1.");
		}
	}

	public void TextCoordinate(float Xcheck,float Ycheck)
	{
		GameObject tC = GameObject.Find("textCoordinate1");
		Text coor = tC.GetComponent<Text>();
		coor.text = "Текущее положение:\n"+"X = "+Xcheck+"       Y = "+Ycheck;
	}

	public void ChangeScale (int i)
	{
		if (i == 1) 
			jt.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
		else
			jt.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
	}

	public void AngleBasePosition()
	{
		GameObject go = GameObject.Find ("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera> ();
		if (camera.AngleCoordinateBefore1 != camera.AngleCoordinateAfter1) { 
			//Debug.Log ("Не равны");
			if (jt.name == "JointEllipse10") {
				jt.transform.position = camera.AngleCoordinateBefore1;
				Xcheck = camera.CoordinateAfter1 [0];
				Ycheck = camera.CoordinateAfter1 [1];
				TextCoordinate (Xcheck, Ycheck);
			} else {
				Xjt = jt.transform.position.x;
				Yjt = jt.transform.position.y;
				Vector3 od = new Vector3 (camera.AngleCoordinateBefore1 [0], camera.AngleCoordinateBefore1 [1], 10); // Координаты мыши
				Vector3 m = new Vector3 (camera.AngleCoordinateAfter1 [0], camera.AngleCoordinateAfter1 [1], 10);// Координата точки, за которую тянут
				Vector3 l = od - m; // Величина этого перемещения
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op + l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse1 = camera.centerEllipse1 + l/31;
				jt.transform.position = on;
				l = new Vector3 (0, 0, 0);
				//Debug.Log ("Объект " + jt.name + " Находится в точке " + on.ToString ());
			}
		}
	}
}
