using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour 
	{
		//public List<Vector2> clicks = new List<Vector2>();
		public float Xmouse,Ymouse;
		//public Vector2 Coordinate;

		// Update is called once per frame
		void Update ()
		{
		//Vector3 p = new Vector3();
		Camera  c = Camera.main;
		Event   e = Event.current;
		Vector2 mousePos = new Vector2();


		//p = c.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, c.nearClipPlane));
		if (Input.GetMouseButtonDown (0))
			//clicks.Add (Input.mousePosition);
			//Vector2 Coordinate = Input.mousePosition;
			Xmouse = Input.mousePosition.x;
			Ymouse = Input.mousePosition.y;
			TextCoordinate(Xmouse, Ymouse);
			mousePos.x = e.mousePosition.x;
			mousePos.y = c.pixelHeight - e.mousePosition.y;
			Debug.Log (mousePos);
		}
	public void TextCoordinate(float Xmouse,float Ymouse)
	{
		GameObject tC = GameObject.Find("textCoordinate4");
		Text coor = tC.GetComponent<Text>();
		coor.text = "Текущее положение:\n"+"X = "+Xmouse+"       Y = "+Ymouse;
	}

	}
