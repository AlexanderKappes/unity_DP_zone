using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptKZ : MonoBehaviour {

    public ScriptKZ kz;
    public Color[] col;
    private float horiz;
    private float vertic;
    public float Xkz, Ykz;
	public int cross;
	private Vector3 tmpMousePosition;
	public Color setColor;
	public Renderer rend;
	public string nameupdate;
	private Vector3 rayCastOrigin;
	public int target = 0;
	public LineRenderer vector;
	public LineRenderer arrow;

	public bool all;
	public bool notAll;

	public bool crossBool1;
	public bool crossBool2;

	public int crossNumber;

	public float inF1;
	public float inF2;
	public float inF3;
	public float inF4;

	public MeshCollider collider1;
	public MeshCollider collider2;
	public MeshCollider collider3;

	public int i16;
	public int i17;
	public int i18;
	public int i19;

	public int tgBefore;
	public int tgAfter;
	public int tg4;

	public bool check;

    void Start()
    {
		kz.transform.eulerAngles= new Vector3 (90,0,0);
		crossNumber = 0;

		crossBool1 = false;//Булевые условия проверки срабатывания триггера
		crossBool2 = false;// С включенным convex и отключенным

		collider1 = ChangeCollider (1);// Выбор коллайдера из тех, что находятся на поле
		collider2 = ChangeCollider (2);
		collider3 = ChangeCollider (3);

		GameObject goempty = GameObject.Find("EmptyObject");
		ScriptEmpty empty = goempty.GetComponent<ScriptEmpty>();

		GetSavedComponent ();
		IFChangeScale (empty.Zabs, inF1, 0, 10, false);//0-10 - объекты, которые должны попадать в первую зону
		IFChangeScale (empty.Zabs, inF2, 10, 14, false);//10-14 - объекты, которые должны попадать в вторую зону
		IFChangeScale (empty.Zabs, inF3, 14, 22, false);//14-24 - объекты, которые должны попадать в третью зону
		IFChangeScale (empty.Zabs, inF4, 22, 26, false);//14-24 - объекты, которые должны попадать в третью зону

    }

	void FixedUpdate () {

		if (crossNumber % 2 == 0) {//если номер кадра четный, то отключаем convex
			collider1.convex = false;
			collider2.convex = false;
			collider3.convex = false;
		} else {//если номер кадра нечетный, то отключаем convex
			collider1.convex = true;
			collider2.convex = true;
			collider3.convex = true;
		}
	}

    void Update()
    {

		GameObject goempty = GameObject.Find("EmptyObject");
		ScriptEmpty empty = goempty.GetComponent<ScriptEmpty>();

		tgBefore = tg4;
		
		GetSavedComponent ();

		tgAfter = tg4;

		//Изменение размера объекта KZ в зависимости от выбранного тоггла
		if (i16 == 1  && inF1 != 0)
			IFChangeScale (empty.Zabs, inF1, 0, 10, false);//0-10 - объекты, которые должны попадать в первую зону
		
		if (i17 == 1 && inF2 != 0)
			IFChangeScale (empty.Zabs, inF2, 10, 14, false);//10-14 - объекты, которые должны попадать в вторую зону
		
		if (i18 == 1 && inF3 != 0)
			IFChangeScale (empty.Zabs, inF3, 14, 22, false);//14-22 - объекты, которые должны попадать в третью зону

		if (i19 == 1 && inF4 != 0)
			IFChangeScale (empty.Zabs, inF4, 22, 26, false);//22-26 - объекты, которые должны попадать в третью зону

		IFChangeScale (empty.ZabsLoad, 1.1f, 0, 5, true);//- объекты, которые должны попадать в третью зону

		nameupdate = kz.name;

		if (tg4 != 4) {//Если выбран коллайдер первой зоны, то автоматически откючаются пересечения со второй и третей
			if (tg4 == 1 && (cross == 2 || cross == 3)) {
				cross = 4;
			}

			if (tg4 == 2 && (cross == 1 || cross == 3)) {
				cross = 4;
			}

			if (tg4 == 3 && (cross == 1 || cross == 2)) {
				cross = 4;
			}
		}

		if (crossNumber % 2 == 0)
			CrossZonaDZallOrNotAll (1);
		else
			CrossZonaDZallOrNotAll (2);

		crossNumber++;

		/*GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		if (camera.namemouse == nameupdate) {	
				if (camera.mouseDownLeft == 1) {//Перемещаем объект с помощью мыши
					kz.transform.position = new Vector3 (camera.Xmouse, camera.Ymouse, -1);
				}
			if (Input.GetButton ("Horizontal") && camera.mouseNumber == 2) {
				horiz = Input.GetAxis ("Horizontal");
				transform.Translate (new Vector3 (horiz, 0.0f, 0.0f));
			}
			if (Input.GetButton ("Vertical") && camera.mouseNumber == 2) {
				vertic = Input.GetAxis ("Vertical");
				transform.Translate (new Vector3 (0.0f, 0.0f, -vertic));
			}
			if (camera.mouseNumber == 2 && Input.GetButton ("Jump")) {
				kz.transform.localScale += new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
				print ("Увеличение");
			}
			if (camera.mouseNumber == 4 && Input.GetButton ("Jump")) {
				kz.transform.localScale -= new Vector3 (transform.localScale.x * 0.1f, 0, transform.localScale.z * 0.1f);
				print ("Уменьшение");
			}
			camera.xKzPositionCamera = kz.transform.position.x;
			camera.yKzPositionCamera = kz.transform.position.y; 
		}*/
		Xkz = kz.transform.position.x;
		Ykz = kz.transform.position.y;

		if ((crossNumber + 1) % 3 == 0) {//если номер кадра кратен трем => выбираем цвет объекта в зависимости от его положения относильно зоны ДЗ
			if (crossBool2 == true && crossBool1 == false)
			{
				ChangeColorKZinTransperent(255f, 255f, 0f, 255f);//Желтый, если только один раз
				check = false;
			}

			if (crossBool2 == true && crossBool1 == true)
			{
				ChangeColorKZinTransperent(0f, 0f, 0f, 0f);//Прозрачный, если два раза
				check = true;
			}

			if (crossBool2 == false && crossBool1 == false ) {
				cross = 4;
				check = true;
			}

			crossBool1 = false;
			crossBool2 = false;

		}

		vector = GetComponent<LineRenderer>();

		Vector3 begin = new Vector3 (0, 0,-1);//Отрисовка линии, соеденяющей объект КЗ и начало координат
		Vector3 end = new Vector3 (Xkz,Ykz,-1);
		vector.SetPosition (0, begin);
		vector.SetPosition (1, end);

		//Arrow (Xkz, Ykz);
		if (cross == 4 && ((crossNumber + 1) % 3 == 0) && check == true) {
			ChangeColorKZinTransperent (255f, 0f, 0f, 255f);
		}
		/*
		//Если объект ни с кем не пересекает и на него не нажали мышкой, то возвращаем ему красный цвет
		if (Xkz != camera.xKzPositionCamera && Ykz != camera.yKzPositionCamera)
			ChangeColorKZinTransperent (255f, 0f, 0f, 255f);
		//Если мышкой нажали на другой объект, то возвращаем ему красный цвет
		if ((camera.mouseNumber != 2 && camera.mouseNumber != 4 && camera.mouseNumber != 6) || camera.mouseNumber == 0)
			ChangeColorKZinTransperent (255f, 0f, 0f, 255f);
		*/
    }

	public void GetSavedComponent (){
		inF1 = PlayerPrefs.GetFloat("inputFieldKch1");
		inF2 = PlayerPrefs.GetFloat("inputFieldKch2");
		inF3 = PlayerPrefs.GetFloat("inputFieldKch3");
		inF4 = PlayerPrefs.GetFloat("inputFieldKch4");
		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		i16 = PlayerPrefs.GetInt("i16");
		i17 = PlayerPrefs.GetInt("i17");
		i18 = PlayerPrefs.GetInt("i18");
		i19 = PlayerPrefs.GetInt("i19");
	}

	void OnTriggerEnter(Collider other)//Определяем, с какой зоной пересекся объект КЗ
	{

		if (other.tag != "KZ" && other.tag != "Joint") {
			switch (other.tag)
			{
			case "ZonaDZ":
				cross = 1;
				break;
			case "ZonaDZ2":
				cross = 2;
				break;
			case "ZonaDZ3":
				cross = 3;
				break;
			}
		}			
	}
	void OnTriggerExit(Collider other) 
	{
		if  (other.tag != "KZ" && other.tag != "Joint")
			cross = 4;
	}

	public void ChangeColorKZinTransperent(float x, float y, float z, float a)// Изменяем цвет объекта
	{
		rend = GetComponent<Renderer>();
		setColor = new Color (x, y, z, a);
		rend.material.color = setColor;
	}

   /* void OnMouseOver()
    {
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		if (Input.GetMouseButtonDown(0))
        {
            camera.mouseNumber = 2;
			ChangeColorKZinTransperent(255f, 255f, 0f, 255f);
			camera.mouseDownLeft = 1;
			camera.namemouse = kz.name;
        }
        if (Input.GetMouseButtonDown(1))
        { //При нажатии правой кнопкой мыши
			camera.mouseNumber = 4;
			ChangeColorKZinTransperent(255f, 0f, 255f, 255f);
        }
        if (Input.GetMouseButtonDown(2))
        {
            camera.mouseNumber = 6;
			ChangeColorKZinTransperent(255f, 131f, 0f, 255f);
        }
    }

	void OnMouseUp()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		camera.mouseDownLeft = 0;
	}*/
		
	/*public void Arrow( float Xkz, float Ykz) {
		arrow.numPositions = 2;

		Vector3 begin = new Vector3 ( Xkz, Ykz, -1);
		Vector3 end = new Vector3 (Xkz - 20, Ykz - 20, -1);

		arrow.SetPosition (0, begin);
		arrow.SetPosition (1, end);

		arrow.startWidth = 0;
		arrow.endWidth = 20;
	}*/ //Попытка отрисовать стрелку с помощью второго lineRenderer

	public void IFChangeScale (float [] zAbs, float Kch, int a, int b, bool loadBool)
	{
		if (loadBool == false) {
			for (int i = a; i < b; i++) {				
				float R = zAbs [i] * (Kch - 1);
				if (kz.name == "KZ" + i.ToString ())
					kz.transform.localScale = new Vector3 (R * 2, transform.localScale.y, R * 2);
			}
		}

		if (loadBool == true) {
			for (int i = a; i < b; i++) {				
				float R = zAbs [i] * Mathf.Abs ((Kch - 1));
				if (kz.name == "Load" + i.ToString ())
					kz.transform.localScale = new Vector3 (R * 2, transform.localScale.y, R * 2);
			}
		}
	}

	public void CrossZonaDZallOrNotAll (int a)
	{
		if (a == 1) {
			if (cross == 1 || cross == 2 || cross == 3) {
				crossBool1 = true;
			}
		}

		if (a == 2) {
			if (cross == 1 || cross == 2 || cross == 3) {
				crossBool2 = true;
			}
		}
	}

	public MeshCollider ChangeCollider( int a)
	{

		int tg1Save = PlayerPrefs.GetInt("tg1Number");
		int tg2Save = PlayerPrefs.GetInt("tg2Number");
		int tg3Save = PlayerPrefs.GetInt("tg3Number");

		if (a == 1) {
			// ПЕРВАЯ СТУПЕНЬ
			switch (tg1Save) {
			case 1: //круг
				//GameObject goZonDZ = GameObject.Find ("ZonaDZ");
				//ScriptZonaDZ zonaDZ = goZonDZ.GetComponent<ScriptZonaDZ> ();
				GameObject goLineCircle1 = GameObject.Find ("LineCircle1");
				LineCircle1 lineCircle1 = goLineCircle1.GetComponent<LineCircle1> ();
				return lineCircle1.meshCollider;
			case 2: //Эллипс LineIllipse
				GameObject goLineEllipse1 = GameObject.Find ("LineEllipse1");
				LineEllipse1 lineEllipse1 = goLineEllipse1.GetComponent<LineEllipse1> ();
				return lineEllipse1.meshCollider;
			case 3: //Пятиугольник Line3
				GameObject goLine13 = GameObject.Find ("Line13");
				Line13 line13 = goLine13.GetComponent<Line13> ();
				return line13.meshCollider;
			case 4: //Четырехугольник Line 1
				GameObject goLine11 = GameObject.Find ("Line11");
				Line11 line11 = goLine11.GetComponent<Line11> ();
				return line11.meshCollider;
			case 5: //Треугольник
				GameObject goLine12 = GameObject.Find ("Line12");
				Line12 line12 = goLine12.GetComponent<Line12> ();
				return line12.meshCollider;
			}
		}

		if (a == 2) {
			// ВТОРАЯ СТУПЕНЬ
			switch (tg2Save) {
			case 6: //круг
				/*GameObject goZonDZ2 = GameObject.Find ("ZonaDZ2");
				ScriptZonaDZ2 zonaDZ2 = goZonDZ2.GetComponent<ScriptZonaDZ2> ();
				return zonaDZ2.zonaDZCollider2;*/
				GameObject goLineCircle2 = GameObject.Find ("LineCircle2");
				LineCircle2 lineCircle2 = goLineCircle2.GetComponent<LineCircle2> ();
				return lineCircle2.meshCollider;
			case 7: //Эллипс LineIllipse
				GameObject goLineEllipse2 = GameObject.Find ("LineEllipse2");
				LineEllipse2 lineEllipse2 = goLineEllipse2.GetComponent<LineEllipse2> ();
				return lineEllipse2.meshCollider;
			case 8: //Пятиугольник Line3
				GameObject goLine23 = GameObject.Find ("Line23");
				Line23 line23 = goLine23.GetComponent<Line23> ();
				return line23.meshCollider;
			case 9: //Четырехугольник Line 1
				GameObject goLine21 = GameObject.Find ("Line21");
				Line21 line21 = goLine21.GetComponent<Line21> ();
				return line21.meshCollider;
			case 10: //Треугольник
				GameObject goLine22 = GameObject.Find ("Line22");
				Line22 line22 = goLine22.GetComponent<Line22> ();
				return line22.meshCollider;
			}
		}

		if ( a == 3) {
			// ТРЕТЬЯ СТУПЕНЬ
			switch (tg3Save)
			{
			case 11: //круг
				/*GameObject goZonDZ3 = GameObject.Find("ZonaDZ3");
				ScriptZonaDZ3 zonaDZ3 = goZonDZ3.GetComponent<ScriptZonaDZ3>();
				return zonaDZ3.zonaDZCollider3;*/
				GameObject goLineCircle3 = GameObject.Find ("LineCircle3");
				LineCircle3 lineCircle3 = goLineCircle3.GetComponent<LineCircle3> ();
				return lineCircle3.meshCollider;
			case 12: //Эллипс LineIllipse
				GameObject goLineEllipse3 = GameObject.Find("LineEllipse3");
				LineEllipse3 lineEllipse3 = goLineEllipse3.GetComponent<LineEllipse3>();
				return lineEllipse3.meshCollider;
			case 13: //Пятиугольник Line3
				GameObject goLine33 = GameObject.Find ("Line33");
				Line33 line33 = goLine33.GetComponent<Line33> ();
				return line33.meshCollider;
			case 14: //Четырехугольник Line 1
				GameObject goLine31 = GameObject.Find("Line31");
				Line31 line31 = goLine31.GetComponent<Line31>();
				return line31.meshCollider;
			case 15: //Треугольник
				GameObject goLine32 = GameObject.Find("Line32");
				Line32 line32 = goLine32.GetComponent<Line32>();
				return line32.meshCollider;
			}
		}
		return null;
	}
}
