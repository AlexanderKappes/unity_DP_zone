using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScriptCameraFirst : MonoBehaviour {
	public GameObject StartButton;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {		
	}
	public void ClickStartButton()
	{
		SceneManager.LoadScene("MainScene");
	}
	public void ClickOptionButton()
	{
		SceneManager.LoadScene("Optionscene");
	}
	public void ClickExitButton()
	{
		Application.Quit();
	}
}
