using System.Runtime.InteropServices;
using UnityEngine;

public static class Class015
{
	public static float Method00651(float number1141, float number1140 = 0f)
	{
		number1141 = ((!double.IsNaN(number1141)) ? number1141 : number1140);
		return number1141;
	}

	public static Vector2 Method00652(Vector2 vector2_87, [Optional] Vector2 vector2_86)
	{
		vector2_87.x = ((!double.IsNaN(vector2_87.x)) ? vector2_87.x : vector2_86.x);
		vector2_87.y = ((!double.IsNaN(vector2_87.y)) ? vector2_87.y : vector2_86.y);
		return vector2_87;
	}

	public static Vector3 Method00653(Vector3 vector3_207, [Optional] Vector3 vector3_206)
	{
		vector3_207.x = ((!double.IsNaN(vector3_207.x)) ? vector3_207.x : vector3_206.x);
		vector3_207.y = ((!double.IsNaN(vector3_207.y)) ? vector3_207.y : vector3_206.y);
		vector3_207.z = ((!double.IsNaN(vector3_207.z)) ? vector3_207.z : vector3_206.z);
		return vector3_207;
	}

	public static Quaternion Method00654(Quaternion rotation20, [Optional] Quaternion rotation21)
	{
		rotation20.x = ((!double.IsNaN(rotation20.x)) ? rotation20.x : rotation21.x);
		rotation20.y = ((!double.IsNaN(rotation20.y)) ? rotation20.y : rotation21.y);
		rotation20.z = ((!double.IsNaN(rotation20.z)) ? rotation20.z : rotation21.z);
		rotation20.w = ((!double.IsNaN(rotation20.w)) ? rotation20.w : rotation21.w);
		return rotation20;
	}

	public static Vector3 Method00655(Vector3 vector3_208, float number1142 = 0.0001f)
	{
		vector3_208.x = ((!(Mathf.Abs(vector3_208.x) < number1142)) ? vector3_208.x : ((float)MonoBehaviour403.int0));
		vector3_208.y = ((!(Mathf.Abs(vector3_208.y) < number1142)) ? vector3_208.y : ((float)MonoBehaviour403.int0));
		vector3_208.z = ((!(Mathf.Abs(vector3_208.z) < number1142)) ? vector3_208.z : ((float)MonoBehaviour403.int0));
		return vector3_208;
	}

	public static float Method00655(float number1143, float number1144 = 0.0001f)
	{
		number1143 = ((!(Mathf.Abs(number1143) < number1144)) ? number1143 : ((float)MonoBehaviour403.int0));
		return number1143;
	}

	public static float Method00656(float number1146, float number1145 = 1000f)
	{
		return Mathf.Round(number1146 * number1145) / number1145;
	}

	public static float Method00657(float number1147, float number1149, float number1148 = 0f)
	{
		return Mathf.Cos((Time.time + number1148) * number1147) * number1149;
	}
}
