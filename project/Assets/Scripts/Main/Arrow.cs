using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour {

	public LineRenderer arrow;

	void Start () {
	}

	void Update () {
		
		arrow.numPositions = 2;

		ScriptKZ goarrow = GetComponent<ScriptKZ>();

		Vector3 begin = new Vector3 ( goarrow.Xkz, goarrow.Ykz, -1);
		Vector3 end = new Vector3 (goarrow.Xkz - 20, goarrow.Ykz - 20, -1);

		arrow.SetPosition (0, begin);
		arrow.SetPosition (1, end);

		arrow.startWidth = 0;
		arrow.endWidth = 20;

	}
}
