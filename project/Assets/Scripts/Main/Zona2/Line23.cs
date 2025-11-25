using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEditor;
using System;

[RequireComponent(typeof(LineRenderer))]
public class Line23 : MonoBehaviour {


	Transform corner1, corner2, corner3, corner4, corner5;
	public Line23 lineObject;
	LineRenderer line;
	public Vector3 vCorner1, vCorner2, vCorner3, vCorner4, vCorner5;
	public MeshFilter mf;
	public MeshCollider meshCollider;
	public Color[] col;
	public int tg4;
	public Mesh NomeshCollider;

	void Start () {

	}

	void Update () {

		tg4 = PlayerPrefs.GetInt("tgMainNumber4");

		corner1 = GameObject.Find ("2Corner31").transform;
		corner2 = GameObject.Find ("2Corner32").transform;
		corner3 = GameObject.Find ("2Corner33").transform;
		corner4 = GameObject.Find ("2Corner34").transform;
		corner5 = GameObject.Find ("2Corner35").transform;

		vCorner1 = new Vector3 (corner1.position.x, corner1.position.y, -1);
		vCorner2 = new Vector3 (corner2.position.x, corner2.position.y, -1);
		vCorner3 = new Vector3 (corner3.position.x, corner3.position.y, -1);
		vCorner4 = new Vector3 (corner4.position.x, corner4.position.y, -1);
		vCorner5 = new Vector3 (corner5.position.x, corner5.position.y, -1);

		line = GetComponent<LineRenderer>();
		line.numPositions = 6;
		GameObject go = GameObject.Find("Camera");
		ScriptCamera camera = go.GetComponent<ScriptCamera>();
		line.endWidth = camera.lineWidth;
		line.startWidth = camera.lineWidth;

		line.SetPosition (0, vCorner1);
		line.SetPosition (1, vCorner2);
		line.SetPosition (2, vCorner3);
		line.SetPosition (3, vCorner4);
		line.SetPosition (4, vCorner5);
		line.SetPosition (5, vCorner1);

		if (tg4 == 2  || tg4 == 4) {
			Mesh mesh = new Mesh();
			mf.mesh = mesh;

			mesh = CreateMeshLine(corner1, corner2, corner3, corner4, corner5, mesh);
			meshCollider.sharedMesh = mesh;
			meshCollider.enabled = true;
		}
		if (tg4 == 1 || tg4 == 3) {
			meshCollider.sharedMesh = NomeshCollider;
			meshCollider.enabled = false;
		}
	}

	public void ChangeColorLine(int i)
	{
		lineObject.GetComponent<LineRenderer>().material.color = lineObject.GetComponent<Line23>().col[i];
	}

	public Mesh CreateMeshLine(Transform a, Transform b, Transform c, Transform d, Transform e, Mesh mesh)
	{
		//Верхняя грань
		Vector3 p0 = new Vector3( a.position.x, a.position.y-1, -10 );
		Vector3 p1 = new Vector3( a.position.x, a.position.y+1, -10 );
		Vector3 p2 = new Vector3( b.position.x,b.position.y+1,-10 );
		Vector3 p3 = new Vector3( b.position.x,b.position.y-1,-10 );	

		Vector3 p4 = new Vector3( a.position.x, a.position.y-1, 10 );
		Vector3 p5 = new Vector3( a.position.x, a.position.y+1, 10 );
		Vector3 p6 = new Vector3( b.position.x,b.position.y+1,10 );
		Vector3 p7 = new Vector3( b.position.x,b.position.y-1,10 );	

		//Правая грань
		Vector3 v0 = new Vector3( b.position.x, b.position.y-1, -10 );
		Vector3 v1 = new Vector3( b.position.x, b.position.y+1, -10 );
		Vector3 v2 = new Vector3( c.position.x,c.position.y+1,-10 );
		Vector3 v3 = new Vector3( c.position.x,c.position.y-1,-10 );	

		Vector3 v4 = new Vector3( b.position.x, b.position.y-1, 10 );
		Vector3 v5 = new Vector3( b.position.x, b.position.y+1, 10 );
		Vector3 v6 = new Vector3( c.position.x,c.position.y+1,10 );
		Vector3 v7 = new Vector3( c.position.x,c.position.y-1,10 );	

		//Нижняя правая грань
		Vector3 t0 = new Vector3( c.position.x, c.position.y-1, -10 );
		Vector3 t1 = new Vector3( c.position.x, c.position.y+1, -10 );
		Vector3 t2 = new Vector3( d.position.x,d.position.y+1,-10 );
		Vector3 t3 = new Vector3( d.position.x,d.position.y-1,-10 );	

		Vector3 t4 = new Vector3( c.position.x, c.position.y-1, 10 );
		Vector3 t5 = new Vector3( c.position.x, c.position.y+1, 10 );
		Vector3 t6 = new Vector3( d.position.x,d.position.y+1,10 );
		Vector3 t7 = new Vector3( d.position.x,d.position.y-1,10 );

		//Нижняя левая грань
		Vector3 c0 = new Vector3( d.position.x, d.position.y-1, -10 );
		Vector3 c1 = new Vector3( d.position.x, d.position.y+1, -10 );
		Vector3 c2 = new Vector3( e.position.x,e.position.y+1,-10 );
		Vector3 c3 = new Vector3( e.position.x,e.position.y-1,-10 );	

		Vector3 c4 = new Vector3( d.position.x, d.position.y-1, 10);
		Vector3 c5 = new Vector3( d.position.x, d.position.y+1, 10 );
		Vector3 c6 = new Vector3( e.position.x,e.position.y+1,10 );
		Vector3 c7 = new Vector3( e.position.x,e.position.y-1, 10 );

		//Левая грань
		Vector3 f0 = new Vector3( e.position.x, e.position.y-1, -10 );
		Vector3 f1 = new Vector3( e.position.x, e.position.y+1, -10 );
		Vector3 f2 = new Vector3( a.position.x,a.position.y+1,-10 );
		Vector3 f3 = new Vector3( a.position.x,a.position.y-1,-10 );	

		Vector3 f4 = new Vector3( e.position.x, e.position.y-1, 10);
		Vector3 f5 = new Vector3( e.position.x, e.position.y+1, 10 );
		Vector3 f6 = new Vector3( a.position.x,a.position.y+1,10 );
		Vector3 f7 = new Vector3( a.position.x,a.position.y-1, 10 );


		Vector3[] vertices = new Vector3[]
		{
			//Нижняя грань. Первый параллелепипед
			// Bottom
			p0, p1, p2, p3,
			// Left
			p7, p4, p0, p3,
			// Front
			p4, p5, p1, p0,
			// Back
			p6, p7, p3, p2,
			// Right
			p5, p6, p2, p1,
			// Top
			p7, p6, p5, p4,
			//Верхняя грань.Второй параллелепипед
			// Bottom
			v0, v1, v2, v3,
			// Left
			v7, v4, v0, v3,
			// Front
			v4, v5, v1, v0,
			// Back
			v6, v7, v3, v2,
			// Right
			v5, v6, v2, v1,
			// Top
			v7, v6, v5, v4,
			//Левая грань. Третий параллелепипед
			// Bottom
			t0, t1, t2, t3,
			// Left
			t7, t4, t0, t3,
			// Front
			t4, t5, t1, t0,
			// Back
			t6, t7, t3, t2,
			// Right
			t5, t6, t2, t1,
			// Top
			t7, t6, t5, t4,
			//Правая грань. Четвертый параллелепипед
			// Bottom
			c0, c1, c2, c3,
			// Left
			c7, c4, c0, c3,
			// Front
			c4, c5, c1, c0,
			// Back
			c6, c7, c3, c2,
			// Right
			c5, c6, c2, c1,
			// Top
			c7, c6, c5, c4,
			//Правая грань. Пятая параллелепипед
			// Bottom
			f0, f1, f2, f3,
			// Left
			f7, f4, f0, f3,
			// Front
			f4, f5, f1, f0,
			// Back
			f6, f7, f3, f2,
			// Right
			f5, f6, f2, f1,
			// Top
			f7, f6, f5, f4 
		};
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

		int[] triangles = new int[180];

		for (int i = 0; i < triangles.Length; i++) {
			if (i < 36)
				triangles [i] = originTriangles [i];
			if (i >= 36 && i < 72)
				triangles [i] = originTriangles [i-36] + 24;
			if (i >= 72 && i < 108)
				triangles [i] = originTriangles [i-72] + 48;
			if (i >= 108 && i < 144)
				triangles [i] = originTriangles [i-108] + 72;
			if (i >= 144)
				triangles [i] = originTriangles [i-144] + 96;
		}

		mesh.vertices = vertices;
		mesh.triangles = triangles;

		mesh.RecalculateBounds();
		//MeshUtility.Optimize (mesh);

		return mesh;

	}
}
