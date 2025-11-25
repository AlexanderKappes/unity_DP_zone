using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScriptCamera : MonoBehaviour {
    public int mouseNumber = 0;
	public float Xmouse,Ymouse; //Координат положения мыши
	public int mouseDownLeft;// Номер объекта, на котором зажали левую кнопку мыши
	public int mouseDownRight;// Номер объекта, на котором зажали правую кнопку мыши
	public string namemouse;// Имя объекта в соответствии с клавишей, на который нажали мышью
	public float xKzPositionCamera,yKzPositionCamera;

	public string nameMouseJoint1;
	public float xJtPositionCamera1,yJtPositionCamera1;
	public float Xod1, Yod1;
	public string nameBaseJoint1;
	public Vector3 CoordinateBefore1;
	public Vector3 CoordinateAfter1;

	public Vector3 AngleCoordinateBefore1;
	public Vector3 AngleCoordinateAfter1;

	public Vector3 AngleCoordinateBefore2;
	public Vector3 AngleCoordinateAfter2;

	public Vector3 AngleCoordinateBefore3;
	public Vector3 AngleCoordinateAfter3;

	public string nameMouseJoint2;
	public float xJtPositionCamera2,yJtPositionCamera2;
	public float Xod2, Yod2;
	public string nameBaseJoint2;
	public Vector3 CoordinateBefore2;
	public Vector3 CoordinateAfter2;

	public string nameMouseJoint3;
	public float xJtPositionCamera3,yJtPositionCamera3;
	public float Xod3, Yod3;
	public string nameBaseJoint3;
	public Vector3 CoordinateBefore3;
	public Vector3 CoordinateAfter3;

	public Vector3 centerEllipse1;
	public Vector3 centerEllipse2;
	public Vector3 centerEllipse3;

	public bool crossKZ1;
	public bool crossKZ2;
	public bool crossKZ3;

	public int tg4;

	public Vector3 centerCircle1;
	public Vector3 centerCircle2;
	public Vector3 centerCircle3;

	public int mouseDownWheel;

	public int k;
	public int kw;
	public int dSize;
	public int yMax;
	public int yMin;
	public int xMax;
	public int xMin;
	public float frameWidth;
	public float axisWidth;
	public float webWidth;
	public float lineWidth;

	public GameObject panelTwo;
	public GameObject panelThree;

	public float jtSize;

	public int buttonCounter;

    void Start()//// Функция срабатывает 1 раз при создании объекта
    {

    }
	void OnGUI()
	{
		Vector3 p = new Vector3();
		Camera  c = Camera.main;
		Event   e = Event.current;
	 	Vector2 mousePos = new Vector2();

		mousePos.x = e.mousePosition.x;
		mousePos.y = c.pixelHeight - e.mousePosition.y;

		p = c.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, c.nearClipPlane));
		Xmouse = p.x;
		Ymouse = p.y;
	}
    void Update()// Т.к. в этом методе, то все будет обновляться
    {
		//if (Xod != xJtPositionCamera || Yod != yJtPositionCamera)
		//	check = true;
		if (Input.GetMouseButtonDown (0) || Input.GetMouseButtonDown (1)) { 
			RaycastHit hit;
			Ray ray = Camera.main.ScreenPointToRay (Input.mousePosition);
			if (Physics.Raycast (ray, out hit)) {
				//Debug.Log ("Объект " +  hit.rigidbody.gameObject.name); 

			} else {
				//Debug.Log ("Пустота");
				mouseNumber = 0;
			}
		}
		if (Input.GetMouseButtonUp (0) || Input.GetMouseButtonUp (1) || Input.GetMouseButtonUp (2)) {
			mouseDownLeft = 0;
			mouseDownRight = 0;
			mouseDownWheel = 0;
		}
    }

	public void TextCross(int cross)
	{
		GameObject tC1 = GameObject.Find("textCross1");
		Text coor1 = tC1.GetComponent<Text>();

		GameObject tC2 = GameObject.Find("textCross2");
		Text coor2 = tC2.GetComponent<Text>();

		GameObject tC3 = GameObject.Find("textCross3");
		Text coor3 = tC3.GetComponent<Text>();

		switch (cross)
		{
		case 1:
			coor1.text = "Пересечение с ZonaDZ";
			break;
		case 2:
			coor2.text = "Пересечение с ZonaDZ2" ;
			break;
		case 3:
			coor3.text = "Пересечение с ZonaDZ3" ;
			break;
		case 4:
			coor1.text = "" ;
			coor2.text = "" ;
			coor3.text = "" ;
			break;
		}
	}

	public void ClickExitMainButton()
	{
		PlayerPrefs.DeleteAll ();//Очистка сохраненных переменных перед выходом
		Application.Quit();
	}
	public void ClickMenuMainButton()
	{
		SceneManager.LoadScene("FirstScene");
	}

	public void ClickActivatePanel2Button(){

		if (buttonCounter % 2 == 0) 
			panelTwo.SetActive (false);
		else
			panelTwo.SetActive (true);
		
		buttonCounter++;
	}

	public void ClickButtonScalePanel(){

		if (buttonCounter % 2 == 0) 
			panelThree.SetActive (true);
		else
			panelThree.SetActive (false);

		buttonCounter++;
	}
}