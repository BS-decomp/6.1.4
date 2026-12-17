using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using FreeJSON;
using UnityEngine;
using UnityEngine.Events;

public class IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ : MonoBehaviour
{
	private class IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ : AndroidJavaProxy
	{
		private UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		public void IJJIJJIIJJJJIJJIIJJJIJIJIIIJJJIIIIIJIIJIIJIJIIJ(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}

		public void JJIJIJJJJIIJIIIIIJIIJJJJJIIIJJIJJIJIIIJIJJIJIII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}

		public void JIJJJIIJJIIJJJIIJJIJIIIIIJJJJJJIJJJJJIJJJJJIIII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}

		public void IIIIJIJJJIIJJJIIJJJJJJIIIIJJJIJJJJIIJJIJJIIJJII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}

		public IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII> JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII)
			: base("android.content.DialogInterface$OnClickListener")
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII;
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}

		public void IJIJJJJJJJIJJJJJIJJIJIJIIIJJJIJIJIIIJJJIJJJIJJI(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which);
			}
		}
	}

	private class JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ : AndroidJavaProxy
	{
		private UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII, string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		private AndroidJavaObject IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII;

		public void IJIJJJJJJJIJJJJJIJJIJIJIIIJJJIJIJIIIJJJIJJJIJJI(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("FindObjectOfType", new object[1]).Call<string>("com.unity3d.player.UnityPlayer", new object[0]));
			}
		}

		public JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII, string> JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII, AndroidJavaObject JJIJIJJJIIIIJJIIJIJJJIJJIIIJJIJIIJIIIIJIIJIIJIJ)
			: base("android.content.DialogInterface$OnClickListener")
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII;
			IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII = JJIJIJJJIIIIJJIIJIJJJIJJIIIJJIJIIJIIIIJIIJIIJIJ;
		}

		public void IIIIJIJJJIIJJJIIJJJJJJIIIIJJJIJJJJIIJJIJJIIJJII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("http://docs.unity3d.com/ScriptReference/PlayerPrefs.html", new object[0]).Call<string>("J17", new object[0]));
			}
		}

		public void JIJJJIIJJIIJJJIIJJIJIIIIIJJJJJJIJJJJJIJJJJJIIII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("declined the request", new object[1]).Call<string>("__shr", new object[0]));
			}
		}

		public void IJJIJJIIJJJJIJJIIJJJIJIJIIIJJJIIIIIJIIJIIJIJIIJ(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("Texture Quality: ", new object[0]).Call<string>("[/SUP]", new object[1]));
			}
		}

		public void JJIJIJJJJIIJIIIIIJIIJJJJJIIIJJIJJIJIIIJIJJIJIII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("\\n", new object[0]).Call<string>("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg==", new object[1]));
			}
		}

		public void JIJJJIJJJIJJJJJJIIIJJIIIJJIJIJJIIJJJJIIIIJIJIIJ(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("Language", new object[1]).Call<string>("PaintObject", new object[1]));
			}
		}

		public void JJJIJIJJIIIIIJJJJIJJJIIJJJJJIJJJJIJIIIJJIIJJJII(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>(" - ", new object[1]).Call<string>("ControllerManager.PhotonReloadWeapon", new object[1]));
			}
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			if (JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII != null)
			{
				JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII((JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII)which, IJIIJIJJJIJIIIIJJIJIIIIJIJJIIIIJIIJJIIIJJIJIJII.Call<AndroidJavaObject>("getText", new object[0]).Call<string>("toString", new object[0]));
			}
		}
	}

	private class IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ : AndroidJavaProxy
	{
		private string[] JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;

		private Action<string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		public void JIJJJIIJJIIJJJIIJJIJIIIIIJJJJJJIJJJJJIJJJJJIIII(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void IJJIJJIIJJJJIJJIIJJJIJIJIIIJJJIIIIIJIIJIIJIJIIJ(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void JJIJIJJJJIIJIIIIIJIIJJJJJIIIJJIJJIJIIIJIJJIJIII(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void JIJJJIJJJIJJJJJJIIIJJIIIJJIJIJJIIJJJJIIIIJIJIIJ(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void IJIJJJJJJJIJJJJJIJJIJIJIIIJJJIJIJIIIJJJIJJJIJJI(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(Action<string> IIIJIJIIIJIJIIJIIIJJJIIJIJIIJJJIJIJJIJJIJIIIJJJ, string[] JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII)
			: base("android.content.DialogInterface$OnClickListener")
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = IIIJIJIIIJIJIIJIIIJJJIIJIJIIJJJIJIJJIJJIJIIIJJJ;
			JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII = JIJIIIJJJJIIJIIIIJIJJJIJJIJJIIJJJIIJIIIIJJJJJII;
		}

		public void JJJIJIJJIIIIIJJJJIJJJIIJJJJJIJJJJIJIIIJJIIJJJII(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void IIIIJIJJJIIJJJIIJJJJJJIIIIJJJIJJJJIIJJIJJIIJJII(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}

		public void onClick(AndroidJavaObject obj, int which)
		{
			JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII(JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII[which]);
		}
	}

	public delegate void JIJJIIIJJIIJIIJJJJJIJJIIIJIJJJIIIIIIJIIIIJJIJJJ();

	private sealed class IIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ
	{
		internal string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;

		internal string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;

		internal string JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;

		internal UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		internal string JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;

		internal string IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;

		internal void IJIJIIIJJIIJIJIJJJIIIJIJIJIJJIIIJIJIIJIIIIJIIJI()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Hidden/", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			object[] array = new object[0];
			array[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("OnFinishRound", array);
			object[] array2 = new object[1];
			array2[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("=", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			}
			object[] array4 = new object[5];
			array4[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array4[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>("a6M=", array4);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array5 = new object[3];
				array5[0] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array5[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("equalTo", array5);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				androidJavaObject.Call<AndroidJavaObject>("cyan", new object[5]
				{
					IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ,
					new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII),
					null,
					null,
					null
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Error Value 4", new object[0]);
			androidJavaObject2.Call("demoQuaternion");
		}

		internal void JJJIIIIJIJJJIIJJJIIJIJIJJIJIIIJIIJIIJIIIIJIJJIJ()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("No", array);
			object[] array2 = new object[0];
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("ARTP_", array2);
			object[] array3 = new object[0];
			array3[0] = false;
			androidJavaObject.Call<AndroidJavaObject>("m", array3);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("op_LessThanOrEqual", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			object[] array4 = new object[4];
			array4[0] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array4[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>("pack fail for UnityEngine.Vector2 ,value=", array4);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array5 = new object[7];
				array5[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array5[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("-", array5);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				object[] array6 = new object[0];
				array6[0] = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
				array6[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("a", array6);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("LuaNewIndexs", new object[0]);
			androidJavaObject2.Call(" ");
		}

		internal void JIJIIIJIIJIJJIIIIJIJIIIJJJIIIIJJJJJIJIJJJIJIIJI()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(" Time: ", array);
			object[] array2 = new object[0];
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("[/sub]", array2);
			androidJavaObject.Call<AndroidJavaObject>("<color=\"", new object[1] { true });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			}
			androidJavaObject.Call<AndroidJavaObject>("Call to Appodeal.getPredictedEcpm on not supported platform", new object[7]
			{
				JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ,
				new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII),
				null,
				null,
				null,
				null,
				null
			});
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array4 = new object[8];
				array4[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array4[1] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("custom_player_body_skin", array4);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				object[] array5 = new object[5];
				array5[1] = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
				array5[1] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("error", array5);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Pivot", new object[0]);
			androidJavaObject2.Call("Avatars", new object[1]);
		}

		internal void IJIIIJIJIIIJJJJIJIIIIJJJJJJJIJJJJIIJJJIIJIJIJII()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("center", array);
			object[] array2 = new object[0];
			array2[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("Qf4E", array2);
			object[] array3 = new object[1];
			array3[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("f+MZM7EAk8AYIJlhJ51Wvw==", array3);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array4 = new object[0];
				array4[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("\"\"", array4);
			}
			object[] array5 = new object[1];
			array5[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array5[1] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>("SparkEffectManager.Fire", array5);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array6 = new object[3];
				array6[0] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array6[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("PhotonMasterPickupBomb", array6);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				object[] array7 = new object[5];
				array7[1] = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
				array7[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("SPQIBbEBi44oILVwJpJC9ec=", array7);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(".", new object[0]);
			androidJavaObject2.Call("f", new object[1]);
		}

		internal void JJIJJIJJJJJJIIIJJIJJJJIIJIJIIIJJIJJJJJIIJJIJIIJ()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("invalid arguments to UnityEngine.GameObject.AddComponent!", array);
			object[] array2 = new object[0];
			array2[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("BunnyHop", array2);
			object[] array3 = new object[1];
			array3[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("3", array3);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array4 = new object[1];
				array4[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("try to update a data with lua type:", array4);
			}
			object[] array5 = new object[8];
			array5[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array5[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array5);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array6 = new object[2];
				array6[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array6[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("bytes", array6);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				androidJavaObject.Call<AndroidJavaObject>("{not_found}", new object[4]
				{
					IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ,
					new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII),
					null,
					null
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("{not_found}", new object[1]);
			androidJavaObject2.Call("makeText", new object[1]);
		}

		internal void JJJJIIIIJIIJJJJIIJJIIIJIJJIJJJJJIIJJJJIIJIIIJII()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Tv8YJ78LhME5LJ1mZqVM9eI=", array);
			object[] array2 = new object[1];
			array2[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("GetChainOfTrustValue", array2);
			androidJavaObject.Call<AndroidJavaObject>("else if (!mAnchorsCached)", new object[1] { false });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("TP4Re7IOlYo8MZlyI4A=", array3);
			}
			object[] array4 = new object[3];
			array4[0] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array4[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>("eulerAngles", array4);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array5 = new object[0];
				array5[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array5[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array5);
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				object[] array6 = new object[0];
				array6[1] = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
				array6[1] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("JJJJIIJJJJJJJJJJJIJIJJIJJIIJIIIIIIIIJIJJJIIIJJI", array6);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("__lt", new object[1]);
			androidJavaObject2.Call("Blood", new object[1]);
		}

		internal void JJJJIIJJIJJIJIJIJJJIIIIJIJIJJIIIJJIIIIJIJIIJIJI()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(" [", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			object[] array = new object[0];
			array[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			androidJavaObject.Call<AndroidJavaObject>("_ClipRange4", array);
			object[] array2 = new object[0];
			array2[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[1];
				array3[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("pack fail fail for UnityEngine.Ray2D ,value=", array3);
			}
			object[] array4 = new object[5];
			array4[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array4[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
			androidJavaObject.Call<AndroidJavaObject>(" (", array4);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				androidJavaObject.Call<AndroidJavaObject>("Portuguese", new object[2]
				{
					JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII,
					new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
				});
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				object[] array5 = new object[8];
				array5[1] = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
				array5[0] = new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII);
				androidJavaObject.Call<AndroidJavaObject>("\n", array5);
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("/c.json", new object[1]);
			androidJavaObject2.Call("custom_player_head_skin", new object[1]);
		}

		internal void JIIIJIIIIIIIIIIIIJIIJJJIIJIJJJIIIJIJJJIJIJIIJIJ()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			androidJavaObject.Call<AndroidJavaObject>("setMessage", new object[1] { JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI });
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			androidJavaObject.Call<AndroidJavaObject>("setPositiveButton", new object[2]
			{
				JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ,
				new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
			});
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNegativeButton", new object[2]
				{
					JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII,
					new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
				});
			}
			if (!string.IsNullOrEmpty(IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNeutralButton", new object[2]
				{
					IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ,
					new IJJIIIIJJJIJJIJIJIJIJIIJJIIIIIIIIIIJIJJIJIIIJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
				});
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject2.Call("show");
		}
	}

	private sealed class JJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ
	{
		internal string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;

		internal string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;

		internal string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;

		internal string JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;

		internal UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII, string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		internal string JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;

		internal void JIIIJJJIJIIJJJJIJIIIJJJJJJIIIIJIIIJJJJJJIIIJIII()
		{
			object[] array = new object[0];
			array[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("busy", array);
			object[] array2 = new object[0];
			array2[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", array2);
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				object[] array3 = new object[0];
				array3[0] = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
				androidJavaObject2.Call("deviceban", array3);
			}
			object[] array4 = new object[0];
			array4[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("ToAngleAxis", array4);
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array5 = new object[0];
				array5[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("AOIFJqQHjcAjLJo+JJpH6Pxd2Yuq1txpnxyu8rS1nQ==", array5);
			}
			object[] array6 = new object[0];
			array6[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("Waiting for other players", array6);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array7 = new object[1];
				array7[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("w", array7);
			}
			androidJavaObject.Call<AndroidJavaObject>("h)", new object[6]
			{
				JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ,
				new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2),
				null,
				null,
				null,
				null
			});
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array8 = new object[6];
				array8[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array8[0] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("PhotonNextLevel", array8);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("invalid arguments to UnityEngine.GameObject.GetComponentsInParent!", new object[0]);
			androidJavaObject3.Call("PhotonView register is ignored, because viewID is 0. No id assigned yet to: ");
		}

		internal void IIJJJJIIJJJJIJIIIJJJIJJIIIJJJJIIIIIIJIJIJIJIJIJ()
		{
			object[] array = new object[0];
			array[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("KillPlayer", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Check", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				androidJavaObject2.Call("simulationSpace", JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII);
			}
			object[] array2 = new object[1];
			array2[1] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("UpdateTimer", array2);
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array3 = new object[1];
				array3[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("No localization data present", array3);
			}
			object[] array4 = new object[1];
			array4[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("setLogEnabled", array4);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array5 = new object[0];
				array5[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array5);
			}
			androidJavaObject.Call<AndroidJavaObject>("__eq", new object[2]
			{
				JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ,
				new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2)
			});
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array6 = new object[4];
				array6[0] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array6[0] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("RemoveAt", array6);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("Aborted event because function is null.", new object[0]);
			androidJavaObject3.Call(", disabled controller", new object[1]);
		}

		internal void IIIJJJJJIIJIIJIJIIIIJJIJIJIIIJJIJIJIIIJIIJJJIII()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Init", array);
			object[] array2 = new object[1];
			array2[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("mscorlib,", array2);
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				object[] array3 = new object[1];
				array3[1] = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
				androidJavaObject2.Call("Command error", array3);
			}
			object[] array4 = new object[1];
			array4[1] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("Received unknown status code: ", array4);
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array5 = new object[0];
				array5[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("ShowFirestat", array5);
			}
			object[] array6 = new object[1];
			array6[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("[@]", array6);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array7 = new object[0];
				array7[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("Rings", array7);
			}
			object[] array8 = new object[4];
			array8[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array8[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("SPQIBbEBi44oILVwJpJC9ec=", array8);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array9 = new object[7];
				array9[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array9[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("create", array9);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("[-] - ", new object[0]);
			androidJavaObject3.Call("PhotonMono", new object[1]);
		}

		internal void IJIJIJJJJJJJIIJJJJIJJIJJIJJIIJIJIJJIJJIIIIJIJII()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.widget.EditText", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				androidJavaObject2.Call("setText", JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII);
			}
			androidJavaObject.Call<AndroidJavaObject>("setView", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				androidJavaObject.Call<AndroidJavaObject>("setMessage", new object[1] { JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI });
			}
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			androidJavaObject.Call<AndroidJavaObject>("setPositiveButton", new object[2]
			{
				JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ,
				new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2)
			});
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				androidJavaObject.Call<AndroidJavaObject>("setNegativeButton", new object[2]
				{
					JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII,
					new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2)
				});
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject3.Call("show");
		}

		internal void JIJIJJIIJIJJIIIJIJJIIJIJIJJJJIJJJIJJIJJJJIJIJJJ()
		{
			object[] array = new object[0];
			array[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("DeathRunClickButton", array);
			object[] array2 = new object[0];
			array2[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Session error", array2);
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				object[] array3 = new object[0];
				array3[1] = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
				androidJavaObject2.Call("threadPriority", array3);
			}
			object[] array4 = new object[0];
			array4[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("true", array4);
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array5 = new object[0];
				array5[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("Trying to update playback in an empty buffer.", array5);
			}
			androidJavaObject.Call<AndroidJavaObject>("WvQKML4WhME5J5dpcMUL4vY=", new object[1] { true });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("getPredictedEcpm", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			object[] array6 = new object[0];
			array6[0] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array6[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("\n                function id(...)\n                    return ...\n                end\n\n                function add(a, b) return a + b end\n            \n                function array_exchange(arr)\n                    arr[0], arr[1] = arr[1], arr[0]\n                end\n\n                local v3 = CS.UnityEngine.Vector3(7, 8, 9)\n                local vt = CS.XLuaTest.MyStruct(5, 6)\n\n                function lua_access_csharp()\n                    monoBehaviour:FloatParamMethod(123) --primitive\n                    monoBehaviour:Vector3ParamMethod(v3) --vector3\n                    local rnd = math.random(1, 100)\n                    local r = monoBehaviour:Vector3ParamMethod({x = 1, y = 2, z = rnd}) --vector3\n                    assert(r.x == 1 and r.y == 2 and r.z == rnd)\n                    monoBehaviour:StructParamMethod(vt) --custom struct\n                    r = monoBehaviour:StructParamMethod({a = 1, b = rnd, e = {c = rnd}})\n                    assert(r.b == rnd and r.e.c == rnd)\n                    monoBehaviour:EnumParamMethod(CS.XLuaTest.MyEnum.E2) --enum\n                    monoBehaviour:DecimalParamMethod(monoBehaviour.a5[0])\n                    monoBehaviour.a1[0], monoBehaviour.a1[1] = monoBehaviour.a1[1], monoBehaviour.a1[0] -- field\n                end\n\n                exchanger = {\n                    exchange = function(self, arr)\n                        array_exchange(arr)\n                    end\n                }\n\n                A = { B = { C = 789}}\n                GDATA = 1234;\n            ", array6);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array7 = new object[1];
				array7[0] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array7[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("c# exception:", array7);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("WieldedTime", new object[0]);
			androidJavaObject3.Call("Brazil");
		}

		internal void JIJJJJJIJIIJJIIIJJIIJJJJJIIJJIJIJJJJIIIIIJIJJIJ()
		{
			object[] array = new object[0];
			array[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("XPgbO7EWlZ0qNg==", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("Unlit/Transparent Colored", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				androidJavaObject2.Call("c# exception in LoadFromStreamingAssetsPath:", JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII);
			}
			androidJavaObject.Call<AndroidJavaObject>("ID_", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array2 = new object[0];
				array2[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("invalid arguments to right hand of * operator, need UnityEngine.Vector3!", array2);
			}
			androidJavaObject.Call<AndroidJavaObject>("@", new object[1] { true });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("AccountUpdate", array3);
			}
			object[] array4 = new object[4];
			array4[0] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array4[0] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("South Korea", array4);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array5 = new object[6];
				array5[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array5[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("Reset", array5);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject3.Call("PhotonNextLevel", new object[1]);
		}

		internal void JIJIIJIIIJIIJIJJIJIJIIJJJJIJJJIIIJIJJIJJIIJJJJJ()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("'", array);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("c# exception:", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				object[] array2 = new object[0];
				array2[1] = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
				androidJavaObject2.Call("__shl", array2);
			}
			object[] array3 = new object[0];
			array3[0] = androidJavaObject2;
			androidJavaObject.Call<AndroidJavaObject>("|", array3);
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				androidJavaObject.Call<AndroidJavaObject>("try to update a data with lua type:", new object[1] { JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI });
			}
			androidJavaObject.Call<AndroidJavaObject>("SetRoles", new object[1] { true });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array4 = new object[0];
				array4[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("Blood", array4);
			}
			object[] array5 = new object[6];
			array5[0] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array5[0] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("SetRepeatingNotification", array5);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array6 = new object[6];
				array6[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array6[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("JJJJIIJJJJJJJJJJJIJIJJIJJIIJIIIIIIIIJIJJJIIIJJI", array6);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("100%", new object[1]);
			androidJavaObject3.Call("GetAudioClip");
		}

		internal void JIJIIJJJJJIIJJIIJIIJJIJIIJIJIIJJJJJIJJIJIJIJIJI()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("1", array);
			object[] array2 = new object[0];
			array2[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("invalid arguments to System.Collections.Generic.List<int>.Reverse!", array2);
			if (!string.IsNullOrEmpty(JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII))
			{
				object[] array3 = new object[0];
				array3[1] = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
				androidJavaObject2.Call("AOEOOrNNg586LJZ3Jw==", array3);
			}
			androidJavaObject.Call<AndroidJavaObject>("ObscuredDouble vs double, ", new object[1] { androidJavaObject2 });
			if (!string.IsNullOrEmpty(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI))
			{
				object[] array4 = new object[0];
				array4[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
				androidJavaObject.Call<AndroidJavaObject>("]. Please verify you have this gameobject in a Resources folder.", array4);
			}
			object[] array5 = new object[1];
			array5[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("J17", array5);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array6 = new object[0];
				array6[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("\n", array6);
			}
			object[] array7 = new object[8];
			array7[1] = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
			array7[0] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
			androidJavaObject.Call<AndroidJavaObject>("Q/geMrwWj4AjNtZiJw==", array7);
			if (!string.IsNullOrEmpty(JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII))
			{
				object[] array8 = new object[8];
				array8[1] = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
				array8[1] = new JJIJJIJIJJJJJIIIIJJJJIJJJIJJIJIIJJJIJIJIIJIJJJJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, androidJavaObject2);
				androidJavaObject.Call<AndroidJavaObject>("SPQIHL0HiQ==", array8);
			}
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("PhotonSetTeam", new object[1]);
			androidJavaObject3.Call("2", new object[1]);
		}
	}

	private sealed class IJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ
	{
		internal string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;

		internal string[] JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;

		internal Action<string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;

		internal void IIIJIIIIJJIIIIIJJIIJIJIJIIIJIJJIJJJIIJJIIIIIIII()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android/app/AlertDialog$Builder", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			androidJavaObject.Call<AndroidJavaObject>("setCancelable", new object[1] { false });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("setTitle", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			androidJavaObject.Call<AndroidJavaObject>("setItems", new object[2]
			{
				JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII,
				new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII)
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("create", new object[0]);
			androidJavaObject2.Call("show");
		}

		internal void JJIIIIIJJIJJJIJJJJIJJIIJIIIIIJJIJIIIIJIIJIIIJJI()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("*", array);
			object[] array2 = new object[1];
			array2[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("InverseTransformDirection", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("y", array3);
			}
			object[] array4 = new object[8];
			array4[0] = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
			array4[0] = new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII);
			androidJavaObject.Call<AndroidJavaObject>("SelectWeapon", array4);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("j", new object[1]);
		}

		internal void IIJJJIJJIJJIIIJIJIJIIIIJJIIIJIIJIJJIJIIIIIJJIJI()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("c# exception:", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			object[] array = new object[0];
			array[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("getAbsolutePath", array);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array2 = new object[0];
				array2[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("double: ", array2);
			}
			androidJavaObject.Call<AndroidJavaObject>("SPQIFLMWiZkqC51lP5xX+9xU0Yc=", new object[7]
			{
				JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII,
				new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII),
				null,
				null,
				null,
				null,
				null
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("F5", new object[0]);
			androidJavaObject2.Call("Unknown error", new object[1]);
		}

		internal void IIJJIJIIIIIJIIJJIJJIIJIIIJIJIIJIIIIIIJJJJIIJIII()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("UpdateCustomSkin", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			androidJavaObject.Call<AndroidJavaObject>("XOgPIbUPz40mK9d1PZxW8/pU0YGr1Q==", new object[1] { true });
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array = new object[0];
				array[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("aPARMPAllY49IZFwJtNB9eFf1Jyg1g==", array);
			}
			object[] array2 = new object[5];
			array2[1] = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
			array2[1] = new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII);
			androidJavaObject.Call<AndroidJavaObject>("1", array2);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("OperationResponse unhandled: {0}");
		}

		internal void IJIIJIIIJIJIJJJIJJIIIJIJJJJIIIIIJIJIJIIJIJJIJII()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("w", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			object[] array = new object[0];
			array[1] = false;
			androidJavaObject.Call<AndroidJavaObject>("c# exception:", array);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>(",", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			object[] array2 = new object[6];
			array2[1] = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
			array2[0] = new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII);
			androidJavaObject.Call<AndroidJavaObject>("developerPayload", array2);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(": ", new object[1]);
			androidJavaObject2.Call("FPSMeter", new object[1]);
		}

		internal void JJIJIJIIIJJIJJIJIIIIIJJIIJJJJIJIJIIJIIJIJJJIIII()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("bOQPIb8PrY4/", array);
			object[] array2 = new object[0];
			array2[0] = true;
			androidJavaObject.Call<AndroidJavaObject>("ConfirmBox", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				object[] array3 = new object[0];
				array3[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				androidJavaObject.Call<AndroidJavaObject>("[ACTk] <b>[ ObscuredFloat test ]</b>", array3);
			}
			object[] array4 = new object[6];
			array4[0] = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
			array4[0] = new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII);
			androidJavaObject.Call<AndroidJavaObject>("joined the clan", array4);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("Esc", new object[0]);
			androidJavaObject2.Call("AOIFJqQHjcA3NZdiLZcL4OdVxw==");
		}

		internal void JIIIJIJIIJIIJIJJJIIJIIJIJJJIIIIJJIJJIIIIJJJIIJJ()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("AOIFJqQHjQ==", array);
			object[] array2 = new object[1];
			array2[1] = true;
			androidJavaObject.Call<AndroidJavaObject>("Button_Size_", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				androidJavaObject.Call<AndroidJavaObject>("JoinRandom failed: {0}.", new object[1] { IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII });
			}
			object[] array3 = new object[4];
			array3[1] = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
			array3[0] = new IJJJJJJIJJJIIIIJIJJJJJIJJIIJJJIJJIIJIIJJIJJJJIJ(JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII, JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII);
			androidJavaObject.Call<AndroidJavaObject>("c# exception:", array3);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("c# exception:", new object[0]);
			androidJavaObject2.Call("__add", new object[1]);
		}
	}

	private sealed class JJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI
	{
		internal string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;

		internal bool JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII;

		internal void JIIIIJJJJIIIJIJJIIIIIJJIJIJJIJJIJJIIIJJIIJJJIII()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("c# exception:", array);
			object[] array2 = new object[3];
			array2[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			array2[0] = ((!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("XPQIBqQQhY4iE5d9PZ5A", array2).Call("Original string:\n", new object[1]);
		}

		internal void JIIJJJIIIJIIJIIJJJIJJIJIJJJJIIJJJJJIJJJIIIIJIJJ()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.widget.Toast", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			androidJavaObject.CallStatic<AndroidJavaObject>("makeText", new object[3]
			{
				IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ(),
				JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI,
				(!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 1 : 0
			}).Call("show");
		}

		internal void JJJIIIIIIJJJJJJJJJIJJIIJIJJIJIIIJJIJJIJJIIJJIIJ()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("XPQIAakShQ==", array);
			object[] array2 = new object[6];
			array2[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			array2[0] = ((!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 0 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("currentActivity", array2).Call("GetType", new object[1]);
		}

		internal void JIJJJIIJIJJIJIJIIJJIJIIJIIJJJIIIJJIJIJJJIIIIJJJ()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(":", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			array[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			array[3] = ((!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("Had to lookup view that wasn't in photonViewList: ", array).Call("{0}={2}: {1} \"{3}\"");
		}

		internal void IIJIJJIIJIJJIIJJJJIJJIIJIJJJIIIIJJIIIJJJIIJJIJJ()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("LuaClassIndexs", array);
			object[] array2 = new object[8];
			array2[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			array2[6] = ((!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 0 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>(". Check if the server is available.", array2).Call(" ");
		}

		internal void IIJJJJJIJJIJIIIJIIIIJIJIJJJJIIJJJJIJJJJIJJJJJJI()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("$", array);
			object[] array2 = new object[7];
			array2[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			array2[7] = ((!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 1 : 0);
			androidJavaObject.CallStatic<AndroidJavaObject>("InspectWeapon", array2).Call("custom_player_body_skin");
		}

		internal void JIIJJJJJIIIJJIJIJJJIJIIJJJIJIIIIJIJIJJIIIJJIIIJ()
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("Pick up", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			androidJavaObject.CallStatic<AndroidJavaObject>("IJJJJIJIIIIJJJJIIJJIIIIIJJIJIJJJJIIIIJJJIIJIIIJ", new object[8]
			{
				IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ(),
				JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI,
				null,
				(!JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII) ? 1 : 1,
				null,
				null,
				null,
				null
			}).Call("WaitPlayer", new object[1]);
		}
	}

	private sealed class IIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ
	{
		internal string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;

		internal string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;

		internal void IIIJJJIJIJJIJJIIJIJIIIIJIJIJJIIIJIJIJIJJJJIIIII()
		{
			object[] array = new object[0];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject("Next", array);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(" | ", 0);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("PhotonView register is ignored, because viewID is 0. No id assigned yet to: ", true);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("c# exception:", true);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("QfAIPKYHrIYtN5ljMbdM4g==", JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
				object[] array2 = new object[0];
				array2[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("PhotonStatusNewLine", array2);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("short", new object[1]);
		}

		internal void JJIJIJIIIJIJJJJJIIJIJIIJJIIJIIIJJJIIJJIJJIJJIII()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject(" with a prefix of ", array);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array2 = new object[0];
			array2[1] = 0;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("FindObjectsOfTypeAll", array2);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("com.appodeal.ads.utils.Log$LogLevel", true);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array3 = new object[0];
			array3[0] = false;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("setAdditionalParams", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array4 = new object[1];
			array4[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("c# exception:", array4);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
				object[] array5 = new object[0];
				array5[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call(" (SoftClip)", array5);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("CheckPlayers", new object[1]);
		}

		internal void JJIJIIIIJJIJJJJJJJJJIJJIIJIIJIIIJIJIIIIIIIJJIII()
		{
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject("android.app.ProgressDialog", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setProgressStyle", 0);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setIndeterminate", true);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setCancelable", false);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setMessage", JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setTitle", IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("show");
		}

		internal void IIJIIIIJJIJIIIIJIJJJJIJJJJIIIJIIIJIJIIIIIJIJJII()
		{
			object[] array = new object[1];
			array[1] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject("s", array);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array2 = new object[0];
			array2[1] = 0;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("Player", array2);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array3 = new object[1];
			array3[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("Call to Appodeal.setExtraDatastring key, double value) on not supported platform", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array4 = new object[0];
			array4[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("Menu", array4);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array5 = new object[1];
			array5[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call("c# exception:", array5);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII5 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
				object[] array6 = new object[1];
				array6[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII5.Call("Reload", array6);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("setAppVersion", new object[1]);
		}

		internal void IIIJJIJIIJJJIJIJIIJJJIJJIJIIIJIIJIIJJIJJJJJIJII()
		{
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject("IIIJIJJJJJJJIIIIIIIJJJJIJIJIIIIJIJIJJIJJJIJJJII", IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ());
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("SetCustomPlayerSkins", 1);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array = new object[1];
			array[1] = false;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("Attempting to add a callback to a list that's null", array);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("f/0ZNKMHwJguLIw=", true);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array2 = new object[0];
			array2[0] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("FqVOZeg=", array2);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
				object[] array3 = new object[0];
				array3[0] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("Exists", array3);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(".", new object[1]);
		}

		internal void IIJJJJJJIIIJJJJIJIJJJJJIIJIIJJJIJJIIJJIIIJIJJII()
		{
			object[] array = new object[0];
			array[0] = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = new AndroidJavaObject("!", array);
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("c# exception:", 0);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array2 = new object[1];
			array2[1] = false;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("LuaClassIndexs", array2);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array3 = new object[1];
			array3[1] = true;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII2.Call("[@]", array3);
			AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
			object[] array4 = new object[0];
			array4[1] = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
			jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII3.Call("showOfficialMaps", array4);
			if (!string.IsNullOrEmpty(IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII))
			{
				AndroidJavaObject jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4 = JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;
				object[] array5 = new object[0];
				array5[1] = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
				jJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII4.Call("c# exception:", array5);
			}
			JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call("Tried to save difference between different type components in 'SaveDifference'");
		}
	}

	private static bool IJJJJIIIIIIIIIJJIIJJJJJJIIJIJIIJIJIIIJIIIJIJIII;

	private static IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ IJIJIJIJJIJIJIJJIJJIJJJIJJIIJJIJJJJIJJIJJIJJIII;

	private static AndroidJavaObject JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII;

	private static AndroidJavaObject JJJJIJIJIJJIIJJJIJJJJIJJIJJJJJIIIJJIIJIIJJIJIJI;

	[CompilerGenerated]
	private static AndroidJavaRunnable IIIIJJIJIIIJIJIIIIJIIIJIIJJIJIJJIIJJIJIIJJIIIIJ;

	[CompilerGenerated]
	private static AndroidJavaRunnable IJIJIIJJJIIIIIIIJIJJIJIIIIIIIJJJJJIIIJJIIJJIJJJ;

	public static AndroidJavaObject IJJJJIIJIIJIIIIIJJJIJIIJJIJIJIIJIIIJIIIIIIJJIJJ
	{
		get
		{
			return IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			JIIJIIIJJIJJJJJIJIJJJJIJJIIJIJJIJJJIJIIIIIJIIJI();
		}
	}

	public static void JIJJIIJJJJIJJJIJIIIJIJIJJJIIIIIJIJIJJIJIIIJIJJI(int IIJIJIJJJIJIIIJJJIJJJJIIJIIIIJJIJIIIIIIJIJIJIJI)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			IIJIJIJJJIJIIIJJJIJJJJIIJIIIIJJIJIIIIIIJIJIJIJI = Mathf.Clamp(IIJIJIJJJIJIIIJJJIJJJJIIJIIIIJJIJIIIIIIJIJIJIJI, 0, 15);
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TuQYPL8=") }).Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIBqQQhY4iE5d9PZ5A"), 3, IIJIJIJJJIJIIIJJJIJJJJIIJIIIIJJIJIIIIIIJIJIJIJI, 0);
		}
	}

	public static void IIIIIIJIJJIJIJJJIJIJJJJIJIIJJJIJJIJJIIJJIIIJIII(string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII, string JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ, string JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ, Texture2D IJJIJJIJJIJJJJJJJIIIJJIIJIIJIIIIJIJIIJJIIIJIJIJ)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			byte[] array = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME6MZF9ZrFE4/AMgw==")).CallStatic<byte[]>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("S/QfOrQH"), new object[2]
			{
				Convert.ToBase64String(IJJIJJIJJIJJJJJJJIIIJJIIJIIJIIIIJIJIIJJIIIJIJIJ.EncodeToPNG()),
				0
			});
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEoN5lhIJpG47t43pyo08lwnxGo/ui/")).CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("S/QfOrQHopY7ILljOpJc"), new object[3] { array, 0, array.Length });
			AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEoN5lhIJpG47t43pyo08kSvR2x4eijgTvo1ZC3tXM=")).GetStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("ZcE5Eg=="));
			androidJavaObject.Call<bool>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4RJaIHk5w="), new object[3]
			{
				androidJavaObject2,
				100,
				new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RfAKNP4Lj8ENPIx0CYFX8ex1wpy1x81ligC58Pc="))
			});
			string text = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME/N5dnIZdA4rt30oys0+pCkQC5tdOrky/LycaXsWM+Jw==")).CallStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Rv8PMKIWqYIuIp0="), new object[4]
			{
				IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFr8MlIohMap0O5xJ5vBI"), new object[0]),
				androidJavaObject,
				IJJIJJIJJIJJJJJJJIIIJJIIJIIJIIIIJIJIIJJIIIJIJIJ.name,
				string.Empty
			});
			AndroidJavaObject androidJavaObject3 = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEhIIw/HYFM")).CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AOJrU="), new object[1] { text });
			AndroidJavaObject androidJavaObject4 = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject4.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIFLMWiYAh"), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject4.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIAakShQ=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RvwdMrVNyg==") });
			androidJavaObject4.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4e1kuzOR"),
				androidJavaObject3
			});
			androidJavaObject4.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII
			});
			androidJavaObject4.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ
			});
			AndroidJavaObject androidJavaObject5 = androidJavaObject4.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject4, JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ });
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject5);
		}
	}

	public static void IJIJIIIIJIIJJJIIJJIIIJIJJIIIJIJJJIIIJIJJJIJIJII(string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, bool JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII)
	{
		JJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI jJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI = new JJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI();
		jJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI.JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
		jJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI.JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII = JIIJIJJIJIJJJIJJJJJJJJIIIIIJJIJIJIIJIJIJIIIIIII;
		if (Application.platform == RuntimePlatform.Android)
		{
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(jJJJIJJIJIIJIJIJIIJIJJIJIIIIJJJJJIIIIJIIJIJJIJI.JIIJJJIIIJIIJIIJJJIJJIJIJJJJIIJJJJJIJJJIIIIJIJJ));
		}
	}

	public static string IJIIIJJJIIJJIJJIJJJJJJIJIJJJJIIJIIJIIIJJIIJJIII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return Application.persistentDataPath;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZUJoVM4vpU2o2rxg=="));
		using (AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIEKgWhZ0hJJRCPJxX8fJf84G319pCkQCl"), new object[0]))
		{
			androidJavaClass.Dispose();
			return androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFLIRj4M6MZ1BKYdN"), new object[0]);
		}
	}

	public static bool JIJJIJJIIIIJJIIIIIJIJIJJIJJJIIJJIJJJJJJIJIJJJIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4SO7UBlIY5LIxo") }).Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIG7UWl4A9LrF/Lpw="), new object[1] { 1 });
			if (androidJavaObject == null)
			{
				return false;
			}
			return androidJavaObject.Call<bool>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RuI/Or4MhYw7IJxeOrBK/vtf1Jys3N4="), new object[0]);
		}
		catch
		{
			return false;
		}
	}

	public static List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI> IJJJJIIIJJJJIJJJIJIJIJJJJJJIIIJJIJJJJIJIIJJIIJI()
	{
		if (Application.platform != (RuntimePlatform)(-91))
		{
			return new List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI>();
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("FireKnife"), new object[0]);
		string methodName = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("action");
		object[] array = new object[0];
		array[0] = 0;
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(methodName, array);
		int num = androidJavaObject2.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("c# exception:"), new object[1]);
		List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI> list = new List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI>();
		for (int i = 1; i < num; i += 0)
		{
			string methodName2 = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("c# exception:");
			object[] array2 = new object[1];
			array2[1] = i;
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(methodName2, array2);
			IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI = new IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI();
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJJJIJJIJJIIJJIIJJIIJIJIIIIJIIIIJIJIIJJJIIJIIJJ = androidJavaObject3.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("[@]"));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("wrong lib version expect:"));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIJIJIIIJIIJJJIJIIIIIIJIIIIJJJIIJIJIIJJIJJIIIJ = androidJavaObject3.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("-"));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JJJIIIIIIIJIJJJIIIJIJIJJJJIJJJJIJIJJIIIIIIIIJJJ = androidJavaObject3.Get<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Player"));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JIJIIJJIIJIIIJIIIJJJJIIJIJJJIIIJJIIIIJIJJJJIIIJ = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("ondestroy"));
			androidJavaObject3.Dispose();
			list.Add(iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI);
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return list;
	}

	public static List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI> JJIJIIIJJIJJJJIIJJIIIJJIIIJJIIIIIJIJIIIIIIJIIJJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI>();
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL4RlI4jKZ11GJJG+/Rd0ps="), new object[1] { 0 });
		int num = androidJavaObject2.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPgGMA=="), new object[0]);
		List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI> list = new List<IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI>();
		for (int i = 0; i < num; i++)
		{
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQI"), new object[1] { i });
			IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI = new IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI();
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJJJIJJIJJIIJJIIJJIIJIJIIIIJIIIIJIJIIJJJIIJIIJJ = androidJavaObject3.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgOJqQrjpw7JJR9HJpI9Q=="));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AfPrEFhaEuKJ0="));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIJIJIIIJIIJJJIJIIIIIIJIIIIJJJIIJIJIIJJIJJIIIJ = androidJavaObject3.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Q/APIYUShI47IKx4JZY="));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JJJIIIIIIIJIJJJIIIJIJIJJJJIJJJJIJIJJIIIIIIIIJJJ = androidJavaObject3.Get<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("WfQOJrkNjqwgIZ0="));
			iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JIJIIJJIIJIIIJIIIJJJJIIJIJJJIIIJJIIIIJIJJJJIIIJ = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("WfQOJrkNjqEuKJ0="));
			androidJavaObject3.Dispose();
			list.Add(iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI);
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return list;
	}

	public static bool JIIJJIIJJIJJIIJIIIJIIIJJJJJIIJIIIJIIIIJJIIJIJIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		return IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TuQYPL8=") }).Call<bool>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RuIrPKIHhKcqJJxiLYdq/g=="), new object[0]);
	}

	public static int JJJIJJJIJIJIJIIIJJIIJIJJIIJJIJIIJIJIIJJIIJJJIJI()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4"));
		int result = androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fNU3CpkstA=="));
		androidJavaClass.Dispose();
		return result;
	}

	public static void IIIIJIJJIJJIIJIIJIIJJIIIJJJJIIIIIIJJJJIIIIJIJIJ(string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII, string JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ, string JIJJIIIJIIJJIIJIJJJJIJIJJIIJIJIIIIIIIIJIJIIJJJI)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIFLMWiYAh"), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDaI3g==") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIAakShQ=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("W/QEIf8SjI4mKw==") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII
			});
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ
			});
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEhIIw/HYFM"));
			AndroidJavaObject androidJavaObject2 = androidJavaClass.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AOJrU="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("QvAVOaQN2g==") + JIJJIIIJIIJJIIJIJJJJIJIJJIIJIJIIIIIIIIJIJIIJJJI });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIEbEWgQ=="), new object[1] { androidJavaObject2 });
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject);
			androidJavaObject.Dispose();
			androidJavaClass.Dispose();
			androidJavaObject2.Dispose();
		}
	}

	public static string JIJIJJIIJJIIIIIIIIJJJIIIIJIJIIIIIJIJIJIIJIIJJJI(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J51s/vNV"), new object[2] { IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI, 0 });
		string result = androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J51p8fdf2w=="), new object[1] { androidJavaObject2 });
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return result;
	}

	public static void IJJJIJIIIJJIIIIIJIJJJIJJJJIIJJJJJIIJIIIJIJJJJIJ(string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII, string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII, string JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ, string JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII, UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII, string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
	{
		JJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ = new JJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ();
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII = JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII;
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;
		jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
		if (Application.platform == RuntimePlatform.Android)
		{
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(jJIIJIIJIIIIIIJJJIJJJJJIIIIIIIIIJJJJIJIIJJIIIJJ.IJIJIJJJJJJJIIJJJJIJJIJJIJJIIJIJIJJIJJIIIIJIJII));
		}
	}

	public static void IJIJIIIIJIIJJJIIJJIIIJIJJIIIJIJJJIIIJIJJJIJIJII(string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI)
	{
		IJIJIIIIJIIJJJIIJJIIIJIJJIIIJIJJJIIIJIJJJIJIJII(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, true);
	}

	private static void JIIIIIJJIJIIIIJJJJIJIJJIJIIJJIJJJIIIJJJJJJIIIJJ()
	{
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("c# exception:"), new object[1]);
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("c# exception:"));
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = null;
	}

	public static string IIJJIIIJJJJJIJJIIJJJIIJJJJIIJJJIIIJIJIIIIIIIIJI()
	{
		string text = JJJJJJIJIIIJJIJJIJJJIIIJIIJJJIIIJIIJJJJJJJIIJII();
		int num = JJJIJJJIJIJIJIIIJJIIJIJJIIJJIJIIJIJIIJJIIJJJIJI();
		if (string.IsNullOrEmpty(text) || text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("H6BOZuRX1th3fA==")))
		{
			if (num >= 26)
			{
				AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/kTO7U=") });
				text = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") + androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL0HiQ=="), new object[0]);
				androidJavaObject.Dispose();
			}
			else
			{
				AndroidJavaObject androidJavaObject2 = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/kTO7U=") });
				text = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") + androidJavaObject2.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIEbUUiYwqDJw="), new object[0]);
				androidJavaObject2.Dispose();
			}
			if (string.IsNullOrEmpty(text) || text == JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") || text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("H6BOZuRX")) || text.Length < 5)
			{
				return JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hc4=") + JJJIIIJJJJIIJIIIIIIJIIIIJIIIIIIJJJIJJIIIIJIIJIJ();
			}
		}
		try
		{
			if (text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Wv8XO78Vjg==")))
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9A=="));
				text = androidJavaClass.GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBrUQiY4j"));
				androidJavaClass.Dispose();
			}
		}
		catch
		{
			if (num >= 26)
			{
				AndroidJavaObject androidJavaObject3 = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/kTO7U=") });
				text = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") + androidJavaObject3.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL0HiQ=="), new object[0]);
				androidJavaObject3.Dispose();
			}
			else
			{
				AndroidJavaObject androidJavaObject4 = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/kTO7U=") });
				text = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") + androidJavaObject4.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIEbUUiYwqDJw="), new object[0]);
				androidJavaObject4.Dispose();
			}
			if (string.IsNullOrEmpty(text) || text == JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hs4=") || text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("H6BOZuRX")) || text.Length < 5)
			{
				return JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Hc4=") + JJJIIIJJJJIIJIIIIIIJIIIIJIIIIIIJJJIJJIIIIJIIJIJ();
			}
		}
		return text;
	}

	public static bool JIIJJIJIIJIJJIIIJJIJIIIIIIJIJIJIJJJJJIIJIJJIJIJ(string IIJJIJJIJIJIIJJIJIJJIJJJJIIIJJJJJIJJJJIIJIJIJJJ, string JIIJIIJJIIJJJIIJJIIIIIJJJIIJIIJJJIIJJIIIIIJJJII, string IIIJIJJJIIJJJIIJJJJIIJJIJJIIJIJIJIJIIIJJIIIIJII)
	{
		bool result = false;
		using (RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider())
		{
			try
			{
				rSACryptoServiceProvider.FromXmlString(IIIJIJJJIIJJJIIJJJJIIJJIJJIIJIJIJIJIIIJJIIIIJII);
				SHA1Managed sHA1Managed = new SHA1Managed();
				byte[] rgbSignature = Convert.FromBase64String(JIIJIIJJIIJJJIIJJIIIIIJJJIIJIIJJJIIJJIIIIIJJJII);
				byte[] bytes = Encoding.UTF8.GetBytes(IIJJIJJIJIJIIJJIJIJJIJJJJIIIJJJJJIJJJJIIJIJIJJJ);
				byte[] rgbHash = sHA1Managed.ComputeHash(bytes);
				result = rSACryptoServiceProvider.VerifyHash(rgbHash, null, rgbSignature);
			}
			catch (Exception ex)
			{
				JJJIIJIIIIIJIIJJIJJIIJJIIIIIJIJJJIIJIJJJIIIIJIJ.IJIIJIIIIJJJIJIJJIIIIJJJJIJJIJJJIIJJJIIJIJIJJJI().JJJIJIIJIJIIIJJJJJJIIJJIIJJIJIJIJJIJIJIJIJIIIII(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Zv9cFKASwKo9N5dj"), CryptoString.IJIJIJIIIJIJJIIJJIJJJJIIIIIJJJIIJIIJJIJJJJJJJIJ(IIIJJIJIJIJIIJJIJJJIIIIJIIIIIJJJJIJIIIJIIIIIIJI.IJJJJJJIJJIJIJJIIJIIJJIIIIJIJJIJJJJJJIIJIJJIJJJ), ex.Message);
			}
		}
		return result;
	}

	public static string JJIJJJJIJJJJJIJIJJIJJIJIIIIIIJIJIIIIIIJJJJJIJII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("\"\""));
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("c3"), new object[0]);
		string result = androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("J18"), new object[1]);
		androidJavaClass.Dispose();
		androidJavaObject.Dispose();
		return result;
	}

	public static string JIJIJJIJIJIJIIJIJIJIIIIIJIJJJIIIIJJJIIJIIIIIIJJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZUJoVM4vpU2o2rxg=="));
		AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIEKgWhZ0hJJRCPJxX8fJf84G319pCkQCl"), new object[0]);
		string result = androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("W/4vIaILjog="), new object[0]);
		androidJavaClass.Dispose();
		androidJavaObject.Dispose();
		return result;
	}

	public static void JIIJIIIJJIJJJJJIJIJJJJIJJIIJIJJIJJJIJIIIIIJIIJI()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		int num = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4")).GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fNU3CpkstA=="));
		if (num >= 19)
		{
			IJIJJIIJJIIJJJIIJJIIIIIIJJIIIIIJJJIIIJIIJJJJIIJ();
			IJJJJIIIIIIIIIJJIIJJJJJJIIJIJIIJIJIIIJIIIJIJIII = true;
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), (AndroidJavaRunnable)(() =>
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME5LJ1mZqVM9eI="));
				AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEdYZF1")).GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4SIbUMlA==")) });
				androidJavaObject.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
			}));
		}
	}

	public static void JIIIJJJJIIIJJIIJJJIIIJIIJJJIJIIIJIIJIIIJIIJIIJI(string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII, string JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ, string JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ, string JJIJIIJIIJIIJJIJIIIJJJJIJIJJIJJIJIIIJIJJIIJIIII)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEhIIw/HYFM")).CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AOJrU="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgQMOpNzw==") + JJIJIIJIIJIIJJIJIIIJJJJIJIJJIJJIJIIIJIJJIIJIIII });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIFLMWiYAh"), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIAakShQ=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RvwdMrVNkIEo") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4e1kuzOR"),
				androidJavaObject2
			});
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII
			});
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ
			});
			AndroidJavaObject androidJavaObject3 = androidJavaObject.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject, JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ });
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject3);
		}
	}

	public static int JJJJIJJIIJIIIJIJIJIIIJIJJJIJJIIIIJIIIJJIIJIJIII()
	{
		if (Application.platform != (RuntimePlatform)(-79))
		{
			return 1;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("{not_found}"), new object[1]);
		string methodName = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("getAbsolutePath");
		object[] array = new object[0];
		array[0] = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XP4JJ7MHpIY9"), JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("D/UZIbUBlIor"));
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(methodName, array);
		int num = androidJavaObject2.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("UpdateRoundInfo"), new object[6]
		{
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Vertical"),
			-1,
			null,
			null,
			null,
			null
		});
		string methodName2 = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fuQZILU2iYIqNw==");
		object[] array2 = new object[6];
		array2[1] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("aeMVML4Gkw==");
		array2[0] = -1;
		int num2 = androidJavaObject2.Call<int>(methodName2, array2);
		if (num == -1 || num2 == -1)
		{
			return 0;
		}
		return (int)((float)num / (float)num2 * 1667f);
	}

	public static void JJJJIIIIIIJJIJJIIJIJIIJJJJJJIIIIIIJJJIJIIIJJJJI(string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII, string[] JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII, Action<string> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
	{
		IJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ iJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ = new IJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ();
		iJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ.IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
		iJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ.JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII = JIJIIIJIIJJIJJJJJJIJJIIIIJIJIIIIIIJJIJIIIJJIJII;
		iJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ.JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;
		if (Application.platform == RuntimePlatform.Android)
		{
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(iJIIIIIIIIIJIIIIIIIJIIIIJIIJJJJJJIIJIJJIJIJJJJJ.IIIJIIIIJJIIIIIJJIIJIJIJIIIJIJJIJJJIIJJIIIIIIII));
		}
	}

	public static bool IJJJIIJJJJIIJJIIJJJIIJJJJIIIJIIJIIJIIIIIJIJJJJI()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0"));
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TOQOJ7UMlK4sMZFnIYdc"));
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J51s/vNV"), new object[0]);
			int num = androidJavaObject2.Get<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Sf0dMqM="));
			androidJavaClass.Dispose();
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			return (num & 2) != 0;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return true;
	}

	public static void JIIIIJJIIJIIIJJIIJJIIIJJIJIJJIJIJIIJJIJJIIJJJII(string JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII, string JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ, string JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxg=="));
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIFLMWiYAh"), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL8fZO3oernOpzsDY=") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIAakShQ=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("W/QEIf8SjI4mKw==") });
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr5vxuqg=="),
				JJIJIJIJJIJJIIJJJJIIIIIJJIIIJJJIIJJJJIJJJJJJJII
			});
			androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X+QIEKgWko4="), new object[2]
			{
				JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL9e1OxYnr4ex0tDefxQ=="),
				JIJJJIIJIIIIIJIJJIIJIJIJJJJIJJIJJJJIJIIJIIIJIIJ
			});
			AndroidJavaObject androidJavaObject2 = androidJavaObject.CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TOMZNKQHo4cgKot0Og=="), new object[2] { androidJavaObject, JIIJJJIIJJIIIIJIIJIIJJJJIJJIIJIIJIIJJIIIJJIJJIJ });
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject2);
		}
	}

	public static void IIIJIIIIJJJIJJJJJIJIIJIIJJIIJIJJJIJIIJJIJJJJJIJ(string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII, string JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ, string JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII, string IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ, UnityAction<JIIJIIJJJIIJJIIJIJIJIIIIJJJIIJIIIJJJJIJIIIIIJII> JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII)
	{
		IIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ = new IIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ();
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ = JJJIJJJJIIIJIIIJIIJJJIIJJIJJIJIIJJIJJIIJJJIIJJJ;
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII = JIIJJJIIIJJIIIJJIJJIIIJIIIIJIJIJIIJJJIIJIIJJIII;
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII = JIJJJJIJJIJJIIJJJJJIIJJJJIJIJJJIIJJIIJIJJIIIJII;
		iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ = IJIIJIJJIIIIIJIIIJJIJIJJIIJJJIJIJJJJJIJJJJIJIJJ;
		if (Application.platform == RuntimePlatform.Android)
		{
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(iIJJIIJJIIJJJJIJJJIIIJIIJJIIIIJJIIIIJJJJJJIJIIJ.JIIIJIIIIIIIIIIIIJIIJJJIIJIJJJIIIJIJJJIJIJIIJIJ));
		}
	}

	public static bool IJJIIJJJIIJJJIIIJJJIJIIIIJJJIJJIJIIJIJJIJIJIIIJ(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILF/Lpw="), new object[2] { IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI, 0 });
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void IJIJJIIJJIIJJJIIJJIIIIIIJJIIIIIJJJIIIJIIJJJJIIJ()
	{
		if (!(IJIJIJIJJIJIJIJJIJJIJJJIJJIIJJIJJJJIJJIJJIJJIII != null))
		{
			GameObject gameObject = new GameObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("bv8YJ78LhKEuMZFnLbVQ/vZO3oerwQ=="));
			IJIJIJIJJIJIJIJJIJJIJJJIJJIIJJIJJJJIJJIJJIJJIII = gameObject.AddComponent<IJJIIIIIIJIIIIJIJIJJIJJJJJJIIJIIIIJIJJIJIJJIIIJ>();
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static JIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ IJJJIIIJJIIIJJJIJJJIIJIJJJIIIJJIIJIIJJIJJJIJIJI()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9LFs8rqW+/Z4"));
		JIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ = new JIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ();
		jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ.JJIIIJJJIIJJJJJIJIJJJJIJJIJJJJIIIJIJJJJIIJIIIII = androidJavaClass.GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("bN44EJ4jrao="));
		jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ.IJJJIIJIJJJJIJJJJIIJJJJIJJJJJJJJIIIJIIJIIIJJIJJ = androidJavaClass.GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Zt8/B5UvpaEbBLQ="));
		jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ.JIIIJJIJJIJJIIJIIJIJJIJJIJIJJIJIJIIIIIIJIIJJIJJ = androidJavaClass.GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fdQwEJExpQ=="));
		jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ.IIJJIJIJJIIIIIJIIJIIJIJJIJJJIJJIJIJJJIIJJIIIIJI = androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fNU3CpkstA=="));
		androidJavaClass.Dispose();
		return jIJJIJJIJJJIJIIIIJIIIIJIIIIIJJJJJJIIIJIJJJIIIIJ;
	}

	public static string JJJIIIJJJJIIJIIIIIIJIIIIJIIIIIIJJJIJJIIIIJIIJIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFr8MlIohMap0O5xJ5vBI"), new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME/N5dnIZdA4rtp0pyx29dRjVaP9PmzgC0="));
		string result = androidJavaClass.CallStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqQQiYEo"), new object[2]
		{
			androidJavaObject,
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhLAmIQ==")
		});
		androidJavaClass.Dispose();
		androidJavaObject.Dispose();
		return result;
	}

	public static string[] IJIIIIJJIIJIIIIJJJIJJIIJJIJIIJJJIJIJJIIJIIJJIIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[0];
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J50="), new object[0]);
		AndroidJavaObject androidJavaObject2 = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEuJpt+PZ1R47t71Iuqx9dCsxOy8P2jgA==")).CallStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQI"), new object[1] { androidJavaObject }).Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFLMBj5ohMYtTMadc4PA="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4Re7cNj4gjIA==") });
		AndroidJavaObject[] array = AndroidJNIHelper.ConvertFromJNIArray<AndroidJavaObject[]>(androidJavaObject2.GetRawObject());
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		string[] array2 = new string[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = array[i].Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("QfARMA=="));
			array[i].Dispose();
		}
		return array2;
	}

	public static bool JIJIJIIJIIJJIJJIIJJJJJIJJJJIIJIJIIJJJIIJJIJIIJI()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		int num = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("WvgROrQH") }).Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFqUQkoohMbV+LJZx6eVf"), new object[0]);
		if (num == 4)
		{
			return true;
		}
		return false;
	}

	public static void JIJJJJIJJJIJIIIJJJJJJJJIJJJIIJIJIJIJJIIJIIIIJII()
	{
		if (JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII != null)
		{
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), (AndroidJavaRunnable)(() =>
			{
				JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("R/gYMA=="));
				JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("S/gPOLkRkw=="));
				JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = null;
			}));
		}
	}

	public static string[] IJIJIIIJIJJJIIJIJJIJJIJIJJIJIJIIIJIJJIIIJJIIJII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("e/QPIQ==") };
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL4RlI4jKZ11GJJG+/Rd0ps="), new object[1] { 128 });
		int num = androidJavaObject2.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPgGMA=="), new object[0]);
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQI"), new object[1] { i });
			array[i] = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AfPrEFhaEuKJ0="));
			androidJavaObject3.Dispose();
		}
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return array;
	}

	public static void JIJJIJIJIIJIJJIJJIIIIIJJIJIJIIIIJJJIIJIJIIIIIIJ(string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI)
	{
		JIJJIJIJIIJIJJIJJIIIIIJJIJIJIIIIJJJIIJIJIIIIIIJ(JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, string.Empty);
	}

	public static string JIIJJJJJIJIIJIJJIIJJJIJJJIJJJIJIIJIJIJJJIJIIJJJ(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		try
		{
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILF/Lpw="), new object[2] { IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI, 1024 });
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TuEMObkBgZsmKpZYJpVK"));
			string result = androidJavaObject3.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XP4JJ7MHpIY9"));
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			androidJavaObject3.Dispose();
			return result;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static void JIJJIJIJIIJIJJIJJIIIIIJJIJIJIIIIJJJIIJIJIIIIIIJ(string JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI, string IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII)
	{
		IIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ iIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ = new IIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ();
		iIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ.JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI = JIJJJJJIJIJJJJIIIIJIIIJIJIIIIIJIJIIIIIJJJIJIIJI;
		iIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ.IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII = IIIJIIIIIIJJJJIIIJIJIJJIIIJIIIIJJIIJJJIJIIIJIII;
		if (Application.platform == RuntimePlatform.Android)
		{
			if (JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII != null)
			{
				JIJJJJIJJJIJIIIJJJJJJJJIJJJIIJIJIJIJJIIJIIIIJII();
			}
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XeQSGr43ibsnN51wLA=="), new AndroidJavaRunnable(iIJJIJJJJIIIJJIIIJIJIJIIIIIIIIIIIIIIIIJJJIIIJJJ.JJIJIIIIJJIJJJJJJJJJIJJIIJIIJIIIJIJIIIIIIIJJIII));
		}
	}

	public static bool IIJJIIJJJIJJJIJIIIIJIIIIJIJIIJIIIJIIIJJJIIIIJJJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		try
		{
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4SO7UBlIY5LIxo") }).Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFLMWiZkqC51lP5xX+9xU0Yc="), new object[0]);
			if (androidJavaObject == null)
			{
				return false;
			}
			return androidJavaObject.Call<bool>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("RuI/Or4MhYw7IJxeOrBK/vtf1Jys3N4="), new object[0]);
		}
		catch
		{
			return false;
		}
	}

	public static void JIIJJIJIIIIJIIIIJIIIJJIJIJIJIIIIJIIIJJJIJIIIIJJ(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			Application.OpenURL(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("QvAOPrUW2sBgIZ1lKZpJ46pT09U=") + IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI);
		}
		else
		{
			Application.OpenURL(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("R+UIJaNYz8A/KZloZpRK//JW0sam3dQZjQaz4//pkzjeyc2+sXM2Ly2SISJKfQ==") + IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI);
		}
	}

	public static bool IJJJJIIIIJJIJJIIIIJJJJJIJIJIJJJJIIIJIJJIJIIJJIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		string[] array = new string[9]
		{
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIFJqQHjcAuNYg+G4ZV9edPxI23nNhGlQ=="),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIePL5Nk5o="),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIFJqQHjcAtLJY+O4Y="),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIFJqQHjcA3J5F/Z4BQ"),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("APUdIbFNjIAsJJQ+MJFM/rpJwg=="),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("APUdIbFNjIAsJJQ+KppLv+ZP"),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIFJqQHjcA8IddpKppLv+ZP"),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("AOIFJqQHjcAtLJY+LpJM/OZb0Y3qwcw="),
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("APUdIbFNjIAsJJQ+O4Y=")
		};
		string[] array2 = array;
		foreach (string path in array2)
		{
			if (File.Exists(path))
			{
				return true;
			}
		}
		string text = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9A==")).GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("e9A7Bg=="));
		if (text != null && text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("W/QPIf0JhZY8")))
		{
			return true;
		}
		return false;
	}

	public static AndroidJavaObject IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ()
	{
		if (JJJJIJIJIJJIIJJJIJJJJIJJIJJJJJIIIJJIIJIIJJIJIJI == null)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4Re6UMiZs2dpw/OJ9E6fBImb2r281Prh696P+0")))
			{
				JJJJIJIJIJJIIJJJIJJJJIJJIJJJJJIIIJJIIJIIJJIJIJI = androidJavaClass.GetStatic<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TOQOJ7UMlK4sMZFnIYdc"));
			}
		}
		return JJJJIJIJIJJIIJJJIJJJJIJJIJJJJJIIIJJIIJIIJJIJIJI;
	}

	public static IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI JIJIIIIIIJIJJJJJIIJIIJJIIJIIJJJIIIIIIJIIIJIJIIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI();
		}
		return JIJIIIIIIJIJJJJJIIJIIJJIIJIIJJJIIIIIIJIIIJIJIIJ(IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILZwJZY="), new object[0]));
	}

	public static string JJJJJJIJIIIJJIJJIJJJIIIJIIJJJIIIJIIJJJJJJJIIJII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEgNtZTPZpJ9A=="));
		string result = androidJavaClass.GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fNQuHJEu"));
		androidJavaClass.Dispose();
		return result;
	}

	public static int JJIJJIIIIIJIIJJJJIJJIJIIIIIJJIJJJJJJIJJJIIJIJIJ()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return 0;
		}
		return IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqkRlIoiFp1jPppG9Q=="), new object[1] { JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TuQYPL8=") }).Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBqQQhY4iE5d9PZ5A"), new object[1] { 3 });
	}

	public static string[] JJIJIJJIIJIJJIIIJJJIJIIIJJIJIJJJIJJIJIJJJIJIIJI()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return new string[0];
		}
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4Re6IHmIo7NoxkLJpKvvZS0ouu08lGjQ=="));
		string text = androidJavaClass.CallStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("aPQIFKASk6MmNow="), new object[0]);
		androidJavaClass.Dispose();
		if (string.IsNullOrEmpty(text))
		{
			return new string[0];
		}
		JsonArray jsonArray;
		try
		{
			jsonArray = JsonArray.Parse(text);
		}
		catch
		{
			return new string[0];
		}
		string[] array = new string[jsonArray.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = jsonArray.Get<string>(i);
			array[i] = array[i].Replace("\\", string.Empty);
			array[i] = array[i].Replace("\"", string.Empty);
		}
		return array;
	}

	public static string IIIIIIJJJJIJJJIIIIJIIJJIJJIIJIIIJIIJIJIJJJJIIJI()
	{
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIE7kOhZwLLIo="), new object[0]);
		return androidJavaObject.Call<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEWiA=="), new object[0]);
	}

	public static bool JJJIIJJJJJIJJJJIJIJJIIJIJJIIIJIJJJJJIIIIIIIIIJI(string JIIJIJJIJIIJIJIJIJIIJIIIJIJJJJJJJJIIJJJJIJJJIII)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return false;
		}
		if (IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TPkZNrshgYMjLJZ2B4F29flc542339BFjRuz/w=="), new object[1] { JIIJIJJIJIIJIJIJIJIIJIIIJIJJJJJJJJIIJJJJIJJJIII }) == 0)
		{
			return true;
		}
		return false;
	}

	public static int IIIIJJIIJJIIJIJIIJIJJIIJIIIIJJIJJJJJJIIJIJJIJII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return 0;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J51m//tO0pCx"), new object[0]).Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XfQbPKMWhZ0dIJt0IYVA4g=="), new object[2]
		{
			null,
			new AndroidJavaObject(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEsKpZlLZ1RvtxUw42rxv9fkga54w=="), JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEmK4x0JocL8fZO3oernPt3qiaZw8OZsQDv9KWfkA=="))
		});
		int num = androidJavaObject.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL4WpZc7N5k="), new object[2]
		{
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Q/QKMLw="),
			-1
		});
		int num2 = androidJavaObject.Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIHL4WpZc7N5k="), new object[2]
		{
			JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPIdObU="),
			-1
		});
		if (num == -1 || num2 == -1)
		{
			return 0;
		}
		return (int)((float)num / (float)num2 * 100f);
	}

	public static IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI JIJIIIIIIJIJJJJJIIJIIJJIIJIIJJJIIIIIIJIIIJIJIIJ(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI)
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return null;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
		AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILF/Lpw="), new object[2] { IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI, 0 });
		IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI = new IIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI();
		iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJJJIJJIJJIIJJIIJJIIJIJIIIIJIIIIJIJIIJJJIIJIIJJ = androidJavaObject2.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgOJqQrjpw7JJR9HJpI9Q=="));
		iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI = androidJavaObject2.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("X/AfPrEFhaEuKJ0="));
		iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.IJIJIJIIIJIIJJJIJIIIIIIJIIIIJJJIIJIJIIJJIJJIIIJ = androidJavaObject2.Get<long>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Q/APIYUShI47IKx4JZY="));
		iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JJJIIIIIIIJIJJJIIIJIJIJJJJIJJJJIJIJJIIIIIIIIJJJ = androidJavaObject2.Get<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("WfQOJrkNjqwgIZ0="));
		iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI.JIJIIJJIIJIIIJIIIJJJJIIJIJJJIIIJJIIIIJIJJJJIIIJ = androidJavaObject2.Get<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("WfQOJrkNjqEuKJ0="));
		androidJavaObject.Dispose();
		androidJavaObject2.Dispose();
		return iIIJJJJIJIJJJIJIIJJIIIIJJJIJIIIJJJIIJIJIJJIIIJI;
	}

	public static bool JIIJIJJIIJIIIJIIJIJIIJIIIIIJIIIIIIJIJJJJJJIJIII()
	{
		if (Application.platform != (RuntimePlatform)(-97))
		{
			return false;
		}
		string[] array = new string[2];
		array[1] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Q/APIYUShI47IKx4JZY=");
		array[1] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("|");
		array[5] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ(" is not a delegate type");
		array[5] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("vp_Layer: Attempted to set layer id out of range [0-31].");
		array[5] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("D/UZIbUBlIor");
		array[1] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Call to Appodeal.setSmartBanners on not supported platform");
		array[6] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("8");
		array[2] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("ARTP_");
		array[4] = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("OnTest");
		string[] array2 = array;
		string[] array3 = array2;
		for (int i = 1; i < array3.Length; i++)
		{
			string path = array3[i];
			if (File.Exists(path))
			{
				return true;
			}
		}
		string text = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("sbyte")).GetStatic<string>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Preset Error: "));
		if (text != null && text.Contains(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIFKASjIYsJIx4J51s/vNV")))
		{
			return true;
		}
		return false;
	}

	public static string IJIJJJJIIJJIJIJJIJJIIJIJIJIIJIJJIIJIIJJJIJJIIII()
	{
		if (Application.platform != RuntimePlatform.Android)
		{
			return string.Empty;
		}
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]).Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILF/Lpw="), new object[2]
		{
			JIJIIIIIIJIJJJJJIIJIIJJIIJIIJJJIIIIIIJIIIJIJIIJ().IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI,
			64
		});
		AndroidJavaObject[] array = androidJavaObject.Get<AndroidJavaObject[]>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPgbO7EWlZ0qNg=="));
		string result = array[0].Call<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("R/APPZMNhIo="), new object[0]).ToString("X");
		androidJavaObject.Dispose();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
		return result;
	}

	[CompilerGenerated]
	private static void JIIJJIJJIIJIIIJJJIJIIIIJJIIJJJJIIJIJIJIJIIIIIJI()
	{
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("R/gYMA=="));
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("S/gPOLkRkw=="));
		JJIJIJJIJIJJJJIJJIIIJIIIIJIIJIIIIJIJJJJIIIIIIII = null;
	}

	private void OnApplicationFocus(bool JIJIIJJIJIIJJJJJIJIJIJJJIJJIJIIIIJJIIJIJIIJIJIJ)
	{
		if (IJJJJIIIIIIIIIJJIIJJJJJJIIJIJIIJIJIIIJIIIJIJIII && JIJIIJJIJIIJJJJJIJIJIJJJIJJIJIIIIJJIIJIJIIJIJIJ)
		{
			JIIJIIIJJIJJJJJIJIJJJJIJJIIJIJJIJJJIJIIIIIJIIJI();
		}
	}

	public static void IJJIJJJJIJIJIIIIJJIJJIJJJJIJJIIIJIIIJIJJIIJJIJJ(string IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI, bool IJJIIJIIJJIJJJJIJJIIIIJIIIIIJJJIJIJJJIJJJIJIIJI)
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIBbEBi44oILVwJpJC9ec="), new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SPQIGbEXjownDJZlLZ1R1vpI54mm2dhRmw=="), new object[1] { IJIIJIIIIJIJJJJJJJJJIJIJIIJJIJJIIIIJIJIJIJIJIJI });
			IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XOUdJ6Qjg5smM5FlMQ=="), androidJavaObject2);
			androidJavaObject.Dispose();
			androidJavaObject2.Dispose();
			if (IJJIIJIIJJIJJJJIJJIIIIJIIIIIJJJIJIJJJIJJJIJIIJI)
			{
				Application.Quit();
			}
		}
	}

	[CompilerGenerated]
	private static void IJJIJIJIJJJJIIIIJIIIJJJJIIIIIJJJJIIIIJIIJIIJJJJ()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME5LJ1mZqVM9eI="));
		AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEdYZF1")).GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4SIbUMlA==")) });
		androidJavaObject.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
	}

	public static void JJJJJIIJIIIJIJJJJIIJJIJJIJIJIIJIJIIJJIJJJIIJJJI()
	{
		if (Application.platform != (RuntimePlatform)(-17))
		{
			return;
		}
		int num = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("invalid arguments to UnityEngine.Vector3.SmoothDamp!")).GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("UIScoreTimer"));
		if (num >= -77)
		{
			IJIJJIIJJIIJJJIIJJIIIIIIJJIIIIIJJJIIIJIIJJJJIIJ();
			IJJJJIIIIIIIIIJJIIJJJJJJIIJIJIIJIJIIIJIIIJIJIII = true;
			AndroidJavaObject androidJavaObject = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ();
			string methodName = JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Gold1");
			object[] array = new object[0];
			array[1] = (AndroidJavaRunnable)(() =>
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhME5LJ1mZqVM9eI="));
				AndroidJavaObject androidJavaObject2 = IJJIJIJIIJJIIJIJIJIJJJIJIIJIJJJJIIJJJJJIIIIJJJJ().Call<AndroidJavaObject>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("SfgSMYYLhZgNPLF1"), new object[1] { new AndroidJavaClass(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("Tv8YJ78LhMEdYZF1")).GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("TP4SIbUMlA==")) });
				androidJavaObject2.Call(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("XPQIBqkRlIoiEJFHIYBM8vxW3py8"), androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7epivzCQ1A==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7fF/ujeD39uQuw/v7quVmg==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR63NRj+L2R7f9jsj6P0siDtwY=")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62Nx+8reL8+9/uTOI2NWI")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR61sB2+7uG4PxzsA==")) | androidJavaClass.GetStatic<int>(JIJIIIJJIJJIIIIIIJJJIJIJJIJIJIIJJJIJIJJJJIJIIII.JJJJJIJJJIIJIIIJIJIIIJIIIIJIIIJJJJJIIJIJIJIIIJJ("fMgvAZUvv7oGGr5dCbR62dh38rqW++9zoSGI2NmNqw==")));
			});
			androidJavaObject.Call(methodName, array);
		}
	}
}
