using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class mainCamera : MonoBehaviour
{
	public Camera cam_holder;
	public Vector3 cB; 
	public Vector3 cA;
	public Vector3 mB;
	public Vector3 mA;
	public Vector3 l;
	public float xMouseBefore, yMouseBefore; 
	public float xMouseAfter, yMouseAfter; 

	void Start()
	{
	}

	void FixedUpdate () {
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		xMouseBefore = camera.Xmouse;
		yMouseBefore = camera.Ymouse;
		
	}
		
	void Update()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();

		float input = Input.GetAxis("Mouse ScrollWheel");
		if (input != 0) //если крутится колесико мыши
		{
				cam_holder.orthographicSize -= input*100;
		}

		if (Input.GetMouseButtonDown(2))
		{
			camera.mouseDownWheel = 666;
		}

		xMouseAfter = camera.Xmouse;
		yMouseAfter = camera.Ymouse;

		if (camera.mouseDownWheel == 666) {//Перемещаем объект с помощью мыши
				cB = cam_holder.transform.position; 
				mB = new Vector3 (xMouseBefore, yMouseBefore, -100);
				mA = new Vector3 (xMouseAfter, yMouseAfter, -100);// Координата точки, за которую тянут
				l = mB - mA; // Величина этого перемещения
				cA = cB + l;
				cam_holder.transform.position = cA;
		}
	}

	/*void OnMouseUp()
	{
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		if (Input.GetMouseButtonUp (2)) {
			camera.mouseDownWheel = 0;
		}
	}*/
}