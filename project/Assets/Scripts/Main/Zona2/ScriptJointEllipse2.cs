using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptJointEllipse2 : MonoBehaviour {


	public Color[] col;
	public ScriptJointEllipse2 jt;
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

	float X2save;
	float Y2save;

	public bool startCheck;

	void Start()
	{
		/*GameObject go = GameObject.Find ("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera> ();

		GameObject ifm21 = GameObject.Find ("InputFieldMain3");
		InputFieldMain3 inputFieldMain21 = ifm21.GetComponent<InputFieldMain3> ();

		GameObject ifm22 = GameObject.Find ("InputFieldMain4");
		InputFieldMain4 inputFieldMain22 = ifm22.GetComponent<InputFieldMain4> ();

		X2save = PlayerPrefs.GetFloat("X2");
		Y2save = PlayerPrefs.GetFloat("Y2");

		startCheck = true;
		TransformBasePointPosition (camera, inputFieldMain21, inputFieldMain22);
		startCheck = false;*/
	}

	void Update()
	{

		GameObject go = GameObject.Find ("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera> ();

		GameObject ifm21 = GameObject.Find ("InputFieldMain3");
		InputFieldMain3 inputFieldMain21 = ifm21.GetComponent<InputFieldMain3> ();

		GameObject ifm22 = GameObject.Find ("InputFieldMain4");
		InputFieldMain4 inputFieldMain22 = ifm22.GetComponent<InputFieldMain4> ();

		X2save= PlayerPrefs.GetFloat ("X2inDuring");
		Y2save = PlayerPrefs.GetFloat ("Y2inDuring");

		nameUpdateJoint = jt.name;

		jt.transform.localScale = new Vector3 (camera.jtSize, transform.localScale.y, camera.jtSize);

		TransformBasePointPosition (camera, inputFieldMain21, inputFieldMain22);

		if ((camera.Xmouse - 5) < jt.transform.position.x && jt.transform.position.x < (camera.Xmouse + 5)) {
			if ((camera.Ymouse - 5) < jt.transform.position.y && jt.transform.position.y < (camera.Ymouse + 5)) {
				if (jt.name == "JointEllipse20" || jt.name == "JointEllipse28" || jt.name == "JointEllipse216" || jt.name == "JointEllipse224") {
					jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, -1);
					jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 20, jt.transform.localScale.z);
				}
			}
		} else {
			jt.transform.position = new Vector3 (jt.transform.position.x, jt.transform.position.y, 10);
			jt.transform.localScale = new Vector3 (jt.transform.localScale.x, 3, jt.transform.localScale.z);
		}

		if (camera.nameMouseJoint2 == nameUpdateJoint) { // Если имя объекта совпадает с тем, на который нажали мышкой, то
			camera.Xod2 = jt.transform.position.x;
			camera.Yod2 = jt.transform.position.y; 
			if (camera.mouseDownRight == 2) {
				jt.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
				//camera.check = true;
			}
			if (Input.GetButton ("Horizontal") && camera.mouseNumber == 16) {
				horiz = Input.GetAxis ("Horizontal");
				transform.Translate (new Vector3 (horiz, 0.0f, 0.0f));
			}
			if (Input.GetButton ("Vertical") && camera.mouseNumber == 16) {
				vertic = Input.GetAxis ("Vertical");
				transform.Translate (new Vector3 (0.0f, 0.0f, -vertic));
			}

			if (camera.mouseNumber == 16 && Input.GetButton ("Jump")) {
				ChangeScale (1);
				print ("Увеличение");
			}
			if (camera.mouseNumber == 17 && Input.GetButton ("Jump")) {
				ChangeScale (2);
				print ("Уменьшение");
			}
			camera.xJtPositionCamera2 = jt.transform.position.x;
			camera.yJtPositionCamera2 = jt.transform.position.y; 
		} 
		else { //Если Имя объекта не совпадает с тем, на который нажали
			Xjt = jt.transform.position.x;
			Yjt = jt.transform.position.y;
			if (camera.mouseDownRight == 2) {
				od = new Vector3 (camera.Xod2, camera.Yod2, 10); // Координаты мыши
				m = new Vector3 (camera.xJtPositionCamera2, camera.yJtPositionCamera2, 10);// Координата точки, за которую тянут
				l = od - m; // Величина этого перемещения
				if (l != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: "+ jt.name + " " + l.ToString());
				}
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op - l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse2 = camera.centerEllipse2 - l/31;
				jt.transform.position = on;
				ChangeColorJoint (4);
				l = new Vector3 (0, 0, 0);
			}
		}
		if (jt.transform.position.x != camera.xJtPositionCamera2 && jt.transform.position.x != camera.yJtPositionCamera2) 
			ChangeColorJoint (3);
		if ((camera.mouseNumber != 16 && camera.mouseNumber != 17 && camera.mouseNumber != 18) || camera.mouseNumber == 0)
			ChangeColorJoint(3);
		if (Input.GetMouseButtonUp (0) || Input.GetMouseButtonUp (1)) {
			camera.mouseDownLeft = 0;
			camera.mouseDownRight = 0;
		}
	}



	public void ChangeColorJoint(int i)
	{
		jt.GetComponent<Renderer>().material.color = jt.GetComponent<ScriptJointEllipse2>().col[i];
	}
	void OnMouseOver()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
		{
			camera.mouseNumber = 16;
			ChangeColorJoint(0);
			//Debug.Log("Pressed left click.");
			camera.mouseDownLeft = 6;
			camera.nameMouseJoint2 = jt.name;
		}
		if (Input.GetMouseButtonDown(1))
		{
			camera.mouseNumber = 17;
			ChangeColorJoint(1);
			//Debug.Log("Pressed right click.");
			camera.mouseDownRight = 2;
			camera.nameMouseJoint2 = jt.name;
		}
		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseNumber = 18;
			ChangeColorJoint(2);
			//Debug.Log("Pressed middle click1.");
		}
	}

	public void TextCoordinate(float Xcheck,float Ycheck)
	{
		GameObject tC = GameObject.Find("textCoordinate2");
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
		if (camera.AngleCoordinateBefore2 != camera.AngleCoordinateAfter2) { 
			//Debug.Log ("Не равны");
			if (jt.name == "JointEllipse20") {
				jt.transform.position = camera.AngleCoordinateBefore2;
				Xcheck = camera.CoordinateAfter2 [0];
				Ycheck = camera.CoordinateAfter2 [1];
				TextCoordinate (Xcheck, Ycheck);
			} else {
				Xjt = jt.transform.position.x;
				Yjt = jt.transform.position.y;
				Vector3 od = new Vector3 (camera.AngleCoordinateBefore2 [0], camera.AngleCoordinateBefore2 [1], 10); // Координаты мыши
				Vector3 m = new Vector3 (camera.AngleCoordinateAfter2 [0], camera.AngleCoordinateAfter2 [1], 10);// Координата точки, за которую тянут
				Vector3 l = od - m; // Величина этого перемещения
				op = new Vector3 (Xjt, Yjt, 10); // Координата точки, за которую НЕ тянут
				on = op + l; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse2 = camera.centerEllipse2 + l/31;
				jt.transform.position = on;
				l = new Vector3 (0, 0, 0);
			}
		}
	}

	public void TransformBasePointPosition ( ScriptCamera camera, InputFieldMain3 inputFieldMain21, InputFieldMain4 inputFieldMain22 )
	{

		if (jt.name == "JointEllipse20") { 
			camera.CoordinateBefore2 = jt.transform.position;

			if (startCheck == false) {
				if (inputFieldMain21.x2if == true) {
					jt.transform.position = new Vector3 (X2save, Ycheck, -1);
					//Debug.Log ("X= " + X2saveInDuring);
					inputFieldMain21.x2if = false;
				}
				if (inputFieldMain22.y2if == true) {
					jt.transform.position = new Vector3 (Xcheck, Y2save, -1);
					//Debug.Log ("Y=" + Y2saveInDuring);
					inputFieldMain22.y2if = false;
				}
			} else {
				jt.transform.position = new Vector3 (X2save, Y2save, -1);
			}
			camera.CoordinateAfter2 = jt.transform.position;
			Xcheck = camera.CoordinateAfter2 [0];
			Ycheck = camera.CoordinateAfter2 [1];
			TextCoordinate (Xcheck, Ycheck);
		}
		else{
			//Debug.Log ("Имя " + jt.name);
			if (camera.CoordinateAfter2 [0] != camera.CoordinateBefore2 [0] || camera.CoordinateAfter2 [1] != camera.CoordinateBefore2 [1]) {
				//Debug.Log ("Меняем положение " + jt.name);
				Vector3 ifOd = new Vector3 (camera.CoordinateBefore2 [0], camera.CoordinateBefore2 [1], 10); // Координаты мыши
				Vector3 ifm = new Vector3 (camera.CoordinateAfter2 [0], camera.CoordinateAfter2 [1], 10);// Координата точки, за которую тянут
				Vector3 ifl = ifOd - ifm; // Величина этого перемещения
				if (ifl != new Vector3 (0, 0, 0)) {
					//Debug.Log ("Двигается в направлении: " + jt.name + " " + ifl.ToString ());
				}
				Vector3 ifop = new Vector3 (jt.transform.position.x, jt.transform.position.y, 10); // Координата точки, за которую НЕ тянут
				Vector3 ifon = ifop - ifl; // Перетягиваем эту точку в том же направлении
				camera.centerEllipse2 = camera.centerEllipse2 - ifl/31;
				jt.transform.position = ifon;
				ifl = new Vector3 (0, 0, 0);
			}
		}
	}
}
