using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptZonaDZ : MonoBehaviour {

    public Color[] col;
    public ScriptZonaDZ dz;
    private float horiz;
    private float vertic;
	public float Xcheck,Ycheck;
	public Vector2 Coordinate;
	private Vector3 tmpMousePosition;
	public MeshCollider zonaDZCollider;
	public int tg4;

    void Start()
    {
		int tg1Save = PlayerPrefs.GetInt("tg1Number");
		if (tg1Save == 1) {
			dz.transform.eulerAngles = new Vector3 (90, 0, 0);
		}
    }
    // Update is called once per frame
    void Update()
    {

		GameObject ifm11 = GameObject.Find("InputFieldMain1");
		InputFieldMain1 inputFieldMain11 = ifm11.GetComponent<InputFieldMain1>();

		GameObject ifm12 = GameObject.Find("InputFieldMain2");
		InputFieldMain2 inputFieldMain12 = ifm12.GetComponent<InputFieldMain2>();

		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		Vector2 Coordinate = dz.transform.position;
		Xcheck = Coordinate [0];
		Ycheck = Coordinate [1];
        TextCoordinate(Xcheck, Ycheck);
		if (tmpMousePosition != Input.mousePosition)
		{
			tmpMousePosition = Input.mousePosition;
			if (camera.mouseDownLeft == 2) {
				dz.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
			}
		}
        if (inputFieldMain11.x1if == true) 
		{
			float X1saveInDuring = PlayerPrefs.GetFloat ("X1inDuring");
			dz.transform.position = new Vector3 (X1saveInDuring, Ycheck, -1);
			Debug.Log ("X=" + X1saveInDuring);
			inputFieldMain11.x1if = false;
		}
		if (inputFieldMain12.y1if == true) 
		{
			float Y1saveInDuring = PlayerPrefs.GetFloat ("Y1inDuring");
            dz.transform.position = new Vector3(Xcheck, Y1saveInDuring, -1);
            Debug.Log("Y="+ Y1saveInDuring);
            inputFieldMain12.y1if = false;
		}
        if (Input.GetButton("Horizontal") && camera.mouseNumber == 1)
        {
            horiz = Input.GetAxis("Horizontal") / 10;
			ChangePositionButton (0, horiz);
        }
        if (Input.GetButton("Vertical") && camera.mouseNumber == 1)
        {
            vertic = Input.GetAxis("Vertical") / 10;
			ChangePositionButton (vertic, 0);
        }

		if (camera.mouseNumber == 1 && Input.GetButton("Jump"))
        {
			ChangeScale (1);
            print("Увеличение");
        }
        if (camera.mouseNumber == 3 && Input.GetButton("Jump"))
        {
			ChangeScale (2);
            print("Уменьшение");
        }
		if ((camera.mouseNumber != 1 && camera.mouseNumber != 3)|| camera.mouseNumber == 0) 
		{
			ChangeColorZonaDZ(3);
		}

		if (tg4 == 1 || tg4 == 4) {
			zonaDZCollider.enabled = true;
		}
		else
			zonaDZCollider.enabled = false;
    }
    public void ChangeColorZonaDZ(int i)
    {
        dz.GetComponent<Renderer>().material.color = dz.GetComponent<ScriptZonaDZ>().col[i];
    }
	void OnMouseOver()
    {
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

        if (Input.GetMouseButtonDown(0))
        {
            camera.mouseNumber = 1;
            ChangeColorZonaDZ(0);
            //print("ZonaDZ");
			camera.mouseDownLeft = 2;
        }
        if (Input.GetMouseButtonDown(1))//При нажатии правой кнопкой мыши
        {
            camera.mouseNumber = 3;
            ChangeColorZonaDZ(1);
        }
        if (Input.GetMouseButtonDown(2))
        {
            camera.mouseNumber = 5;
            ChangeColorZonaDZ(2);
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
        GameObject tC = GameObject.Find("textCoordinate1");
        Text coor = tC.GetComponent<Text>();
        coor.text = "Текущее положение:\n"+"X = "+Xcheck+"       Y = "+Ycheck;
    }
		public void ChangeScale (int i)
	{
		int tg1Save = PlayerPrefs.GetInt ("tg1Number");
		if (i == 1) 
		{
			if (tg1Save == 1)
				dz.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
		else
		{
			if (tg1Save == 1)
				dz.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
			else
				dz.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, transform.localScale.y * 0.1f, 0);
		}
	}
	public void ChangePositionButton (float vertic,float horiz)
	{
		int tg1Save = PlayerPrefs.GetInt ("tg1Number");
		{
			if (tg1Save == 1)
				transform.Translate (new Vector3 (horiz, 0.0f, -vertic));
			else
				transform.Translate (new Vector3 (horiz, vertic, 0.0f));
		}
	}
}
