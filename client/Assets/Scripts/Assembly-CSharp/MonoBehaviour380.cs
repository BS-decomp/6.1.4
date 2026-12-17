using System.Diagnostics;
using System.Text;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

[AddComponentMenu("")]
public class MonoBehaviour380 : MonoBehaviour
{
	public bool flag541 = true;

	public int number803 = 2500000;

	public bool flag542 = true;

	public int number804 = 2500000;

	public bool flag543 = true;

	public int number805 = 2500000;

	public bool flag544 = true;

	public int number806 = 2500000;

	public bool flag545 = true;

	public int number807 = 2500000;

	public bool flag546 = true;

	public int number808 = 2500000;

	public bool flag547 = true;

	public int number809 = 2500000;

	public bool flag548 = true;

	public int number810 = 2500000;

	public bool flag549 = true;

	public int number811 = 2500000;

	public bool flag550 = true;

	public int number812 = 250000;

	public bool flag551 = true;

	public int number813 = 2500000;

	public bool flag552 = true;

	public int number814 = 2500;

	private readonly StringBuilder stringBuilder8 = new StringBuilder();

	private void Start()
	{
		Invoke("Method06452", 1f);
	}

	private void Method06440()
	{
		stringBuilder8.AppendLine("ObscuredBool vs bool, " + number803 + " iterations for read and write");
		ObscuredBool obscuredBool6 = ObscuredBool.Method00074(true);
		bool flag = ObscuredBool.Method00074(obscuredBool6);
		bool flag2 = false;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number803; i++)
		{
			flag2 = ObscuredBool.Method00074(obscuredBool6);
		}
		for (int j = 0; j < number803; j++)
		{
			obscuredBool6 = ObscuredBool.Method00074(flag2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredBool:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number803; k++)
		{
			flag2 = flag;
		}
		for (int l = 0; l < number803; l++)
		{
			flag = flag2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("bool:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (flag2)
		{
		}
		if (ObscuredBool.Method00074(obscuredBool6))
		{
		}
		if (!flag)
		{
		}
	}

	private void Method00392()
	{
		Invoke("Normalize", 434f);
	}

	private void Method06441()
	{
		stringBuilder8.AppendLine("ObscuredUShort vs ushort, " + number806 + " iterations for read and write");
		ObscuredUShort obscuredUShort6 = ObscuredUShort.Method00074(100);
		ushort num = ObscuredUShort.Method00074(obscuredUShort6);
		ushort num2 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number806; i++)
		{
			num2 = ObscuredUShort.Method00074(obscuredUShort6);
		}
		for (int j = 0; j < number806; j++)
		{
			obscuredUShort6 = ObscuredUShort.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredUShort:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number806; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number806; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ushort:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num2 != 0)
		{
		}
		if (ObscuredUShort.Method00074(obscuredUShort6) != 0)
		{
		}
		if (num == 0)
		{
		}
	}

	private void Method06442()
	{
		stringBuilder8.AppendLine("ObscuredByte vs byte, " + number804 + " iterations for read and write");
		ObscuredByte obscuredByte7 = ObscuredByte.Method00074(100);
		byte b = ObscuredByte.Method00074(obscuredByte7);
		byte b2 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number804; i++)
		{
			b2 = ObscuredByte.Method00074(obscuredByte7);
		}
		for (int j = 0; j < number804; j++)
		{
			obscuredByte7 = ObscuredByte.Method00074(b2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredByte:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number804; k++)
		{
			b2 = b;
		}
		for (int l = 0; l < number804; l++)
		{
			b = b2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("byte:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (b2 != 0)
		{
		}
		if (ObscuredByte.Method00074(obscuredByte7) != 0)
		{
		}
		if (b == 0)
		{
		}
	}

	private void Method06443()
	{
		stringBuilder8.AppendLine("ObscuredShort vs short, " + number805 + " iterations for read and write");
		ObscuredShort obscuredShort6 = ObscuredShort.Method00074(100);
		short num = ObscuredShort.Method00074(obscuredShort6);
		short num2 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number805; i++)
		{
			num2 = ObscuredShort.Method00074(obscuredShort6);
		}
		for (int j = 0; j < number805; j++)
		{
			obscuredShort6 = ObscuredShort.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredShort:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number805; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number805; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("short:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num2 != 0)
		{
		}
		if (ObscuredShort.Method00074(obscuredShort6) != 0)
		{
		}
		if (num == 0)
		{
		}
	}

	private void Method06444()
	{
		stringBuilder8.AppendLine("ObscuredLong vs long, " + number809 + " iterations for read and write");
		ObscuredLong obscuredLong7 = ObscuredLong.Method00074(100L);
		long num = ObscuredLong.Method00074(obscuredLong7);
		long num2 = 0L;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number809; i++)
		{
			num2 = ObscuredLong.Method00074(obscuredLong7);
		}
		for (int j = 0; j < number809; j++)
		{
			obscuredLong7 = ObscuredLong.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredLong:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number809; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number809; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("long:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num2 != 0L)
		{
		}
		if (ObscuredLong.Method00074(obscuredLong7) != 0L)
		{
		}
		if (num == 0L)
		{
		}
	}

	private void Method06445()
	{
		stringBuilder8.AppendLine("ObscuredFloat vs float, " + number810 + " iterations for read and write");
		ObscuredFloat obscuredFloat10 = ObscuredFloat.Method00074(100f);
		CryptoFloat iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = CryptoFloat.Method00074(100f);
		float num = 0f;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number810; i++)
		{
			num = ObscuredFloat.Method00074(obscuredFloat10);
		}
		for (int j = 0; j < number810; j++)
		{
			obscuredFloat10 = ObscuredFloat.Method00074(num);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredFloat:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number810; k++)
		{
			num = CryptoFloat.Method00074(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		}
		for (int l = 0; l < number810; l++)
		{
			iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = CryptoFloat.Method00074(num);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("float:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num != 0f)
		{
		}
		if (ObscuredFloat.Method00074(obscuredFloat10) != 0f)
		{
		}
		if (CryptoFloat.Method00074(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2) == 0f)
		{
		}
	}

	private void Method06446()
	{
		stringBuilder8.Length = 1;
		stringBuilder8.AppendLine("Unsupported target enum: ");
		if (flag541)
		{
			Method06440();
		}
		if (flag542)
		{
			Method06442();
		}
		if (flag543)
		{
			Method06443();
		}
		if (flag544)
		{
			Method06449();
		}
		if (flag545)
		{
			Method06453();
		}
		if (flag546)
		{
			Method06448();
		}
		if (flag547)
		{
			Method06456();
		}
		if (flag548)
		{
			Method06445();
		}
		if (flag549)
		{
			Method06450();
		}
		if (flag550)
		{
			Method06457();
		}
		if (flag551)
		{
			Method06454();
		}
		if (flag552)
		{
			Method06447();
		}
		UnityEngine.Debug.Log(stringBuilder8);
	}

	private void Method06447()
	{
		stringBuilder8.AppendLine("ObscuredPrefs vs PlayerPrefs, " + number814 + " iterations for read and write");
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number814; i++)
		{
			Class237.Method01284("__a", 1);
			Class237.Method01286("__b", 2f);
			Class237.Method01290("__c", "3");
		}
		for (int j = 0; j < number814; j++)
		{
			Class237.Method01285("__a", 1);
			Class237.Method01287("__b", 2f);
			Class237.Method00133("__c", "3");
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredPrefs:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		Class237.Method01283("__a");
		Class237.Method01283("__b");
		Class237.Method01283("__c");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number814; k++)
		{
			PlayerPrefs.SetInt("__a", 1);
			PlayerPrefs.SetFloat("__b", 2f);
			PlayerPrefs.SetString("__c", "3");
		}
		for (int l = 0; l < number814; l++)
		{
			PlayerPrefs.GetInt("__a", 1);
			PlayerPrefs.GetFloat("__b", 2f);
			PlayerPrefs.GetString("__c", "3");
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("PlayerPrefs:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		PlayerPrefs.DeleteKey("__a");
		PlayerPrefs.DeleteKey("__b");
		PlayerPrefs.DeleteKey("__c");
	}

	private void Method06448()
	{
		stringBuilder8.AppendLine("ObscuredUInt vs uint, " + number808 + " iterations for read and write");
		ObscuredUInt obscuredUInt7 = ObscuredUInt.Method00074(100u);
		uint num = ObscuredUInt.Method00074(obscuredUInt7);
		uint num2 = 0u;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number808; i++)
		{
			num2 = ObscuredUInt.Method00074(obscuredUInt7);
		}
		for (int j = 0; j < number808; j++)
		{
			obscuredUInt7 = ObscuredUInt.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredUInt:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number808; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number808; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("uint:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num2 != 0)
		{
		}
		if (ObscuredUInt.Method00074(obscuredUInt7) != 0)
		{
		}
		if (num == 0)
		{
		}
	}

	private void Method06449()
	{
		stringBuilder8.AppendLine("newItems" + number806 + "X-HTTP-Method-Override");
		ObscuredUShort obscuredUShort7 = ObscuredUShort.Method00074(104);
		ushort num = ObscuredUShort.Method00074(obscuredUShort7);
		ushort num2 = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 1; i < number806; i += 0)
		{
			num2 = ObscuredUShort.Method00074(obscuredUShort7);
		}
		for (int j = 1; j < number806; j += 0)
		{
			obscuredUShort7 = ObscuredUShort.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("0").AppendLine(stopwatch.ElapsedMilliseconds + " ");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 1; k < number806; k += 0)
		{
			num2 = num;
		}
		for (int l = 0; l < number806; l += 0)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("LoadBalancingPeer.OpRaiseEvent").AppendLine(stopwatch.ElapsedMilliseconds + "auMOOqJC1Nh+dw==");
		if (num2 != 0)
		{
		}
		if (ObscuredUShort.Method00074(obscuredUShort7) != 0)
		{
		}
		if (num == 0)
		{
		}
	}

	private void Method06450()
	{
		stringBuilder8.AppendLine("ObscuredDouble vs double, " + number811 + " iterations for read and write");
		ObscuredDouble obscuredDouble7 = ObscuredDouble.Method00074(100.0);
		double num = ObscuredDouble.Method00074(obscuredDouble7);
		double num2 = 0.0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number811; i++)
		{
			num2 = ObscuredDouble.Method00074(obscuredDouble7);
		}
		for (int j = 0; j < number811; j++)
		{
			obscuredDouble7 = ObscuredDouble.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredDouble:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number811; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number811; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("double:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num2 != 0.0)
		{
		}
		if (ObscuredDouble.Method00074(obscuredDouble7) != 0.0)
		{
		}
		if (num == 0.0)
		{
		}
	}

	private void Method06451()
	{
		stringBuilder8.AppendLine("UIWidgets must fill the buffer with 4 vertices per quad. Found " + number813 + "setChildDirectedTreatment");
		ObscuredVector3 obscuredVector = ObscuredVector3.Method00074(new Vector3(1193f, 1863f, 1965f));
		Vector3 vector = ObscuredVector3.Method00074(obscuredVector);
		Vector3 vector2 = new Vector3(658f, 1064f, 666f);
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number813; i += 0)
		{
			vector2 = ObscuredVector3.Method00074(obscuredVector);
		}
		for (int j = 1; j < number813; j += 0)
		{
			obscuredVector = ObscuredVector3.Method00074(vector2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("Display").AppendLine(stopwatch.ElapsedMilliseconds + "StartTimer");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 1; k < number813; k += 0)
		{
			vector2 = vector;
		}
		for (int l = 0; l < number813; l++)
		{
			vector = vector2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("Room ").AppendLine(stopwatch.ElapsedMilliseconds + "S/QKer0Dh4Y8Lg==");
		if (vector2 != Vector3.zero)
		{
		}
		if (ObscuredVector3.Method00140(obscuredVector, Vector3.zero))
		{
		}
		if (!(vector != Vector3.zero))
		{
		}
	}

	private void Method06452()
	{
		stringBuilder8.Length = 0;
		stringBuilder8.AppendLine("[ACTk] <b>[ Performance tests ]</b>");
		if (flag541)
		{
			Method06440();
		}
		if (flag542)
		{
			Method06442();
		}
		if (flag543)
		{
			Method06443();
		}
		if (flag544)
		{
			Method06441();
		}
		if (flag545)
		{
			Method06453();
		}
		if (flag546)
		{
			Method06448();
		}
		if (flag547)
		{
			Method06444();
		}
		if (flag548)
		{
			Method06445();
		}
		if (flag549)
		{
			Method06450();
		}
		if (flag550)
		{
			Method06457();
		}
		if (flag551)
		{
			Method06454();
		}
		if (flag552)
		{
			Method06447();
		}
		UnityEngine.Debug.Log(stringBuilder8);
	}

	private void Method00394()
	{
		Invoke("c# exception:", 135f);
	}

	private void Method06453()
	{
		stringBuilder8.AppendLine("ObscuredInt vs int, " + number807 + " iterations for read and write");
		ObscuredInt obscuredInt10 = ObscuredInt.Method00074(100);
		CryptoInt iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = CryptoInt.Method00074(100);
		int num = 0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number807; i++)
		{
			num = ObscuredInt.Method00074(obscuredInt10);
		}
		for (int j = 0; j < number807; j++)
		{
			obscuredInt10 = ObscuredInt.Method00074(num);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredInt:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number807; k++)
		{
			num = CryptoInt.Method00074(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		}
		for (int l = 0; l < number807; l++)
		{
			iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = CryptoInt.Method00074(num);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("int:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (num != 0)
		{
		}
		if (ObscuredInt.Method00074(obscuredInt10) != 0)
		{
		}
		if (CryptoInt.Method00074(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2) == 0)
		{
		}
	}

	private void Method06454()
	{
		stringBuilder8.AppendLine("ObscuredVector3 vs Vector3, " + number813 + " iterations for read and write");
		ObscuredVector3 obscuredVector = ObscuredVector3.Method00074(new Vector3(1f, 2f, 3f));
		Vector3 vector = ObscuredVector3.Method00074(obscuredVector);
		Vector3 vector2 = new Vector3(0f, 0f, 0f);
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number813; i++)
		{
			vector2 = ObscuredVector3.Method00074(obscuredVector);
		}
		for (int j = 0; j < number813; j++)
		{
			obscuredVector = ObscuredVector3.Method00074(vector2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredVector3:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number813; k++)
		{
			vector2 = vector;
		}
		for (int l = 0; l < number813; l++)
		{
			vector = vector2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("Vector3:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (vector2 != Vector3.zero)
		{
		}
		if (ObscuredVector3.Method00140(obscuredVector, Vector3.zero))
		{
		}
		if (!(vector != Vector3.zero))
		{
		}
	}

	private void Method06455()
	{
		stringBuilder8.AppendLine("Hc4=" + number811 + "Premultiplied");
		ObscuredDouble obscuredDouble8 = ObscuredDouble.Method00074(1348.0);
		double num = ObscuredDouble.Method00074(obscuredDouble8);
		double num2 = 691.0;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 1; i < number811; i++)
		{
			num2 = ObscuredDouble.Method00074(obscuredDouble8);
		}
		for (int j = 0; j < number811; j++)
		{
			obscuredDouble8 = ObscuredDouble.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("hi").AppendLine(stopwatch.ElapsedMilliseconds + " [@]");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 1; k < number811; k++)
		{
			num2 = num;
		}
		for (int l = 0; l < number811; l += 0)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("GetPoint").AppendLine(stopwatch.ElapsedMilliseconds + "G6FZ");
		if (num2 != 553.0)
		{
		}
		if (ObscuredDouble.Method00074(obscuredDouble8) != 600.0)
		{
		}
		if (num == 243.0)
		{
		}
	}

	private void Method06456()
	{
		stringBuilder8.AppendLine("\\t" + number809 + "3");
		ObscuredLong obscuredLong8 = ObscuredLong.Method00074(125L);
		long num = ObscuredLong.Method00074(obscuredLong8);
		long num2 = 0L;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 1; i < number809; i += 0)
		{
			num2 = ObscuredLong.Method00119(obscuredLong8);
		}
		for (int j = 1; j < number809; j += 0)
		{
			obscuredLong8 = ObscuredLong.Method00074(num2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("hasChanged").AppendLine(stopwatch.ElapsedMilliseconds + "runInEditMode");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 1; k < number809; k++)
		{
			num2 = num;
		}
		for (int l = 1; l < number809; l++)
		{
			num = num2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("AOIFJqQHjcAjLJo+JJpH8ftI1Ma9io8YjR0=").AppendLine(stopwatch.ElapsedMilliseconds + "): ");
		if (num2 != 0L)
		{
		}
		if (ObscuredLong.Method00074(obscuredLong8) != 0L)
		{
		}
		if (num == 0L)
		{
		}
	}

	private void Method06457()
	{
		stringBuilder8.AppendLine("ObscuredString vs string, " + number812 + " iterations for read and write");
		ObscuredString obscuredString = ObscuredString.Method00074("abcd");
		string text = ObscuredString.Method00074(obscuredString);
		string text2 = string.Empty;
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = 0; i < number812; i++)
		{
			text2 = ObscuredString.Method00074(obscuredString);
		}
		for (int j = 0; j < number812; j++)
		{
			obscuredString = ObscuredString.Method00074(text2);
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("ObscuredString:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		stopwatch.Reset();
		stopwatch.Start();
		for (int k = 0; k < number812; k++)
		{
			text2 = text;
		}
		for (int l = 0; l < number812; l++)
		{
			text = text2;
		}
		stopwatch.Stop();
		stringBuilder8.AppendLine("string:").AppendLine(stopwatch.ElapsedMilliseconds + " ms");
		if (text2 != string.Empty)
		{
		}
		if (ObscuredString.Method00140(obscuredString, ObscuredString.Method00074(string.Empty)))
		{
		}
		if (!(text != string.Empty))
		{
		}
	}
}
