using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEditor;
using System;

public class LineEllipse1 : MonoBehaviour {


	public LineEllipse1 lineEllipseObject;
	LineRenderer line;
	public MeshFilter mf;
	public MeshCollider meshCollider;
	public Color[] col;
	public int tg4;
	public Mesh NomeshCollider;

	void Start () {

	}

	void Update () {

		GameObject goCreateZonaDZ = GameObject.Find("CreateZonaDZ");
		ScriptCreateZonaDZ goCZ = goCreateZonaDZ.GetComponent<ScriptCreateZonaDZ>();

		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		line = GetComponent<LineRenderer>();
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		line.endWidth = camera.lineWidth;
		line.startWidth = camera.lineWidth;
		line.numPositions = goCZ.segments+1;

		//Массив класса Transform всех объектов JointEllipse
		Transform [] c = new Transform[goCZ.segments];

		for (int i = 0; i < c.Length; i++)
		{		
			string I = i.ToString();
			c [i] = GameObject.Find ("JointEllipse1"+I).transform;
		}

		//Массив координат всех объектов JointEllipse
		Vector3 [] vc = new Vector3 [goCZ.segments+1];

		for (int i = 0; i < vc.Length; i++)
		{	
			Vector3 cornerVector = new Vector3 ();
			if (i == vc.Length - 1) {	
				cornerVector = c [0].transform.position;
				vc [i] = c [0].transform.position;
			} else {
				cornerVector = c [i].transform.position;
				vc [i] = c [i].transform.position;
			}
			Vector3 linePostition = new Vector3 (cornerVector[0], cornerVector[1], -1);
			line.SetPosition (i, linePostition);
		}

		if (tg4 == 1 || tg4 == 4) {
			Mesh mesh = new Mesh();
			mf.mesh = mesh;
			mesh = CreateMeshLine(vc, mesh);
			meshCollider.sharedMesh = mesh;
			meshCollider.enabled = true;
		}
		if (tg4 == 2 || tg4 == 3) {
			meshCollider.sharedMesh = NomeshCollider;
			meshCollider.enabled = false;
		}
	}
	public void ChangeColorLine(int i)
	{
		lineEllipseObject.GetComponent<LineRenderer>().material.color = lineEllipseObject.GetComponent<LineEllipse1>().col[i];
	}

	public Mesh CreateMeshLine(Vector3 [] vc, Mesh mesh)
	{
		//Массив вершин параллелепипедов
		Vector3 [] parallelepipedVerices = new Vector3[256];
		int j = 0;

		for (int i = 0; i < vc.Length-1; i++) {
				parallelepipedVerices [j] = new Vector3 (vc [i].x, vc [i].y - 1, -100);
				parallelepipedVerices [j + 1] = new Vector3 (vc [i].x, vc [i].y + 1, -100);
				parallelepipedVerices [j + 2] = new Vector3 (vc [i + 1].x, vc [i + 1].y + 1, -100);
				parallelepipedVerices [j + 3] = new Vector3 (vc [i + 1].x, vc [i + 1].y - 1, -100);

				parallelepipedVerices [j + 4] = new Vector3 (vc [i].x, vc [i].y - 1, 100);
				parallelepipedVerices [j + 5] = new Vector3 (vc [i].x, vc [i].y + 1, 100);
				parallelepipedVerices [j + 6] = new Vector3 (vc [i + 1].x, vc [i + 1].y + 1, 100);
				parallelepipedVerices [j + 7] = new Vector3 (vc [i + 1].x, vc [i + 1].y - 1, 100);
			j = j + 8;
		}


		Vector3[] vertices = new Vector3[768];

		j = 0;
		for (int i = 0; i < parallelepipedVerices.Length; i=i+8) {
				vertices [j] = parallelepipedVerices [i];// 0, 1, 2, 3 
				vertices [j+1] = parallelepipedVerices [i+1];
				vertices [j+2] = parallelepipedVerices [i+2];
				vertices [j+3] = parallelepipedVerices [i+3];

				vertices [j+4] = parallelepipedVerices [i+7];// 7, 4, 0, 3
				vertices [j+5] = parallelepipedVerices [i+4];
				vertices [j+6] = parallelepipedVerices [i];
				vertices [j+7] = parallelepipedVerices [i+3];

				vertices [j+8] = parallelepipedVerices [i+4]; //4, 5, 1, 0
				vertices [j+9] = parallelepipedVerices [i+5];
				vertices [j+10] = parallelepipedVerices [i+1];
				vertices [j+11] = parallelepipedVerices [i];

				vertices [j+12] = parallelepipedVerices [i+6];// 6, 7, 3, 2
				vertices [j+13] = parallelepipedVerices [i+7];
				vertices [j+14] = parallelepipedVerices [i+3];
				vertices [j+15] = parallelepipedVerices [i+2];

				vertices [j+16] = parallelepipedVerices [i+5]; //5, 6, 2, 1
				vertices [j+17] = parallelepipedVerices [i+6];
				vertices [j+18] = parallelepipedVerices [i+2];
				vertices [j+19] = parallelepipedVerices [i+1];

				vertices [j+20] = parallelepipedVerices [i+7];//7, 6, 5, 4
				vertices [j+21] = parallelepipedVerices [i+6];
				vertices [j+22] = parallelepipedVerices [i+5];
				vertices [j+23] = parallelepipedVerices [i+4];
			j = j + 24;
		}

		int[] originTriangles = new int[] {
			//Первый

			// Bottom
			3, 1, 0,
			3, 2, 1,			

			// Left
			3 + 4 * 1, 1 + 4 * 1, 0 + 4 * 1,
			3 + 4 * 1, 2 + 4 * 1, 1 + 4 * 1,

			// Front
			3 + 4 * 2, 1 + 4 * 2, 0 + 4 * 2,
			3 + 4 * 2, 2 + 4 * 2, 1 + 4 * 2,

			// Back
			3 + 4 * 3, 1 + 4 * 3, 0 + 4 * 3,
			3 + 4 * 3, 2 + 4 * 3, 1 + 4 * 3,

			// Right
			3 + 4 * 4, 1 + 4 * 4, 0 + 4 * 4,
			3 + 4 * 4, 2 + 4 * 4, 1 + 4 * 4,

			// Top
			3 + 4 * 5, 1 + 4 * 5, 0 + 4 * 5,
			3 + 4 * 5, 2 + 4 * 5, 1 + 4 * 5,
		};

		int[] triangles = new int[1152];

		int a = 0;
		int b = 36;
		int c = 0; //с+24
		int d = 0;

		for (int i = 0; i < triangles.Length; i++) {
			
			if (i >= a && i < b)
				triangles [i] = originTriangles [i - a] + c;
			d++;
			if (d == 36) {
				a = a + 36;
				b = b + 36;
				c = c + 24;
				d = 0;
			}
		}

		mesh.vertices = vertices;
		mesh.triangles = triangles;

		mesh.RecalculateBounds();
		//MeshUtility.Optimize (mesh);

		return mesh;

	}

}
