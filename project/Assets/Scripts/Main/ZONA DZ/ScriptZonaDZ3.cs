using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptZonaDZ3 : MonoBehaviour {

	public Color[] col;
	public ScriptZonaDZ3 dz3;
	private float horiz;
	private float vertic;
	public float Xcheck,Ycheck;
	public Vector2 Coordinate;
	private Vector3 tmpMousePosition;
	public MeshCollider zonaDZCollider3;
	public int tg4;

	void Start()
	{
		int tg3Save = PlayerPrefs.GetInt("tg3Number");
		float K3save = PlayerPrefs.GetFloat("K3");
		if (tg3Save == 11) {
			dz3.transform.eulerAngles = new Vector3 (90, 0, 0);
			dz3.transform.localScale = new Vector3(transform.localScale.x*K3save, transform.localScale.y, transform.localScale.z*K3save);
		}
		else
			dz3.transform.localScale = new Vector3(transform.localScale.x*K3save, transform.localScale.y*K3save, transform.localScale.z);
	}
	// Update is called once per frame
	void Update()
	{

		GameObject ifm31 = GameObject.Find("InputFieldMain5");
		InputFieldMain5 inputFieldMain31 = ifm31.GetComponent<InputFieldMain5>();

		GameObject ifm32 = GameObject.Find("InputFieldMain6");
		InputFieldMain6 inputFieldMain32 = ifm32.GetComponent<InputFieldMain6>();

		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		Vector2 Coordinate = dz3.transform.position;
		Xcheck = Coordinate [0];
		Ycheck = Coordinate [1];
		TextCoordinate(Xcheck, Ycheck);
		if (tmpMousePosition != Input.mousePosition)
		{
			tmpMousePosition = Input.mousePosition;
			if (camera.mouseDownLeft == 4) {
				dz3.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
			}
		}
		if (inputFieldMain31.x3if == true) 
		{
			float X3saveInDuring = PlayerPrefs.GetFloat ("X3inDuring");
			dz3.transform.position = new Vector3 (X3saveInDuring, Ycheck, -1);
			Debug.Log ("X=" + X3saveInDuring);
			inputFieldMain31.x3if = false;
		}
		if (inputFieldMain32.y3if == true) 
		{
			float Y3saveInDuring = PlayerPrefs.GetFloat ("Y3inDuring");
			dz3.transform.position = new Vector3(Xcheck, Y3saveInDuring, -1);
			Debug.Log("Y="+ Y3saveInDuring);
			inputFieldMain32.y3if = false;
		}
		if (Input.GetButton("Horizontal") && camera.mouseNumber == 10)
		{
			horiz = Input.GetAxis("Horizontal") / 10;
			ChangePositionButton3 (0, horiz);
		}
		if (Input.GetButton("Vertical") && camera.mouseNumber == 10)
		{
			vertic = Input.GetAxis("Vertical") / 10;
			ChangePositionButton3 (vertic, 0);
		}
		if (camera.mouseNumber == 10 && Input.GetButton("Jump"))
		{
			ChangeScale3 (1);
			print("Увеличение");
		}
		if (camera.mouseNumber == 11 && Input.GetButton("Jump"))
		{
			ChangeScale3 (2);
			print("Уменьшение");
		}
		if ((camera.mouseNumber != 10 && camera.mouseNumber != 11)|| camera.mouseNumber == 0) 
		{
			ChangeColorZonaDZ3(3);
		}

		if (tg4 == 3 || tg4 == 4) {
			zonaDZCollider3.enabled = true;
		}
		else
			zonaDZCollider3.enabled = false;
	}
	public void ChangeColorZonaDZ3(int i)
	{
		dz3.GetComponent<Renderer>().material.color = dz3.GetComponent<ScriptZonaDZ3>().col[i];
	}
	void OnMouseOver()
	{

		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
		{
			camera.mouseNumber = 10;
			ChangeColorZonaDZ3(0);
			Debug.Log("ZonaDZ3. Левая клавиша");
			camera.mouseDownLeft = 4;
		}
		if (Input.GetMouseButtonDown(1))//При нажатии правой кнопкой мыши
		{
			camera.mouseNumber = 11;
			ChangeColorZonaDZ3(1);
			Debug.Log("ZonaDZ3. Правая клавиша");
		}
		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseNumber = 12;
			ChangeColorZonaDZ3(2);
			Debug.Log("ZonaDZ3. Колесико3");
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
		GameObject tC = GameObject.Find("textCoordinate3");
		Text coor = tC.GetComponent<Text>();
		coor.text = "Текущее положение:\n"+"X = "+Xcheck+"       Y = "+Ycheck;
	}
	public void ChangeScale3 (int i)
	{
		int tg3Save = PlayerPrefs.GetInt ("tg3Number");
		if (i == 1) 
		{
			if (tg3Save == 11)
				dz3.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz3.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
		else
		{
			if (tg3Save == 11)
				dz3.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz3.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
	}
	public void ChangePositionButton3 (float vertic,float horiz)
	{
		int tg3Save = PlayerPrefs.GetInt ("tg3Number");
		{
			if (tg3Save == 11)
				transform.Translate (new Vector3 (horiz, 0.0f, -vertic));
			else
				transform.Translate (new Vector3 (horiz, vertic, 0.0f));
		}
	}
}
