using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptJointEllipse3 : MonoBehaviour {


	public Color[] col;
	public ScriptJointEllipse3 jt;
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

		GameObject ifm31 = GameObject.Find ("InputFieldMain5");
		InputFieldMain5 inputFieldMain31 = ifm31.GetComponent<InputFieldMain5> ();

		GameObject ifm32 = GameObject.Find ("InputFieldMain6");
		InputFieldMain6 inputFieldMain32 = ifm32.GetComponent<InputFieldMain6> ();

		nameUpdateJoint = jt.name;

		jt.transform.localScale = new Vector3 (camera.jtSize, transform.localScale.y, camera.jtSize);

		if (jt.name == "JointEllipse30") { 
			camera.CoordinateBefore3 = jt.transform.position;
			if (inputFieldMain31.x3if == true) {
				float X3saveInDuring = PlayerPrefs.GetFloat ("X3inDuring");
				jt.transform.position = new Vector3 (X3saveInDuring, Ycheck, 10);
				//Debug.Log ("X= " + X3saveInDuring);
				inputFieldMain31.x3if = false;
			}
			if (inputFieldMain32.y3if == true) {
				float Y3saveInDuring = PlayerPrefs.GetFloat ("Y3inDuring");
				jt.transform.position = new Vector3 (Xcheck, Y3saveInDuring, 10);
				//Debug.Log ("Y=" + Y3saveInDuring);
				inputFieldMain32.y3if = false;
			}
			camera.CoordinateAfter3 = jt.transform.position;
			Xcheck = camera.CoordinateAfter3 [0];
			Ycheck = camera.CoordinateAfter3 [1];
			TextCoordinate (Xcheck, Ycheck);
		} 

		else{
			if (camera.CoordinateAfter3 [0] != camera.CoordinateBefore3 [0] || camera.CoordinateAfter3 [1] != camera.CoordinateBefore3 [1]) {
				//Debug.Log ("Меняем положение " + jt.name);
				Vector3 ifOd = new Vector3 (camera.CoordinateBefore3 [0], camera.CoordinateBefore3 [1], -1); // Координаты мыши
				Vector3 ifm = new Vector3 (camera.CoordinateAfter3 [0], camera.CoordinateAfter3 [1], -1);// Координата точки, за которую тянут
				Vector3 ifl = ifOd - ifm; // Величина этого перемещения
				if (ifl != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: " + jt.name + " " + ifl.ToString ());
				}
				Vector3 ifop = new Vector3 (jt.transform.position.x, jt.transform.position.y, -1); // Координата точки, за которую НЕ тянут
				camera.centerEllipse3 = camera.centerEllipse3 - ifl/31;
				Vector3 ifon = ifop - ifl; // Перетягиваем эту точку в том же направлении
				jt.transform.position = ifon;
				ifl = new Vector3 (0, 0, 0);
			}
		}

		if ((camera.Xmouse - 5) < jt.transform.position.x && jt.transform.position.x < (camera.Xmouse + 5)) {
			if ((camera.Ymouse - 5) < jt.transform.position.y && jt.transform.position.y < (camera.Ymouse + 5)) {
				if (jt.name == "JointEllipse30" || jt.name == "JointEllipse38" || jt.name == "JointEllipse316" || jt.name == "JointEllipse324") {
					jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, -1);
					jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 20, jt.transform.localScale.z);
				}
			}
		} else {
			jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, 10);
			jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 3, jt.transform.localScale.z);
		}

		if (camera.nameMouseJoint3 == nameUpdateJoint) { // Если имя объекта совпадает с тем, на который нажали мышкой, то
			camera.Xod3 = jt.transform.position.x;
			camera.Yod3 = jt.transform.position.y; 
			if (camera.mouseDownRight == 3) {
				jt.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
				//camera.check = true;
			}
			if (Input.GetButton ("Horizontal") && camera.mouseNumber == 19) {
				horiz = Input.GetAxis ("Horizontal");
				transform.Translate (new Vector3 (horiz, 0.0f, 0.0f));
			}
			if (Input.GetButton ("Vertical") && camera.mouseNumber == 19) {
				vertic = Input.GetAxis ("Vertical");
				transform.Translate (new Vector3 (0.0f, 0.0f, -vertic));
			}

			if (camera.mouseNumber == 19 && Input.GetButton ("Jump")) {
				ChangeScale (1);
				print ("Увеличение");
			}
			if (camera.mouseNumber == 20 && Input.GetButton ("Jump")) {
				ChangeScale (2);
				print ("Уменьшение");
			}
			camera.xJtPositionCamera3 = jt.transform.position.x;
			camera.yJtPositionCamera3 = jt.transform.position.y; 
		} 
		else { //Если Имя объекта не совпадает с тем, на который нажали
			Xjt = jt.transform.position.x;
			Yjt = jt.transform.position.y;
			if (camera.mouseDownRight == 3) {
				od = new Vector3 (camera.Xod3, camera.Yod3, 10); // Координаты мыши
				m = new Vector3 (camera.xJtPositionCamera3, camera.yJtPositionCamera3, 10);// Координата точки, за которую тянут
				l = od - m; // Величина этого перемещения
				if (l != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: "+ jt.name + " " + l.ToString());
				}
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op - l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse3 = camera.centerEllipse3 - l/31;
				jt.transform.position = on;
				ChangeColorJoint (4);
				l = new Vector3 (0, 0, 0);
			}
		}
		if (jt.transform.position.x != camera.xJtPositionCamera3 && jt.transform.position.x != camera.yJtPositionCamera3) 
			ChangeColorJoint (3);
		if ((camera.mouseNumber != 19 && camera.mouseNumber != 20 && camera.mouseNumber != 21) || camera.mouseNumber == 0)
			ChangeColorJoint(3);
		if (Input.GetMouseButtonUp (0) || Input.GetMouseButtonUp (1)) {
			camera.mouseDownLeft = 0;
			camera.mouseDownRight = 0;
		}
	}



	public void ChangeColorJoint(int i)
	{
		jt.GetComponent<Renderer>().material.color = jt.GetComponent<ScriptJointEllipse3>().col[i];
	}
	void OnMouseOver()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
		{
			camera.mouseNumber = 19;
			ChangeColorJoint(0);
			//Debug.Log("Pressed left click.");
			camera.mouseDownLeft = 7;
			camera.nameMouseJoint3 = jt.name;
		}
		if (Input.GetMouseButtonDown(1))
		{
			camera.mouseNumber = 20;
			ChangeColorJoint(1);
			//Debug.Log("Pressed right click.");
			camera.mouseDownRight = 3;
			camera.nameMouseJoint3 = jt.name;
		}
		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseNumber = 21;
			ChangeColorJoint(2);
			//Debug.Log("Pressed middle click1.");
		}
	}

	public void TextCoordinate(float Xcheck,float Ycheck)
	{
		GameObject tC = GameObject.Find("textCoordinate3");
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
		if (camera.AngleCoordinateBefore3 != camera.AngleCoordinateAfter3) { 
			//Debug.Log ("Не равны");
			if (jt.name == "JointEllipse30") {
				jt.transform.position = camera.AngleCoordinateBefore3;
				Xcheck = camera.CoordinateAfter3 [0];
				Ycheck = camera.CoordinateAfter3 [1];
				TextCoordinate (Xcheck, Ycheck);
			} else {
				Xjt = jt.transform.position.x;
				Yjt = jt.transform.position.y;
				Vector3 od = new Vector3 (camera.AngleCoordinateBefore3 [0], camera.AngleCoordinateBefore3 [1], 10); // Координаты мыши
				Vector3 m = new Vector3 (camera.AngleCoordinateAfter3 [0], camera.AngleCoordinateAfter3 [1], 10);// Координата точки, за которую тянут
				Vector3 l = od - m; // Величина этого перемещения
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op + l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse3 = camera.centerEllipse3 + l/31;
				jt.transform.position = on;
				l = new Vector3 (0, 0, 0);
			}
		}
	}
}
