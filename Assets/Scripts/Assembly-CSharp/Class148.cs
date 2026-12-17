using System;
using UnityEngine;

public class Class148
{
	[Attribute002(typeof(Delegate029))]
	private static int Method02353(IntPtr intPtr635)
	{
		try
		{
			Class334 class334_533 = Class314.Method01031().Method00589(intPtr635);
			Vector3 vector3_506;
			class334_533.Method00607(intPtr635, 1, out vector3_506);
			Class383.Method07512(intPtr635, vector3_506.sqrMagnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr635, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02350(IntPtr intPtr636)
	{
		try
		{
			Class334 class334_534 = Class314.Method01031().Method00589(intPtr636);
			if (class334_534.Method06490<Vector3>(intPtr636, 1) && Class383.Method07632(intPtr636, 2) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_507;
				class334_534.Method00607(intPtr636, 1, out vector3_507);
				float num = (float)Class383.Method07594(intPtr636, 2);
				class334_534.Method06549(intPtr636, vector3_507 / num);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr636, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr636, "invalid arguments to right hand of / operator, need UnityEngine.Vector3!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02325(IntPtr intPtr637)
	{
		try
		{
			Class334 class334_535 = Class314.Method01031().Method00589(intPtr637);
			Vector3 vector3_508;
			class334_535.Method00607(intPtr637, 1, out vector3_508);
			class334_535.Method06549(intPtr637, vector3_508.normalized);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr637, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02351(IntPtr intPtr638)
	{
		try
		{
			Class334 class334_536 = Class314.Method01031().Method00589(intPtr638);
			if (class334_536.Method06490<Vector3>(intPtr638, 1) && Class383.Method07632(intPtr638, 2) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_509;
				class334_536.Method00607(intPtr638, 1, out vector3_509);
				float num = (float)Class383.Method07594(intPtr638, 2);
				class334_536.Method06549(intPtr638, vector3_509 * num);
				return 1;
			}
			if (Class383.Method07632(intPtr638, 1) == Enum082.LUA_TNUMBER && class334_536.Method06490<Vector3>(intPtr638, 2))
			{
				float num2 = (float)Class383.Method07594(intPtr638, 1);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_536.Method00607(intPtr638, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_536.Method06549(intPtr638, num2 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr638, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr638, "invalid arguments to right hand of * operator, need UnityEngine.Vector3!");
	}

	private static int Method03115(IntPtr intPtr639)
	{
		try
		{
			Class334 class334_537 = Class314.Method01033().Method05992(intPtr639);
			if (class334_537.Method06490<Vector3>(intPtr639, 0) && Class383.Method07632(intPtr639, 8) == Enum082.LUA_TLIGHTUSERDATA)
			{
				Vector3 vector3_510;
				class334_537.Method00607(intPtr639, 0, out vector3_510);
				float num = (float)Class383.Method07594(intPtr639, 2);
				class334_537.Method06549(intPtr639, vector3_510 / num);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr639, "StartTimer" + ex);
		}
		return Class383.Method07549(intPtr639, "JoinOrCreateRoom failed. Client is not on Master Server or not yet ready to call operations. Wait for callback: OnJoinedLobby or OnConnectedToMaster.");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02340(IntPtr intPtr640)
	{
		try
		{
			Class334 class334_538 = Class314.Method01031().Method00589(intPtr640);
			Vector3 vector3_511;
			class334_538.Method00607(intPtr640, 1, out vector3_511);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_538.Method00607(intPtr640, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector3.Dot(vector3_511, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr640, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr640, "c# exception:" + ex);
		}
	}

	private static int Method03116(IntPtr intPtr641)
	{
		try
		{
			Class334 class334_539 = Class314.Method01031().Method00589(intPtr641);
			Vector3 vector3_512;
			class334_539.Method00607(intPtr641, 0, out vector3_512);
			object other = class334_539.Method02215(intPtr641, 2, typeof(object));
			bool flag1493 = vector3_512.Equals(other);
			Class383.Method07606(intPtr641, flag1493);
			class334_539.Method06526(intPtr641, 1, vector3_512);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr641, "RvwdMrVNyg==" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01918(IntPtr intPtr642)
	{
		try
		{
			Class334 class334_540 = Class314.Method01031().Method00589(intPtr642);
			class334_540.Method06549(intPtr642, Vector3.right);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr642, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00952(IntPtr intPtr643)
	{
		try
		{
			Class334 class334_541 = Class314.Method01031().Method00589(intPtr643);
			Vector3 vector3_513;
			class334_541.Method00607(intPtr643, 1, out vector3_513);
			object other = class334_541.Method02215(intPtr643, 2, typeof(object));
			bool flag1494 = vector3_513.Equals(other);
			Class383.Method07606(intPtr643, flag1494);
			class334_541.Method06526(intPtr643, 1, vector3_513);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr643, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02336(IntPtr intPtr644)
	{
		try
		{
			Class334 class334_542 = Class314.Method01031().Method00589(intPtr644);
			Vector3 vector3_514;
			class334_542.Method00607(intPtr644, 1, out vector3_514);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_542.Method00607(intPtr644, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector3.Distance(vector3_514, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr644, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr644, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02349(IntPtr intPtr645)
	{
		try
		{
			Class334 class334_543 = Class314.Method01031().Method00589(intPtr645);
			int num = Class383.Method07605(intPtr645);
			if (num == 4 && class334_543.Method06490<Vector3>(intPtr645, 1) && class334_543.Method06490<Vector3>(intPtr645, 2) && class334_543.Method06490<Vector3>(intPtr645, 3) && Class383.Method07632(intPtr645, 4) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_515;
				class334_543.Method00607(intPtr645, 1, out vector3_515);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_543.Method00607(intPtr645, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_543.Method00607(intPtr645, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				float smoothTime = (float)Class383.Method07594(intPtr645, 4);
				Vector3 vector3_516 = Vector3.SmoothDamp(vector3_515, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, smoothTime);
				class334_543.Method06549(intPtr645, vector3_516);
				class334_543.Method06549(intPtr645, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_543.Method06526(intPtr645, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				return 2;
			}
			if (num == 5 && class334_543.Method06490<Vector3>(intPtr645, 1) && class334_543.Method06490<Vector3>(intPtr645, 2) && class334_543.Method06490<Vector3>(intPtr645, 3) && Class383.Method07632(intPtr645, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr645, 5) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_543.Method00607(intPtr645, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_543.Method00607(intPtr645, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6;
				class334_543.Method00607(intPtr645, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				float smoothTime2 = (float)Class383.Method07594(intPtr645, 4);
				float maxSpeed = (float)Class383.Method07594(intPtr645, 5);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = Vector3.SmoothDamp(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6, smoothTime2, maxSpeed);
				class334_543.Method06549(intPtr645, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_543.Method06549(intPtr645, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				class334_543.Method06526(intPtr645, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII6);
				return 2;
			}
			if (num == 6 && class334_543.Method06490<Vector3>(intPtr645, 1) && class334_543.Method06490<Vector3>(intPtr645, 2) && class334_543.Method06490<Vector3>(intPtr645, 3) && Class383.Method07632(intPtr645, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr645, 5) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr645, 6) == Enum082.LUA_TNUMBER)
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7;
				class334_543.Method00607(intPtr645, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8;
				class334_543.Method00607(intPtr645, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9;
				class334_543.Method00607(intPtr645, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				float smoothTime3 = (float)Class383.Method07594(intPtr645, 4);
				float maxSpeed2 = (float)Class383.Method07594(intPtr645, 5);
				float deltaTime = (float)Class383.Method07594(intPtr645, 6);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3 = Vector3.SmoothDamp(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII7, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII8, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9, smoothTime3, maxSpeed2, deltaTime);
				class334_543.Method06549(intPtr645, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_543.Method06549(intPtr645, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				class334_543.Method06526(intPtr645, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII9);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr645, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr645, "invalid arguments to UnityEngine.Vector3.SmoothDamp!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02342(IntPtr intPtr646)
	{
		try
		{
			Class334 class334_544 = Class314.Method01031().Method00589(intPtr646);
			Vector3 vector3_517;
			class334_544.Method00607(intPtr646, 1, out vector3_517);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_544.Method00607(intPtr646, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_518 = Vector3.Scale(vector3_517, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_544.Method06549(intPtr646, vector3_518);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr646, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02339(IntPtr intPtr647)
	{
		try
		{
			Class334 class334_545 = Class314.Method01031().Method00589(intPtr647);
			Vector3 vector3_519;
			class334_545.Method00607(intPtr647, 1, out vector3_519);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_545.Method00607(intPtr647, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxDistanceDelta = (float)Class383.Method07594(intPtr647, 3);
			Vector3 vector3_520 = Vector3.MoveTowards(vector3_519, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxDistanceDelta);
			class334_545.Method06549(intPtr647, vector3_520);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr647, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02387(IntPtr intPtr648)
	{
		try
		{
			Class334 class334_546 = Class314.Method01031().Method00589(intPtr648);
			Vector3 vector3_521;
			class334_546.Method00607(intPtr648, 1, out vector3_521);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_546.Method00607(intPtr648, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float maxRadiansDelta = (float)Class383.Method07594(intPtr648, 3);
			float maxMagnitudeDelta = (float)Class383.Method07594(intPtr648, 4);
			Vector3 vector3_522 = Vector3.RotateTowards(vector3_521, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, maxRadiansDelta, maxMagnitudeDelta);
			class334_546.Method06549(intPtr648, vector3_522);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr648, "c# exception:" + ex);
		}
	}

	private static int Method03117(IntPtr intPtr649)
	{
		try
		{
			Class334 class334_547 = Class314.Method01031().Method05993(intPtr649);
			Vector3 vector3_523;
			class334_547.Method00607(intPtr649, 0, out vector3_523);
			float maxLength = (float)Class383.Method07594(intPtr649, 8);
			Vector3 vector3_524 = Vector3.ClampMagnitude(vector3_523, maxLength);
			class334_547.Method06549(intPtr649, vector3_524);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr649, "SfgQMOpNzw==" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02330(IntPtr intPtr650)
	{
		try
		{
			Class334 class334_548 = Class314.Method01031().Method00589(intPtr650);
			Vector3 vector3_525;
			class334_548.Method00607(intPtr650, 1, out vector3_525);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_548.Method00607(intPtr650, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_526 = Vector3.Max(vector3_525, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_548.Method06549(intPtr650, vector3_526);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr650, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03118(IntPtr intPtr651)
	{
		try
		{
			Class334 class334_549 = Class314.Method01031().Method00589(intPtr651);
			Vector3 vector3_527;
			class334_549.Method00607(intPtr651, 1, out vector3_527);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_549.Method00607(intPtr651, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_528 = Vector3.ProjectOnPlane(vector3_527, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_549.Method06549(intPtr651, vector3_528);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr651, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr652)
	{
		try
		{
			Class334 class334_550 = Class314.Method01031().Method00589(intPtr652);
			if (Class383.Method07605(intPtr652) == 4 && Class383.Method07632(intPtr652, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr652, 3) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr652, 4) == Enum082.LUA_TNUMBER)
			{
				float x = (float)Class383.Method07594(intPtr652, 2);
				float y = (float)Class383.Method07594(intPtr652, 3);
				float z = (float)Class383.Method07594(intPtr652, 4);
				Vector3 vector3_529 = new Vector3(x, y, z);
				class334_550.Method06549(intPtr652, vector3_529);
				return 1;
			}
			if (Class383.Method07605(intPtr652) == 3 && Class383.Method07632(intPtr652, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr652, 3) == Enum082.LUA_TNUMBER)
			{
				float x2 = (float)Class383.Method07594(intPtr652, 2);
				float y2 = (float)Class383.Method07594(intPtr652, 3);
				Vector3 iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2 = new Vector3(x2, y2);
				class334_550.Method06549(intPtr652, iJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
			if (Class383.Method07605(intPtr652) == 1)
			{
				class334_550.Method06549(intPtr652, default(Vector3));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr652, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr652, "invalid arguments to UnityEngine.Vector3 constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02402(IntPtr intPtr653)
	{
		try
		{
			Class334 class334_551 = Class314.Method01031().Method00589(intPtr653);
			Vector3 vector3_530;
			class334_551.Method00607(intPtr653, 1, out vector3_530);
			Class383.Method07512(intPtr653, vector3_530.z);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr653, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02756(IntPtr intPtr654)
	{
		try
		{
			Class334 class334_552 = Class314.Method01031().Method00589(intPtr654);
			Vector3 vector3_531;
			class334_552.Method00607(intPtr654, 1, out vector3_531);
			Vector3 vector3_532 = Vector3.Normalize(vector3_531);
			class334_552.Method06549(intPtr654, vector3_532);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr654, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02356(IntPtr intPtr655)
	{
		try
		{
			Class334 class334_553 = Class314.Method01031().Method00589(intPtr655);
			class334_553.Method06549(intPtr655, Vector3.one);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr655, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02341(IntPtr intPtr656)
	{
		try
		{
			Class334 class334_554 = Class314.Method01031().Method00589(intPtr656);
			if (class334_554.Method06490<Vector3>(intPtr656, 1) && class334_554.Method06490<Vector3>(intPtr656, 2))
			{
				Vector3 vector3_533;
				class334_554.Method00607(intPtr656, 1, out vector3_533);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_554.Method00607(intPtr656, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_554.Method06549(intPtr656, vector3_533 + IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr656, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr656, "invalid arguments to right hand of + operator, need UnityEngine.Vector3!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02332(IntPtr intPtr657)
	{
		try
		{
			Class334 class334_555 = Class314.Method01031().Method00589(intPtr657);
			Vector3 vector3_534;
			class334_555.Method00607(intPtr657, 1, out vector3_534);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_555.Method00607(intPtr657, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr657, 3);
			Vector3 vector3_535 = Vector3.Lerp(vector3_534, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_555.Method06549(intPtr657, vector3_535);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr657, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00971(IntPtr intPtr658)
	{
		try
		{
			Class334 class334_556 = Class314.Method01031().Method00589(intPtr658);
			Vector3 vector3_536;
			class334_556.Method00607(intPtr658, 1, out vector3_536);
			switch (Class383.Method07605(intPtr658))
			{
			case 1:
			{
				string jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2 = vector3_536.ToString();
				Class383.Method07555(intPtr658, jJIIJJJIJIIIIJJIJIIJJIJJJIJIIJIIIIJIIIJIIIIIIIJ2);
				class334_556.Method06526(intPtr658, 1, vector3_536);
				return 1;
			}
			case 2:
				if (Class383.Method07579(intPtr658, 2) || Class383.Method07632(intPtr658, 2) == Enum082.LUA_TSTRING)
				{
					string text = Class383.Method07607(intPtr658, 2);
					string text2022 = vector3_536.ToString(text);
					Class383.Method07555(intPtr658, text2022);
					class334_556.Method06526(intPtr658, 1, vector3_536);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr658, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr658, "invalid arguments to UnityEngine.Vector3.ToString!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02755(IntPtr intPtr659)
	{
		try
		{
			Class334 class334_557 = Class314.Method01031().Method00589(intPtr659);
			Vector3 vector3_537;
			class334_557.Method00607(intPtr659, 1, out vector3_537);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_557.Method00607(intPtr659, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_538 = Vector3.Project(vector3_537, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_557.Method06549(intPtr659, vector3_538);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr659, "c# exception:" + ex);
		}
	}

	private static int Method03119(IntPtr intPtr660)
	{
		try
		{
			Class334 class334_558 = Class314.Method01033().Method00589(intPtr660);
			class334_558.Method06549(intPtr660, Vector3.zero);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr660, "XPUXCrcNj4gjIA==" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02399(IntPtr intPtr661)
	{
		try
		{
			Class334 class334_559 = Class314.Method01031().Method00589(intPtr661);
			Vector3 vector3_539;
			class334_559.Method00607(intPtr661, 1, out vector3_539);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_559.Method00607(intPtr661, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float t = (float)Class383.Method07594(intPtr661, 3);
			Vector3 vector3_540 = Vector3.Slerp(vector3_539, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, t);
			class334_559.Method06549(intPtr661, vector3_540);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr661, "c# exception:" + ex);
		}
	}

	public static void Method00262(IntPtr intPtr662)
	{
		Class334 class334_560 = Class314.Method01031().Method00589(intPtr662);
		Type typeFromHandle = typeof(Vector3);
		Class089.Method02098(typeFromHandle, intPtr662, class334_560, 6, 6, 6, 3);
		Class089.Method02101(intPtr662, -4, "__add", Method02341);
		Class089.Method02101(intPtr662, -4, "__sub", Method02323);
		Class089.Method02101(intPtr662, -4, "__unm", Method02326);
		Class089.Method02101(intPtr662, -4, "__mul", Method02351);
		Class089.Method02101(intPtr662, -4, "__div", Method02350);
		Class089.Method02101(intPtr662, -4, "__eq", Method00966);
		Class089.Method02101(intPtr662, -3, "Set", Method02338);
		Class089.Method02101(intPtr662, -3, "Scale", Method02334);
		Class089.Method02101(intPtr662, -3, "GetHashCode", Method00976);
		Class089.Method02101(intPtr662, -3, "Equals", Method00952);
		Class089.Method02101(intPtr662, -3, "Normalize", Method02335);
		Class089.Method02101(intPtr662, -3, "ToString", Method00971);
		Class089.Method02101(intPtr662, -2, "normalized", Method02325);
		Class089.Method02101(intPtr662, -2, "magnitude", Method02324);
		Class089.Method02101(intPtr662, -2, "sqrMagnitude", Method02353);
		Class089.Method02101(intPtr662, -2, "x", Method02352);
		Class089.Method02101(intPtr662, -2, "y", Method02345);
		Class089.Method02101(intPtr662, -2, "z", Method02402);
		Class089.Method02101(intPtr662, -1, "x", Method02327);
		Class089.Method02101(intPtr662, -1, "y", Method02333);
		Class089.Method02101(intPtr662, -1, "z", Method02400);
		Class089.Method02100(typeFromHandle, intPtr662, class334_560, Method00275, Method00266, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr662, Method00271, 22, 8, 0);
		Class089.Method02101(intPtr662, -4, "Lerp", Method02332);
		Class089.Method02101(intPtr662, -4, "Slerp", Method02399);
		Class089.Method02101(intPtr662, -4, "OrthoNormalize", Method03121);
		Class089.Method02101(intPtr662, -4, "MoveTowards", Method02339);
		Class089.Method02101(intPtr662, -4, "RotateTowards", Method02387);
		Class089.Method02101(intPtr662, -4, "SmoothDamp", Method02349);
		Class089.Method02101(intPtr662, -4, "Scale", Method02342);
		Class089.Method02101(intPtr662, -4, "Cross", Method03125);
		Class089.Method02101(intPtr662, -4, "Reflect", Method03127);
		Class089.Method02101(intPtr662, -4, "Normalize", Method02756);
		Class089.Method02101(intPtr662, -4, "Dot", Method02340);
		Class089.Method02101(intPtr662, -4, "Project", Method02755);
		Class089.Method02101(intPtr662, -4, "ProjectOnPlane", Method03118);
		Class089.Method02101(intPtr662, -4, "Angle", Method02328);
		Class089.Method02101(intPtr662, -4, "Distance", Method02336);
		Class089.Method02101(intPtr662, -4, "ClampMagnitude", Method02331);
		Class089.Method02101(intPtr662, -4, "Magnitude", Method02758);
		Class089.Method02101(intPtr662, -4, "SqrMagnitude", Method02354);
		Class089.Method02101(intPtr662, -4, "Min", Method02346);
		Class089.Method02101(intPtr662, -4, "Max", Method02330);
		Class089.Method02103(intPtr662, class334_560, -4, "kEpsilon", 1E-05f);
		Class089.Method02101(intPtr662, -2, "zero", Method02357);
		Class089.Method02101(intPtr662, -2, "one", Method02356);
		Class089.Method02101(intPtr662, -2, "forward", Method01896);
		Class089.Method02101(intPtr662, -2, "back", Method03124);
		Class089.Method02101(intPtr662, -2, "up", Method01919);
		Class089.Method02101(intPtr662, -2, "down", Method03123);
		Class089.Method02101(intPtr662, -2, "left", Method03122);
		Class089.Method02101(intPtr662, -2, "right", Method01918);
		Class089.Method02105(typeFromHandle, intPtr662, class334_560);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00976(IntPtr intPtr663)
	{
		try
		{
			Class334 class334_561 = Class314.Method01031().Method00589(intPtr663);
			Vector3 vector3_541;
			class334_561.Method00607(intPtr663, 1, out vector3_541);
			int hashCode = vector3_541.GetHashCode();
			Class383.Method07616(intPtr663, hashCode);
			class334_561.Method06526(intPtr663, 1, vector3_541);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr663, "c# exception:" + ex);
		}
	}

	private static int Method03120(IntPtr intPtr664)
	{
		try
		{
			Class334 class334_562 = Class314.Method01033().Method05992(intPtr664);
			if (class334_562.Method06490<Vector3>(intPtr664, 1) && Class383.Method07632(intPtr664, 3) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_542;
				class334_562.Method00607(intPtr664, 1, out vector3_542);
				float num = (float)Class383.Method07594(intPtr664, 5);
				class334_562.Method06549(intPtr664, vector3_542 * num);
				return 0;
			}
			if (Class383.Method07632(intPtr664, 0) == Enum082.LUA_TBOOLEAN && class334_562.Method06490<Vector3>(intPtr664, 0))
			{
				float num2 = (float)Class383.Method07594(intPtr664, 0);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_562.Method00607(intPtr664, 6, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_562.Method06549(intPtr664, num2 * IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr664, "ID: " + ex);
		}
		return Class383.Method07549(intPtr664, "I");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02324(IntPtr intPtr665)
	{
		try
		{
			Class334 class334_563 = Class314.Method01031().Method00589(intPtr665);
			Vector3 vector3_543;
			class334_563.Method00607(intPtr665, 1, out vector3_543);
			Class383.Method07512(intPtr665, vector3_543.magnitude);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr665, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03121(IntPtr intPtr666)
	{
		try
		{
			Class334 class334_564 = Class314.Method01031().Method00589(intPtr666);
			int num = Class383.Method07605(intPtr666);
			if (num == 2 && class334_564.Method06490<Vector3>(intPtr666, 1) && class334_564.Method06490<Vector3>(intPtr666, 2))
			{
				Vector3 vector3_544;
				class334_564.Method00607(intPtr666, 1, out vector3_544);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_564.Method00607(intPtr666, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Vector3.OrthoNormalize(ref vector3_544, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_564.Method06549(intPtr666, vector3_544);
				class334_564.Method06526(intPtr666, 1, vector3_544);
				class334_564.Method06549(intPtr666, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_564.Method06526(intPtr666, 2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 2;
			}
			if (num == 3 && class334_564.Method06490<Vector3>(intPtr666, 1) && class334_564.Method06490<Vector3>(intPtr666, 2) && class334_564.Method06490<Vector3>(intPtr666, 3))
			{
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3;
				class334_564.Method00607(intPtr666, 1, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4;
				class334_564.Method00607(intPtr666, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5;
				class334_564.Method00607(intPtr666, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				Vector3.OrthoNormalize(ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4, ref IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				class334_564.Method06549(intPtr666, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_564.Method06526(intPtr666, 1, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII3);
				class334_564.Method06549(intPtr666, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_564.Method06526(intPtr666, 2, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII4);
				class334_564.Method06549(intPtr666, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				class334_564.Method06526(intPtr666, 3, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII5);
				return 3;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr666, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr666, "invalid arguments to UnityEngine.Vector3.OrthoNormalize!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01896(IntPtr intPtr667)
	{
		try
		{
			Class334 class334_565 = Class314.Method01031().Method00589(intPtr667);
			class334_565.Method06549(intPtr667, Vector3.forward);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr667, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03122(IntPtr intPtr668)
	{
		try
		{
			Class334 class334_566 = Class314.Method01031().Method00589(intPtr668);
			class334_566.Method06549(intPtr668, Vector3.left);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr668, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03123(IntPtr intPtr669)
	{
		try
		{
			Class334 class334_567 = Class314.Method01031().Method00589(intPtr669);
			class334_567.Method06549(intPtr669, Vector3.down);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr669, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03124(IntPtr intPtr670)
	{
		try
		{
			Class334 class334_568 = Class314.Method01031().Method00589(intPtr670);
			class334_568.Method06549(intPtr670, Vector3.back);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr670, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02326(IntPtr intPtr671)
	{
		Class334 class334_569 = Class314.Method01031().Method00589(intPtr671);
		try
		{
			Vector3 vector3_545;
			class334_569.Method00607(intPtr671, 1, out vector3_545);
			class334_569.Method06549(intPtr671, -vector3_545);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr671, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00966(IntPtr intPtr672)
	{
		try
		{
			Class334 class334_570 = Class314.Method01031().Method00589(intPtr672);
			if (class334_570.Method06490<Vector3>(intPtr672, 1) && class334_570.Method06490<Vector3>(intPtr672, 2))
			{
				Vector3 vector3_546;
				class334_570.Method00607(intPtr672, 1, out vector3_546);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_570.Method00607(intPtr672, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				Class383.Method07606(intPtr672, vector3_546 == IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr672, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr672, "invalid arguments to right hand of == operator, need UnityEngine.Vector3!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method01919(IntPtr intPtr673)
	{
		try
		{
			Class334 class334_571 = Class314.Method01031().Method00589(intPtr673);
			class334_571.Method06549(intPtr673, Vector3.up);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr673, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03125(IntPtr intPtr674)
	{
		try
		{
			Class334 class334_572 = Class314.Method01031().Method00589(intPtr674);
			Vector3 vector3_547;
			class334_572.Method00607(intPtr674, 1, out vector3_547);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_572.Method00607(intPtr674, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_548 = Vector3.Cross(vector3_547, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_572.Method06549(intPtr674, vector3_548);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr674, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02327(IntPtr intPtr675)
	{
		try
		{
			Class334 class334_573 = Class314.Method01031().Method00589(intPtr675);
			Vector3 vector3_549;
			class334_573.Method00607(intPtr675, 1, out vector3_549);
			vector3_549.x = (float)Class383.Method07594(intPtr675, 2);
			class334_573.Method06526(intPtr675, 1, vector3_549);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr675, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00266(IntPtr intPtr676)
	{
		Class334 class334_574 = Class314.Method01031().Method00589(intPtr676);
		try
		{
			if (class334_574.Method06490<Vector3>(intPtr676, 1) && Class383.Method07632(intPtr676, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr676, 3) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_550;
				class334_574.Method00607(intPtr676, 1, out vector3_550);
				int index = Class383.Method07515(intPtr676, 2);
				vector3_550[index] = (float)Class383.Method07594(intPtr676, 3);
				Class383.Method07606(intPtr676, true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr676, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr676, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02758(IntPtr intPtr677)
	{
		try
		{
			Class334 class334_575 = Class314.Method01031().Method00589(intPtr677);
			Vector3 vector3_551;
			class334_575.Method00607(intPtr677, 1, out vector3_551);
			float num = Vector3.Magnitude(vector3_551);
			Class383.Method07512(intPtr677, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr677, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02357(IntPtr intPtr678)
	{
		try
		{
			Class334 class334_576 = Class314.Method01031().Method00589(intPtr678);
			class334_576.Method06549(intPtr678, Vector3.zero);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr678, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02345(IntPtr intPtr679)
	{
		try
		{
			Class334 class334_577 = Class314.Method01031().Method00589(intPtr679);
			Vector3 vector3_552;
			class334_577.Method00607(intPtr679, 1, out vector3_552);
			Class383.Method07512(intPtr679, vector3_552.y);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr679, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method03126(IntPtr intPtr680)
	{
		try
		{
			Class334 class334_578 = Class314.Method01031().Method00589(intPtr680);
			class334_578.Method06549(intPtr680, Vector3.down);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr680, "grey" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02334(IntPtr intPtr681)
	{
		try
		{
			Class334 class334_579 = Class314.Method01031().Method00589(intPtr681);
			Vector3 vector3_553;
			class334_579.Method00607(intPtr681, 1, out vector3_553);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_579.Method00607(intPtr681, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			vector3_553.Scale(IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_579.Method06526(intPtr681, 1, vector3_553);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr681, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02354(IntPtr intPtr682)
	{
		try
		{
			Class334 class334_580 = Class314.Method01031().Method00589(intPtr682);
			Vector3 vector3_554;
			class334_580.Method00607(intPtr682, 1, out vector3_554);
			float num = Vector3.SqrMagnitude(vector3_554);
			Class383.Method07512(intPtr682, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr682, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02333(IntPtr intPtr683)
	{
		try
		{
			Class334 class334_581 = Class314.Method01031().Method00589(intPtr683);
			Vector3 vector3_555;
			class334_581.Method00607(intPtr683, 1, out vector3_555);
			vector3_555.y = (float)Class383.Method07594(intPtr683, 2);
			class334_581.Method06526(intPtr683, 1, vector3_555);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr683, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02335(IntPtr intPtr684)
	{
		try
		{
			Class334 class334_582 = Class314.Method01031().Method00589(intPtr684);
			Vector3 vector3_556;
			class334_582.Method00607(intPtr684, 1, out vector3_556);
			vector3_556.Normalize();
			class334_582.Method06526(intPtr684, 1, vector3_556);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr684, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	public static int Method00275(IntPtr intPtr685)
	{
		try
		{
			Class334 class334_583 = Class314.Method01031().Method00589(intPtr685);
			if (class334_583.Method06490<Vector3>(intPtr685, 1) && Class383.Method07632(intPtr685, 2) == Enum082.LUA_TNUMBER)
			{
				Vector3 vector3_557;
				class334_583.Method00607(intPtr685, 1, out vector3_557);
				int index = Class383.Method07515(intPtr685, 2);
				Class383.Method07606(intPtr685, true);
				Class383.Method07512(intPtr685, vector3_557[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr685, "c# exception:" + ex);
		}
		Class383.Method07606(intPtr685, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02328(IntPtr intPtr686)
	{
		try
		{
			Class334 class334_584 = Class314.Method01031().Method00589(intPtr686);
			Vector3 vector3_558;
			class334_584.Method00607(intPtr686, 1, out vector3_558);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_584.Method00607(intPtr686, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			float num = Vector3.Angle(vector3_558, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Class383.Method07512(intPtr686, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr686, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03127(IntPtr intPtr687)
	{
		try
		{
			Class334 class334_585 = Class314.Method01031().Method00589(intPtr687);
			Vector3 vector3_559;
			class334_585.Method00607(intPtr687, 1, out vector3_559);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_585.Method00607(intPtr687, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_560 = Vector3.Reflect(vector3_559, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_585.Method06549(intPtr687, vector3_560);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr687, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02346(IntPtr intPtr688)
	{
		try
		{
			Class334 class334_586 = Class314.Method01031().Method00589(intPtr688);
			Vector3 vector3_561;
			class334_586.Method00607(intPtr688, 1, out vector3_561);
			Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
			class334_586.Method00607(intPtr688, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			Vector3 vector3_562 = Vector3.Min(vector3_561, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
			class334_586.Method06549(intPtr688, vector3_562);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr688, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02323(IntPtr intPtr689)
	{
		try
		{
			Class334 class334_587 = Class314.Method01031().Method00589(intPtr689);
			if (class334_587.Method06490<Vector3>(intPtr689, 1) && class334_587.Method06490<Vector3>(intPtr689, 2))
			{
				Vector3 vector3_563;
				class334_587.Method00607(intPtr689, 1, out vector3_563);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_587.Method00607(intPtr689, 2, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				class334_587.Method06549(intPtr689, vector3_563 - IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr689, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr689, "invalid arguments to right hand of - operator, need UnityEngine.Vector3!");
	}

	public static int Method03128(IntPtr intPtr690)
	{
		try
		{
			Class334 class334_588 = Class314.Method01031().Method05993(intPtr690);
			if (class334_588.Method06490<Vector3>(intPtr690, 1) && Class383.Method07632(intPtr690, 8) == Enum082.LUA_TSTRING)
			{
				Vector3 vector3_564;
				class334_588.Method00607(intPtr690, 1, out vector3_564);
				int index = Class383.Method07515(intPtr690, 4);
				Class383.Method07606(intPtr690, false);
				Class383.Method07512(intPtr690, vector3_564[index]);
				return 5;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr690, "Body" + ex);
		}
		Class383.Method07606(intPtr690, false);
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02338(IntPtr intPtr691)
	{
		try
		{
			Class334 class334_589 = Class314.Method01031().Method00589(intPtr691);
			Vector3 vector3_565;
			class334_589.Method00607(intPtr691, 1, out vector3_565);
			float new_x = (float)Class383.Method07594(intPtr691, 2);
			float new_y = (float)Class383.Method07594(intPtr691, 3);
			float new_z = (float)Class383.Method07594(intPtr691, 4);
			vector3_565.Set(new_x, new_y, new_z);
			class334_589.Method06526(intPtr691, 1, vector3_565);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr691, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02352(IntPtr intPtr692)
	{
		try
		{
			Class334 class334_590 = Class314.Method01031().Method00589(intPtr692);
			Vector3 vector3_566;
			class334_590.Method00607(intPtr692, 1, out vector3_566);
			Class383.Method07512(intPtr692, vector3_566.x);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr692, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02331(IntPtr intPtr693)
	{
		try
		{
			Class334 class334_591 = Class314.Method01031().Method00589(intPtr693);
			Vector3 vector3_567;
			class334_591.Method00607(intPtr693, 1, out vector3_567);
			float maxLength = (float)Class383.Method07594(intPtr693, 2);
			Vector3 vector3_568 = Vector3.ClampMagnitude(vector3_567, maxLength);
			class334_591.Method06549(intPtr693, vector3_568);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr693, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method02400(IntPtr intPtr694)
	{
		try
		{
			Class334 class334_592 = Class314.Method01031().Method00589(intPtr694);
			Vector3 vector3_569;
			class334_592.Method00607(intPtr694, 1, out vector3_569);
			vector3_569.z = (float)Class383.Method07594(intPtr694, 2);
			class334_592.Method06526(intPtr694, 1, vector3_569);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr694, "c# exception:" + ex);
		}
		return 0;
	}
}
