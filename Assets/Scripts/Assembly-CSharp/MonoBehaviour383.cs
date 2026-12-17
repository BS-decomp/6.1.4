using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour383 : MonoBehaviour109, Interface003
{
	[HideInInspector]
	public MonoBehaviour025 monoBehaviour025_12;

	[HideInInspector]
	public MonoBehaviour008 monoBehaviour008_5;

	private Vector3 vector3_156 = new Vector3(MonoBehaviour403.int0, 0f - MonoBehaviour403.float008, MonoBehaviour403.int0);

	private int number829;

	private byte byteValue176;

	private bool flag556;

	public static List<MonoBehaviour383> listOfMonoBehaviour383_1 = new List<MonoBehaviour383>();

	private static Action<int, int, int> callback213;

	private static Action<int, bool> callback214;

	private static Action<int, Enum092> callback215;

	private static Action<int, byte> callback216;

	private static Action<int> callback217;

	private static Action<int> callback218;

	public static event Action<int, int, int> Event012
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06575(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06586(value);
		}
	}

	public static event Action<int, bool> Event013
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06591(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06599(value);
		}
	}

	public static event Action<int, Enum092> Event014
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06584(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06597(value);
		}
	}

	public static event Action<int, byte> Event015
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06592(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06595(value);
		}
	}

	public static event Action<int> Event016
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06593(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06572(value);
		}
	}

	public static event Action<int> Event017
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method06600(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method06580(value);
		}
	}

	[Attribute012]
	private void Method06566(Class067 class067_196)
	{
		byte b = class067_196.Method01686();
		byte byteValue317 = class067_196.Method01686();
		byte byteValue318 = class067_196.Method01686();
		byte byteValue319 = class067_196.Method01686();
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.enum092_2 = (Enum092)b;
			return;
		}
		monoBehaviour008_5.enum092_1 = (Enum092)b;
		monoBehaviour008_5.Method00414(byteValue317, byteValue318, byteValue319);
		monoBehaviour008_5.Method00437();
		if (MonoBehaviour383.callback215 != null)
		{
			MonoBehaviour383.callback215(Method02695().number729, (Enum092)b);
		}
	}

	public void Method00434(MonoBehaviour408.PlayerWeaponData playerWeaponData6)
	{
		Class078.Method01810("ControllerManager.SetWeapon");
		int num = CryptoInt.Method00074(playerWeaponData6.ID);
		int num2 = CryptoInt.Method00074(playerWeaponData6.Skin);
		int number3587 = CryptoInt.Method00074(playerWeaponData6.FireStat);
		byte[] iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = AccountWeaponStickers.Method00028(num, num2);
		byteValue176 = Method02695().byteValue165;
		Method02695().byteValue165 = 0;
		Class315 class315_211 = Method02695().Method03553();
		class315_211.Method05060((byte)num);
		class315_211.Method05060((byte)num2);
		class315_211.Method05060(number3587);
		class315_211.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		Method02695().Method01184("PhotonSetWeapon", PhotonTargets.Others, class315_211);
		Method02695().byteValue165 = byteValue176;
		Class078.Method01811();
	}

	[Attribute012]
	private void Method06567(Class067 class067_197)
	{
		Class078.Method01810("ControllerManager.PhotonSetRotation");
		Vector3 vector = class067_197.Method01682();
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.monoBehaviour041_1.Method00412(vector);
		}
		else
		{
			monoBehaviour008_5.Method00412(vector);
		}
		Class078.Method01811();
	}

	[Attribute012]
	public void Method06568(Class067 class067_198)
	{
		Class078.Method01810("ControllerManager.PhotonReloadWeapon");
		monoBehaviour008_5.Method00432();
		if (MonoBehaviour383.callback218 != null)
		{
			MonoBehaviour383.callback218(Method02695().number729);
		}
		Class078.Method01811();
	}

	public void Method06569(Vector3 vector3_414, bool flag1336)
	{
		Class078.Method01810("ControllerManager.DeactivePlayer");
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.monoBehaviour226_1.Method03086();
			Class033.Method01085().Method01029(true);
		}
		byteValue176 = Method02695().byteValue165;
		Method02695().byteValue165 = 0;
		Class315 class315_212 = Method02695().Method03553();
		class315_212.Method05060(vector3_414);
		class315_212.Method05060(flag1336);
		Method02695().Method01184("PhotonDeactivePlayer", PhotonTargets.Others, class315_212);
		Method02695().byteValue165 = byteValue176;
		Class078.Method01811();
	}

	[Attribute012]
	private void Method02375(Class067 class067_199)
	{
		Class078.Method01810("ControllerManager.PhotonDamage");
		Struct016 struct016_132 = Struct016.Method00028(class067_199.Method01688());
		if (class067_199.Method01684() + (double)MonoBehaviour403.float05 > Class033.Method01119())
		{
			MonoBehaviour214.Method04283(class067_199.class012_3.Method00620(), struct016_132.number290);
			monoBehaviour025_12.Method00419(struct016_132);
			if (number829 >= MonoBehaviour403.int0)
			{
				number829--;
			}
		}
		else
		{
			number829++;
			if (number829 >= MonoBehaviour403.int10)
			{
				Class033.Method01162();
			}
		}
		Class078.Method01811();
	}

	[Attribute012]
	private void Method06570(Class067 class067_200)
	{
		byte b = class067_200.Method01686();
		if (monoBehaviour008_5.monoBehaviour291_1 != null && monoBehaviour008_5.monoBehaviour291_1.dataClass2.weapon == b)
		{
			monoBehaviour008_5.monoBehaviour291_1.Method05324();
		}
	}

	public void Method06571()
	{
		Class078.Method01810("ControllerManager.ReloadWeapon");
		Method02695().Method01184("PhotonReloadWeapon", PhotonTargets.Others);
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06572(Action<int> callback466)
	{
		MonoBehaviour383.callback217 = (Action<int>)Delegate.Remove(MonoBehaviour383.callback217, callback466);
	}

	private void Method06573(Vector3 vector3_415, Vector3 vector3_416)
	{
		Class078.Method01810("auto_error_show");
		if (!Method02699().Method06020())
		{
			monoBehaviour008_5.monoBehaviour032_1.Method00983();
			monoBehaviour008_5.Method00424(vector3_415);
			monoBehaviour008_5.Method00412(vector3_416);
			monoBehaviour008_5.flag20 = true;
			monoBehaviour008_5.gameObject6.SetActive(false);
			monoBehaviour008_5.Method00422();
			monoBehaviour008_5.Method00437();
			if (MonoBehaviour383.callback214 != null)
			{
				MonoBehaviour383.callback214(Method02695().number729, true);
			}
		}
		Class078.Method01811();
	}

	public void Method06574(MonoBehaviour408.PlayerWeaponData playerWeaponData7)
	{
		Class078.Method01810("d");
		int num = CryptoInt.Method00074(playerWeaponData7.ID);
		int num2 = CryptoInt.Method00074(playerWeaponData7.Skin);
		int number3588 = CryptoInt.Method00074(playerWeaponData7.FireStat);
		byte[] iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = AccountWeaponStickers.Method00028(num, num2);
		byteValue176 = Method02699().byteValue165;
		Method02695().byteValue165 = 1;
		Class315 class315_213 = Method02699().Method03553();
		class315_213.Method05060((byte)num);
		class315_213.Method05060((byte)num2);
		class315_213.Method05060(number3588);
		class315_213.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		Method02698().Method01184("startLifetime", PhotonTargets.Others, class315_213);
		Method02696().byteValue165 = byteValue176;
		Class078.Method01811();
	}

	private void OnDisable()
	{
		flag556 = true;
		if (!Method02695().Method06020())
		{
			listOfMonoBehaviour383_1.Remove(this);
		}
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Remove(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
	}

	public void Method00847(byte byteValue284)
	{
		Class078.Method01810("ControllerManager.SetHealth");
		Class315 class315_214 = Method02695().Method03553();
		class315_214.Method05060(byteValue284);
		Method02695().Method01184("PhotonSetHealth", PhotonTargets.All, class315_214);
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06575(Action<int, int, int> callback467)
	{
		MonoBehaviour383.callback213 = (Action<int, int, int>)Delegate.Combine(MonoBehaviour383.callback213, callback467);
	}

	[Attribute012]
	private void Method06576(Class067 class067_201)
	{
		Class078.Method01810("ControllerManager.PhotonFireWeapon");
		monoBehaviour008_5.Method00417(Class303.Method01685(class067_201.Method01688()));
		if (MonoBehaviour383.callback217 != null)
		{
			MonoBehaviour383.callback217(Method02695().number729);
		}
		Class078.Method01811();
	}

	private void Method06577(Vector3 vector3_417, Vector3 vector3_418)
	{
		Class078.Method01810("LoadUnityWeb");
		if (!Method02699().Method06020())
		{
			monoBehaviour008_5.monoBehaviour032_1.Method00979();
			monoBehaviour008_5.Method00427(vector3_417);
			monoBehaviour008_5.Method00412(vector3_418);
			monoBehaviour008_5.flag20 = false;
			monoBehaviour008_5.gameObject6.SetActive(false);
			monoBehaviour008_5.Method00422();
			monoBehaviour008_5.Method00437();
			if (MonoBehaviour383.callback214 != null)
			{
				MonoBehaviour383.callback214(Method02700().number729, true);
			}
		}
		Class078.Method01811();
	}

	[Attribute012]
	private void Method06578(Class067 class067_202)
	{
		Class078.Method01810("ControllerManager.PhotonSpawnPlayer");
		Vector3 vector = class067_202.Method01682();
		Vector3 vector2 = class067_202.Method01682();
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.monoBehaviour226_1.Method01279();
			monoBehaviour025_12.monoBehaviour226_1.Method00427(vector);
			monoBehaviour025_12.monoBehaviour041_1.Method00412(vector2);
		}
		else
		{
			monoBehaviour008_5.Method00427(vector);
			monoBehaviour008_5.Method00412(vector2);
		}
		Class078.Method01811();
	}

	public void Method06579(Vector3 vector3_420, Vector3 vector3_419)
	{
		Class078.Method01810("ControllerManager.SpawnPlayer");
		Class315 class315_215 = Method02695().Method03553();
		class315_215.Method05060(vector3_420);
		class315_215.Method05060(vector3_419);
		Method02695().Method01184("PhotonSpawnPlayer", PhotonTargets.All, class315_215);
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06580(Action<int> callback468)
	{
		MonoBehaviour383.callback218 = (Action<int>)Delegate.Remove(MonoBehaviour383.callback218, callback468);
	}

	[Attribute012]
	private void Method06581(Class067 class067_203)
	{
		Method06581(class067_203.Method01682(), class067_203.Method01682());
	}

	public void Method06582(int number2841)
	{
		Class315 class315_216 = Method02695().Method03553();
		class315_216.Method05060((byte)number2841);
		Method02695().Method01184("PhotonUpdateFireStatValue", PhotonTargets.Others, class315_216);
	}

	public void Method06583()
	{
		Method06569(Vector3.zero, true);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06584(Action<int, Enum092> callback469)
	{
		MonoBehaviour383.callback215 = (Action<int, Enum092>)Delegate.Combine(MonoBehaviour383.callback215, callback469);
	}

	public static MonoBehaviour383 Method06585(int number2842)
	{
		for (int i = 0; i < listOfMonoBehaviour383_1.Count; i++)
		{
			if (listOfMonoBehaviour383_1[i].Method02695().number729 == number2842)
			{
				return listOfMonoBehaviour383_1[i];
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06586(Action<int, int, int> callback470)
	{
		MonoBehaviour383.callback213 = (Action<int, int, int>)Delegate.Remove(MonoBehaviour383.callback213, callback470);
	}

	[Attribute012]
	public void Method06587(Class067 class067_204)
	{
		Class078.Method01810("ControllerManager.PhotonDeactivePlayer");
		Vector3 vector3_591 = class067_204.Method01682();
		bool flag1576 = class067_204.Method01677();
		if (!Method02695().Method06020())
		{
			monoBehaviour008_5.Method00421(vector3_591, flag1576);
			monoBehaviour008_5.flag20 = true;
			MonoBehaviour214.Method04286(Method02695().number729);
			if (MonoBehaviour383.callback214 != null)
			{
				MonoBehaviour383.callback214(Method02695().number729, true);
			}
		}
		Class078.Method01811();
	}

	private void Method06588(Class067 class067_205)
	{
		byte b = class067_205.Method01686();
		if (monoBehaviour008_5.monoBehaviour291_1 != null && monoBehaviour008_5.monoBehaviour291_1.dataClass2.weapon == b)
		{
			monoBehaviour008_5.monoBehaviour291_1.Method05326();
		}
	}

	public void OnPhotonSerializeView(Class254 class254_14)
	{
		if (class254_14.Method05061())
		{
			class254_14.Method05060(monoBehaviour025_12.transform11.position + vector3_156);
			class254_14.Method05060(monoBehaviour025_12.transform11.rotation);
			class254_14.Method05060((!(monoBehaviour025_12.vector2_4.y < 0f)) ? monoBehaviour025_12.vector2_4.magnitude : (0f - monoBehaviour025_12.vector2_4.magnitude));
			class254_14.Method05060(monoBehaviour025_12.Method00866().isGrounded);
			class254_14.Method05060(monoBehaviour025_12.number62);
		}
		else
		{
			monoBehaviour008_5.vector3_1 = class254_14.Method01682();
			monoBehaviour008_5.rotation1 = class254_14.Method01675();
			monoBehaviour008_5.Method00415(class254_14.Method01673());
			monoBehaviour008_5.Method00425(class254_14.Method01677());
			monoBehaviour008_5.Method00407(class254_14.Method01673());
		}
	}

	public void Method00419(Struct016 struct016_83)
	{
		Class078.Method01810("ControllerManager.Damage");
		byteValue176 = Method02695().byteValue165;
		Method02695().byteValue165 = 0;
		Class315 class315_217 = Method02695().Method03553();
		class315_217.Method05060(struct016_83.Method00016());
		Method02695().Method01184("PhotonDamage", Method02695().Method06021(), class315_217);
		Method02695().byteValue165 = byteValue176;
		MonoBehaviour214.Method04295(Method02695().number729, struct016_83.number290);
		Class078.Method01811();
	}

	public void Method06569(Vector3 vector3_421)
	{
		Method06569(vector3_421, false);
	}

	[SpecialName]
	public static void Method06589(Action<int, bool> callback471)
	{
		MonoBehaviour383.callback214 = (Action<int, bool>)Delegate.Combine(MonoBehaviour383.callback214, callback471);
	}

	[Attribute012]
	private void Method06590(Class067 class067_206)
	{
		bool flag = class067_206.Method01677();
		byte byteValue320 = class067_206.Method01686();
		byte byteValue321 = class067_206.Method01686();
		byte byteValue322 = class067_206.Method01686();
		byte byteValue323 = class067_206.Method01686();
		byte byteValue324 = class067_206.Method01686();
		byte byteValue325 = class067_206.Method01686();
		byte byteValue326 = class067_206.Method01686();
		int number3589 = class067_206.Method01687();
		byte[] arrayOfbyteValue178 = class067_206.Method01688();
		monoBehaviour008_5.enum092_1 = (Enum092)byteValue324;
		monoBehaviour008_5.Method00414(byteValue321, byteValue322, byteValue323);
		monoBehaviour008_5.byteValue1 = byteValue320;
		if (flag)
		{
			Method06581(Vector3.zero, Vector3.zero);
			monoBehaviour008_5.Method00434(MonoBehaviour096.Method00499(byteValue325), byteValue326, number3589, arrayOfbyteValue178);
		}
		Invoke("Method06598", UnityEngine.Random.value * 2f);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06591(Action<int, bool> callback472)
	{
		MonoBehaviour383.callback214 = (Action<int, bool>)Delegate.Combine(MonoBehaviour383.callback214, callback472);
	}

	public void Method00412(Vector3 vector3_422)
	{
		Class078.Method01810("ControllerManager.SetRotation");
		Class315 class315_218 = Method02695().Method03553();
		class315_218.Method05060(vector3_422);
		Method02695().Method01184("PhotonSetRotation", PhotonTargets.All, class315_218);
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06592(Action<int, byte> callback473)
	{
		MonoBehaviour383.callback216 = (Action<int, byte>)Delegate.Combine(MonoBehaviour383.callback216, callback473);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06593(Action<int> callback474)
	{
		MonoBehaviour383.callback217 = (Action<int>)Delegate.Combine(MonoBehaviour383.callback217, callback474);
	}

	[Attribute012]
	private void Method06594(Class067 class067_207)
	{
		byte b = class067_207.Method01686();
		byte b2 = class067_207.Method01686();
		int number3590 = class067_207.Method01687();
		byte[] arrayOfbyteValue179 = class067_207.Method01688();
		Class078.Method01810("ControllerManager.PhotonSetWeapon");
		monoBehaviour008_5.Method00434(MonoBehaviour096.Method00499(b), b2, number3590, arrayOfbyteValue179);
		if (MonoBehaviour383.callback213 != null)
		{
			MonoBehaviour383.callback213(Method02695().number729, b, b2);
		}
		Class078.Method01811();
	}

	[Attribute012]
	private void Method04516(Class067 class067_208)
	{
		Class078.Method01810("ControllerManager.PhotonSetPosition");
		Vector3 vector = class067_208.Method01682();
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.monoBehaviour226_1.Method01279();
			monoBehaviour025_12.monoBehaviour226_1.Method00427(vector);
		}
		else
		{
			monoBehaviour008_5.Method00427(vector);
		}
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06595(Action<int, byte> callback475)
	{
		MonoBehaviour383.callback216 = (Action<int, byte>)Delegate.Remove(MonoBehaviour383.callback216, callback475);
	}

	public void Method06596(Vector3 vector3_423, Vector3 vector3_424)
	{
		Class078.Method01810("ControllerManager.ActivePlayer");
		if (Method02695().Method06020())
		{
			monoBehaviour025_12.monoBehaviour226_1.Method03085();
			monoBehaviour025_12.monoBehaviour226_1.Method01279();
			monoBehaviour025_12.monoBehaviour226_1.Method00427(vector3_423);
			monoBehaviour025_12.monoBehaviour041_1.Method00412(vector3_424);
			Class033.Method01085().Method01029(false);
		}
		byteValue176 = Method02695().byteValue165;
		Method02695().byteValue165 = 0;
		Class315 class315_219 = Method02695().Method03553();
		class315_219.Method05060(vector3_423);
		class315_219.Method05060(vector3_424);
		Method02695().Method01184("PhotonActivePlayer", PhotonTargets.Others, class315_219);
		Method02695().byteValue165 = byteValue176;
		Class078.Method01811();
	}

	private void Awake()
	{
		Method02695().Method06029(this);
		Method02695().Method03784("PhotonConnected", Method06590);
		Method02695().Method03784("PhotonSetWeapon", Method06594);
		Method02695().Method03784("PhotonFireWeapon", Method06576);
		Method02695().Method03784("PhotonReloadWeapon", Method06568);
		Method02695().Method03784("PhotonActivePlayer", Method06581);
		Method02695().Method03784("PhotonDeactivePlayer", Method06587);
		Method02695().Method03784("PhotonSetPosition", Method04516);
		Method02695().Method03784("PhotonSetRotation", Method06567);
		Method02695().Method03784("PhotonSpawnPlayer", Method06578);
		Method02695().Method03784("PhotonDamage", Method02375);
		Method02695().Method03784("PhotonSetHealth", Method06601);
		Method02695().Method03784("PhotonSetTeam", Method06566);
		Method02695().Method03784("PhotonUpdateFireStatValue", Method06570);
		base.name = Method02695().Method06021().Method00596();
		if (Method02695().Method06020())
		{
			Transform transform = Class243.Method00992(Class328.Method06268(), base.transform).transform;
			monoBehaviour025_12 = transform.GetComponent<MonoBehaviour025>();
			monoBehaviour025_12.monoBehaviour383_2 = this;
		}
		else
		{
			Transform transform2 = Class243.Method00992(Class328.Method06272(), base.transform).transform;
			monoBehaviour008_5 = transform2.GetComponent<MonoBehaviour008>();
			monoBehaviour008_5.monoBehaviour032_1 = Class243.Method00992(Class328.Method06270(), base.transform, new Vector3(MonoBehaviour403.int0, 2000f, Method02695().number729)).GetComponent<MonoBehaviour032>();
			monoBehaviour008_5.monoBehaviour032_1.vector3_4 = new Vector3(MonoBehaviour403.int0, 2000f, Method02695().number729);
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06597(Action<int, Enum092> callback476)
	{
		MonoBehaviour383.callback215 = (Action<int, Enum092>)Delegate.Remove(MonoBehaviour383.callback215, callback476);
	}

	public void Method06569()
	{
		Method06569(Vector3.zero, false);
	}

	public void Method01770(Class303 class303_5)
	{
		Class078.Method01810("ControllerManager.FireWeapon");
		Class315 class315_220 = Method02695().Method03553();
		class315_220.Method05060(class303_5.Method00034());
		Method02695().Method01184("PhotonFireWeapon", PhotonTargets.Others, class315_220);
		MonoBehaviour062.Method01770(class303_5);
		Class078.Method01811();
	}

	private void Method06598()
	{
		if (Class198.flag317 && Method02695() != null)
		{
			Class331.Method00699(Method02695().Method06021().Method05809());
		}
	}

	private void OnEnable()
	{
		if (!Method02695().Method06020())
		{
			listOfMonoBehaviour383_1.Add(this);
		}
		Class033.delegate016_2 = (Class033.Delegate016)Delegate.Combine(Class033.delegate016_2, new Class033.Delegate016(OnPhotonPlayerConnected));
		if (flag556)
		{
			base.name = Method02695().Method06021().Method00596();
			monoBehaviour008_5.Start();
		}
	}

	public void Method00427(Vector3 vector3_425)
	{
		Class078.Method01810("ControllerManager.SetPosition");
		Class315 class315_221 = Method02695().Method03553();
		class315_221.Method05060(vector3_425);
		Method02695().Method01184("PhotonSetPosition", PhotonTargets.All, class315_221);
		Class078.Method01811();
	}

	public void Method01022(Enum092 enum092_53)
	{
		Method02695().Method06021().Method01022(enum092_53);
		byte byteValue327 = (byte)MonoBehaviour047.Method01538(Enum055.Head);
		byte iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = (byte)MonoBehaviour047.Method01538(Enum055.Body);
		byte iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = (byte)MonoBehaviour047.Method01538(Enum055.Legs);
		if (enum092_53 == Enum092.Red && monoBehaviour025_12.flag58)
		{
			byteValue327 = 99;
			iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = 99;
			iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = 99;
		}
		byteValue176 = Method02695().byteValue165;
		Method02695().byteValue165 = 0;
		Class315 class315_222 = Method02695().Method03553();
		class315_222.Method05060((byte)enum092_53);
		class315_222.Method05060(byteValue327);
		class315_222.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
		class315_222.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
		Method02695().Method01184("PhotonSetTeam", PhotonTargets.All, class315_222);
		Method02695().byteValue165 = byteValue176;
	}

	private void Method06581(Vector3 vector3_426, Vector3 vector3_427)
	{
		Class078.Method01810("ControllerManager.PhotonActivePlayer");
		if (!Method02695().Method06020())
		{
			monoBehaviour008_5.monoBehaviour032_1.Method00983();
			monoBehaviour008_5.Method00427(vector3_426);
			monoBehaviour008_5.Method00412(vector3_427);
			monoBehaviour008_5.flag20 = false;
			monoBehaviour008_5.gameObject6.SetActive(true);
			monoBehaviour008_5.Method00422();
			monoBehaviour008_5.Method00437();
			if (MonoBehaviour383.callback214 != null)
			{
				MonoBehaviour383.callback214(Method02695().number729, false);
			}
		}
		Class078.Method01811();
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06599(Action<int, bool> callback477)
	{
		MonoBehaviour383.callback214 = (Action<int, bool>)Delegate.Remove(MonoBehaviour383.callback214, callback477);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public static void Method06600(Action<int> callback478)
	{
		MonoBehaviour383.callback218 = (Action<int>)Delegate.Combine(MonoBehaviour383.callback218, callback478);
	}

	private void OnPhotonPlayerConnected(Class012 class012_172)
	{
		if (Method02695().Method06020())
		{
			bool activeSelf = monoBehaviour025_12.gameObject.activeSelf;
			Enum092 enum092_59 = monoBehaviour025_12.enum092_2;
			int num = MonoBehaviour047.Method01538(Enum055.Head);
			int num2 = MonoBehaviour047.Method01538(Enum055.Body);
			int num3 = MonoBehaviour047.Method01538(Enum055.Legs);
			if (enum092_59 == Enum092.Red && monoBehaviour025_12.flag58)
			{
				num = 99;
				num2 = 99;
				num3 = 99;
			}
			byte byteValue328 = (byte)CryptoInt3.Method00074(monoBehaviour025_12.cryptoInt3_1);
			MonoBehaviour408.PlayerWeaponData playerWeaponData = monoBehaviour025_12.monoBehaviour408_1.Method06857();
			int num4 = CryptoInt.Method00074(playerWeaponData.ID);
			int num5 = CryptoInt.Method00074(playerWeaponData.Skin);
			int iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = CryptoInt.Method00074(playerWeaponData.FireStat);
			byte[] iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3 = AccountWeaponStickers.Method00028(num4, num5);
			byteValue176 = Method02695().byteValue165;
			Method02695().byteValue165 = 0;
			Class315 class315_223 = Method02695().Method03553();
			class315_223.Method05060(activeSelf);
			class315_223.Method05060(byteValue328);
			class315_223.Method05060((byte)num);
			class315_223.Method05060((byte)num2);
			class315_223.Method05060((byte)num3);
			class315_223.Method05060((byte)enum092_59);
			class315_223.Method05060((byte)num4);
			class315_223.Method05060((byte)num5);
			class315_223.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
			class315_223.Method05060(iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI3);
			Method02695().Method01184("PhotonConnected", class012_172, class315_223);
			Method02695().byteValue165 = byteValue176;
		}
	}

	[Attribute012]
	private void Method06601(Class067 class067_209)
	{
		Class078.Method01810("ControllerManager.PhotonSetHealth");
		byte b = class067_209.Method01686();
		if (!Method02695().Method06020())
		{
			monoBehaviour008_5.byteValue1 = b;
			if (MonoBehaviour383.callback216 != null)
			{
				MonoBehaviour383.callback216(Method02695().number729, b);
			}
		}
		Class078.Method01811();
	}
}
