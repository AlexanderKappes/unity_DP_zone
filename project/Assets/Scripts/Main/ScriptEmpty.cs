using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class ScriptEmpty : MonoBehaviour
{
	public GameObject KZ;
	public int lines1 = 0;
	public string str1 = "";
	public bool create1 = false;
	public bool read1 = false;
	public string[,] load;
	public double[,] loadmode;
	public int lines2 = 0;
	public string str2 = "";
	public bool create2 = false;
	public bool read2 = false;
	public string[,] scm;
	public double[,] shortcircuit;
	public int x = 0;
	public float X;
	public float Y;
	public string I;
	public bool firststr1 = false;
	public bool firststr2 = false;
	public char s;
	public Complex [] Zload1;
	public Complex [] Zscm1;
	public float[] Zabs;
	public float[] ZabsLoad;

	void Awake()
	{

		FileInfo f1 = new FileInfo ("Load mode.txt");
		if (!f1.Exists) 
		{
			f1.Create ();// Если не существует, создаем
		}
		StreamReader sRead1 = new StreamReader ("Load mode.txt"); //поток считывания информации
		while(!sRead1.EndOfStream)
		{ 
			str1 += sRead1.ReadLine ();
			str1 += "\n";
			if (firststr1 == false) {
				str1 = "";
			} else {
				lines1++;
			}
			firststr1 = true;
		}
		sRead1.Close ();
		read1 = true;

		FileInfo f2 = new FileInfo ("Short circuit mode2.txt");
		if (!f2.Exists) 
		{
			f2.Create ();// Если не существует, создаем
		}
		StreamReader sRead2 = new StreamReader ("Short circuit mode2.txt"); //поток считывания информации
		while(!sRead2.EndOfStream)
		{ 
			str2 += sRead2.ReadLine ();
			str2 += "\n";
			if (firststr2 == false) {
				str2 = "";
			} else {
				lines2++;
			}
			firststr2 = true;
		}
		sRead2.Close ();
		read2 = true;
		load = new string[lines1,5];
		loadmode = new double[lines1,5];
		scm = new string[lines2,12];
		shortcircuit = new double[lines2,12];

	if (create1 == false && read1 == true) {
			for (int i = 0; i < lines1; i++) {
				for (int j = 0; j < 5; j++) {
					while (x < str1.Length) {
						s = str1 [x];
						if (s == ',') {
							s = '.';
						}
						load [i, j] += s;
						x++;
						if (str1 [x] == ' ' || str1 [x] == '\n' || str1 [x] == '\t') {
							x++;
							break;	
						}
					}
				}
			}

			for (int i = 0; i < lines1; i++) {
				for (int j = 0; j < 5; j++) {
					loadmode [i, j] = System.Double.Parse (load [i, j]);

				}
			}
			create1 = true;
		}

		x = 0;
		if (create2 == false && read2 == true) {
			for (int i = 0; i < lines2; i++) {
				for (int j = 0; j < 12; j++) {
					while (x < str2.Length) {
						s = str2 [x];
						if (s == ',') {
							s = '.';
						}
						scm [i, j] += s;
						x++;
						if (str2 [x] == ' ' || str2 [x] == '\n' || str2 [x] == '\t') {
							x++;
							break;	
						}
					}
				}
			}

			for (int i = 0; i < lines2; i++) {
				for (int j = 0; j < 12; j++) {
					shortcircuit [i, j] = System.Double.Parse (scm [i, j]);
				}
			}
			create2 = true;
		}

		Zload1 = new Complex[loadmode.GetLength (0)];
		Zload1 = ConvertToComplex (loadmode, 1);
		ZabsLoad = new float [loadmode.GetLength (0)];
		for (int i = 0; i < Zload1.GetLength(0); i++) {
			//Debug.Log (Zload1[i].ToString ());
		}

		Zscm1 = new Complex[shortcircuit.GetLength (0)];
		Zabs = new float [shortcircuit.GetLength (0)];
		Zscm1 = ConvertToComplex (shortcircuit, 2);
		for (int i = 0; i < Zscm1.GetLength(0); i++) {
			//Debug.Log (Zscm1[i].ToString ());
		}


		for (int i = 0; i < lines1; i++)
		{				
			GameObject clone;
			Complex Zload2 = Zload1 [i];
			ZabsLoad [i] = (float)Zload2.Abs;
			X = (float)Zload2.Real;
			Y = (float)Zload2.Imag;
			clone = Instantiate(KZ, new Vector3(X, Y, -1), Quaternion.identity);
			I = i.ToString();
			clone.name = "Load"+I;
		}
		for (int i = 0; i < lines2; i++)
		{				
			GameObject clone;
			Complex Zscm2 = Zscm1 [i];
			Zabs [i] = (float)Zscm2.Abs;
			X = (float)Zscm2.Real;
			Y = (float)Zscm2.Imag;
			clone = Instantiate(KZ, new Vector3(X, Y, -1), Quaternion.identity);
			I = i.ToString();
			clone.name = "KZ"+I;
		}
	}

	public Complex [] ConvertToComplex (double [,] array, int o)
	{
		Complex [] Z = new Complex [array.GetLength(0)];
		double r;
		double x;
		if (o == 1) {
			Complex [] Zload = new Complex [array.GetLength(0)];
			for (int i = 0; i < array.GetLength(0); i++) {
				double V = array [i, 0];
				double P = array [i, 2];
				double Q = array [i, 3];
				double absI = array [i, 4]/1000;
				double absZ = V/ absI;
				double dZ = Math.Atan (Q / P);
				r = absZ * Math.Cos (dZ);
				x = absZ * Math.Sin (dZ);
				Zload [i] = new Complex (r, x);
			}
			Z = Zload;
		}
		if (o == 2) {
			Complex [] Zscm = new Complex [array.GetLength(0)];
			for (int i = 0; i < array.GetLength(0); i++) {
				double absVa = array [i, 0];
				double dVa = array [i, 1];
				double absVb = array [i, 2];
				double dVb = array [i, 3];
				double absVc = array [i, 4];
				double dVc = array [i, 5];
				double absIa = array [i, 6];
				double dIa = array [i, 7];
				double absIb = array [i, 8];
				double dIb = array [i, 9];
				double absIc = array [i, 10];
				double dIc = array [i, 11];
				double deg = 2 * Math.PI / 360;
				Complex Va = new Complex (absVa*Math.Cos (dVa*deg),absVa*Math.Sin (dVa*deg));
				Complex Vb = new Complex (absVb*Math.Cos (dVb*deg),absVb*Math.Sin (dVb*deg));
				Complex Vc = new Complex (absVc*Math.Cos (dVc*deg),absVc*Math.Sin (dVc*deg));
				Complex Ia = new Complex (absIa*Math.Cos (dIa*deg),absIa*Math.Sin (dIa*deg));
				Complex Ib = new Complex (absIb*Math.Cos (dIb*deg),absIb*Math.Sin (dIb*deg));
				Complex Ic = new Complex (absIc*Math.Cos (dIc*deg),absIc*Math.Sin (dIc*deg));
				Zscm [i] = (Vb-Vc)/(Ib-Ic);
			}
			Z = Zscm;
		}
		return Z;
	}
		
	void Start()
    {
	
    }
		
    void Update()
    {
    }
}
