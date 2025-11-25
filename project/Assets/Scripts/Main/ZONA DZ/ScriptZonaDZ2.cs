using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptZonaDZ2 : MonoBehaviour {

	public Color[] col;
	public ScriptZonaDZ2 dz2;
	private float horiz;
	private float vertic;
	public float Xcheck,Ycheck;
	public Vector2 Coordinate;
	private Vector3 tmpMousePosition;
	public MeshCollider zonaDZCollider2;
	public int tg4;

	void Start()
	{		
		int tg2Save = PlayerPrefs.GetInt("tg2Number");
		float K2save = PlayerPrefs.GetFloat("K2");
		if (tg2Save == 6) {
			dz2.transform.eulerAngles = new Vector3 (90, 0, 0);
			dz2.transform.localScale = new Vector3(transform.localScale.x*K2save, transform.localScale.y, transform.localScale.z*K2save);
		}

		else
			dz2.transform.localScale = new Vector3(transform.localScale.x*K2save, transform.localScale.y*K2save, transform.localScale.z);
	}

	void Update()
	{

		GameObject ifm21 = GameObject.Find("InputFieldMain3");
		InputFieldMain3 inputFieldMain21 = ifm21.GetComponent<InputFieldMain3>();

		GameObject ifm22 = GameObject.Find("InputFieldMain4");
		InputFieldMain4 inputFieldMain22 = ifm22.GetComponent<InputFieldMain4>();

		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		Vector2 Coordinate = dz2.transform.position;
		Xcheck = Coordinate [0];
		Ycheck = Coordinate [1];
		TextCoordinate(Xcheck, Ycheck);
		if (tmpMousePosition != Input.mousePosition)
		{
			tmpMousePosition = Input.mousePosition;
			if (camera.mouseDownLeft == 3) {
				dz2.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
			}
		}
		if (inputFieldMain21.x2if == true) 
		{
			float X2saveInDuring = PlayerPrefs.GetFloat ("X2inDuring");
			dz2.transform.position = new Vector3 (X2saveInDuring, Ycheck, -1);
			Debug.Log ("X=" + X2saveInDuring);
			inputFieldMain21.x2if = false;
		}
		if (inputFieldMain22.y2if == true) 
		{
			float Y2saveInDuring = PlayerPrefs.GetFloat ("Y2inDuring");
			dz2.transform.position = new Vector3(Xcheck, Y2saveInDuring, -1);
			Debug.Log("Y="+ Y2saveInDuring);
			inputFieldMain22.y2if = false;
		}
		if (Input.GetButton("Horizontal") && camera.mouseNumber == 7)
		{
			horiz = Input.GetAxis("Horizontal") / 10;
			ChangePositionButton2 (0, horiz);
		}
		if (Input.GetButton("Vertical") && camera.mouseNumber == 7)
		{
			vertic = Input.GetAxis("Vertical") / 10;
			ChangePositionButton2 (vertic, 0);
		}
		if (camera.mouseNumber == 7 && Input.GetButton("Jump"))
		{
			ChangeScale2 (1);
			print("Увеличение");
		}
		if (camera.mouseNumber == 8 && Input.GetButton("Jump"))
		{
			ChangeScale2 (2);
			print("Уменьшение");
		}
		if ((camera.mouseNumber != 7 && camera.mouseNumber != 8)|| camera.mouseNumber == 0) 
		{
			ChangeColorZonaDZ2(3);
		}

		if (tg4 == 2 || tg4 == 4) {
			zonaDZCollider2.enabled = true;
		}
		else
			zonaDZCollider2.enabled = false;
	}
	public void ChangeColorZonaDZ2(int i)
	{
		dz2.GetComponent<Renderer>().material.color = dz2.GetComponent<ScriptZonaDZ2>().col[i];
	}
	void OnMouseOver()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
		{
			camera.mouseNumber = 7;
			ChangeColorZonaDZ2(0);
			Debug.Log("ZonaDZ2. Левая клавиша");
			camera.mouseDownLeft = 3;
		}
		if (Input.GetMouseButtonDown(1))//При нажатии правой кнопкой мыши
		{
			camera.mouseNumber = 8;
			ChangeColorZonaDZ2(1);
			Debug.Log("ZonaDZ2. Правая клавиша");
		}
		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseNumber = 9;
			ChangeColorZonaDZ2(2);
			Debug.Log("ZonaDZ2. Колесико2");
		}
	}
	void OnMouseUp()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		camera.mouseDownLeft = 0;
	}
	public void TextCoordinate(float Xcheck,float Ycheck)
	{
		GameObject tC = GameObject.Find("textCoordinate2");
		Text coor = tC.GetComponent<Text>();
		coor.text = "Текущее положение:\n"+"X = "+Xcheck+"       Y = "+Ycheck;
	}
	public void ChangeScale2 (int i)
	{
		int tg2Save = PlayerPrefs.GetInt ("tg2Number");
		if (i == 1) 
		{
			if (tg2Save == 6)
				dz2.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz2.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
		else
		{
			if (tg2Save == 6)
				dz2.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz2.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
	}
	public void ChangePositionButton2 (float vertic,float horiz)
	{
		int tg2Save = PlayerPrefs.GetInt ("tg2Number");
		{
			if (tg2Save == 6)
				transform.Translate (new Vector3 (horiz, 0.0f, -vertic));
			else
				transform.Translate (new Vector3 (horiz, vertic, 0.0f));
		}
	}
}
