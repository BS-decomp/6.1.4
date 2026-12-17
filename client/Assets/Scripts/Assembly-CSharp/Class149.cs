using System;
using System.Collections.Generic;
using UnityEngine;

public class Class149
{
	[Attribute002(typeof(Delegate029))]
	private static int Method03135(IntPtr intPtr695)
	{
		try
		{
			Class334 class334_593 = Class314.Method01031().Method00589(intPtr695);
			ParticleSystem particleSystem = (ParticleSystem)class334_593.Method06511(intPtr695, 1);
			particleSystem.enableEmission = Class383.Method07539(intPtr695, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr695, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03136(IntPtr intPtr696)
	{
		try
		{
			Class334 class334_594 = Class314.Method01031().Method00589(intPtr696);
			ParticleSystem particleSystem = (ParticleSystem)class334_594.Method06511(intPtr696, 1);
			ParticleSystem.Particle[] particles = (ParticleSystem.Particle[])class334_594.Method02215(intPtr696, 2, typeof(ParticleSystem.Particle[]));
			int particles2 = particleSystem.GetParticles(particles);
			Class383.Method07616(intPtr696, particles2);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr696, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03137(IntPtr intPtr697)
	{
		try
		{
			Class334 class334_595 = Class314.Method01031().Method00589(intPtr697);
			ParticleSystem particleSystem = (ParticleSystem)class334_595.Method06511(intPtr697, 1);
			int num = Class383.Method07605(intPtr697);
			if (num == 2 && Class383.Method07632(intPtr697, 2) == Enum082.LUA_TNUMBER)
			{
				float t = (float)Class383.Method07594(intPtr697, 2);
				particleSystem.Simulate(t);
				return 0;
			}
			if (num == 3 && Class383.Method07632(intPtr697, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr697, 3) == Enum082.LUA_TBOOLEAN)
			{
				float t2 = (float)Class383.Method07594(intPtr697, 2);
				bool withChildren = Class383.Method07539(intPtr697, 3);
				particleSystem.Simulate(t2, withChildren);
				return 0;
			}
			if (num == 4 && Class383.Method07632(intPtr697, 2) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr697, 3) == Enum082.LUA_TBOOLEAN && Class383.Method07632(intPtr697, 4) == Enum082.LUA_TBOOLEAN)
			{
				float t3 = (float)Class383.Method07594(intPtr697, 2);
				bool withChildren2 = Class383.Method07539(intPtr697, 3);
				bool restart = Class383.Method07539(intPtr697, 4);
				particleSystem.Simulate(t3, withChildren2, restart);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr697, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr697, "invalid arguments to UnityEngine.ParticleSystem.Simulate!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03138(IntPtr intPtr698)
	{
		try
		{
			Class334 class334_596 = Class314.Method01031().Method00589(intPtr698);
			ParticleSystem particleSystem = (ParticleSystem)class334_596.Method06511(intPtr698, 1);
			Class383.Method07512(intPtr698, particleSystem.startSize);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr698, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03139(IntPtr intPtr699)
	{
		try
		{
			Class334 class334_597 = Class314.Method01031().Method00589(intPtr699);
			ParticleSystem particleSystem = (ParticleSystem)class334_597.Method06511(intPtr699, 1);
			switch (Class383.Method07605(intPtr699))
			{
			case 1:
				particleSystem.Pause();
				return 0;
			case 2:
				if (Class383.Method07632(intPtr699, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool withChildren = Class383.Method07539(intPtr699, 2);
					particleSystem.Pause(withChildren);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr699, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr699, "invalid arguments to UnityEngine.ParticleSystem.Pause!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03140(IntPtr intPtr700)
	{
		try
		{
			Class334 class334_598 = Class314.Method01031().Method00589(intPtr700);
			ParticleSystem particleSystem = (ParticleSystem)class334_598.Method06511(intPtr700, 1);
			Class383.Method07606(intPtr700, particleSystem.isPlaying);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr700, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03141(IntPtr intPtr701)
	{
		try
		{
			Class334 class334_599 = Class314.Method01031().Method00589(intPtr701);
			ParticleSystem particleSystem = (ParticleSystem)class334_599.Method06511(intPtr701, 1);
			Class383.Method07620(intPtr701, particleSystem.randomSeed);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr701, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03142(IntPtr intPtr702)
	{
		try
		{
			Class334 class334_600 = Class314.Method01031().Method00589(intPtr702);
			ParticleSystem particleSystem = (ParticleSystem)class334_600.Method06511(intPtr702, 1);
			particleSystem.playOnAwake = Class383.Method07539(intPtr702, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr702, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03143(IntPtr intPtr703)
	{
		try
		{
			Class334 class334_601 = Class314.Method01031().Method00589(intPtr703);
			ParticleSystem particleSystem = (ParticleSystem)class334_601.Method06511(intPtr703, 1);
			particleSystem.playbackSpeed = (float)Class383.Method07594(intPtr703, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr703, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03144(IntPtr intPtr704)
	{
		try
		{
			Class334 class334_602 = Class314.Method01031().Method00589(intPtr704);
			ParticleSystem particleSystem = (ParticleSystem)class334_602.Method06511(intPtr704, 1);
			Class383.Method07616(intPtr704, particleSystem.GetSafeCollisionEventSize());
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr704, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03145(IntPtr intPtr705)
	{
		try
		{
			Class334 class334_603 = Class314.Method01031().Method00589(intPtr705);
			ParticleSystem particleSystem = (ParticleSystem)class334_603.Method06511(intPtr705, 1);
			Class383.Method07606(intPtr705, particleSystem.isStopped);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr705, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03146(IntPtr intPtr706)
	{
		try
		{
			Class334 class334_604 = Class314.Method01031().Method00589(intPtr706);
			ParticleSystem particleSystem = (ParticleSystem)class334_604.Method06511(intPtr706, 1);
			particleSystem.loop = Class383.Method07539(intPtr706, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr706, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method03147(IntPtr intPtr707)
	{
		try
		{
			Class334 class334_605 = Class314.Method01033().Method05993(intPtr707);
			ParticleSystem particleSystem = (ParticleSystem)class334_605.Method06511(intPtr707, 0);
			Class383.Method07606(intPtr707, particleSystem.isStopped);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr707, "Select" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03148(IntPtr intPtr708)
	{
		try
		{
			Class334 class334_606 = Class314.Method01031().Method00589(intPtr708);
			ParticleSystem particleSystem = (ParticleSystem)class334_606.Method06511(intPtr708, 1);
			Class383.Method07616(intPtr708, particleSystem.particleCount);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr708, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03149(IntPtr intPtr709)
	{
		try
		{
			Class334 class334_607 = Class314.Method01031().Method00589(intPtr709);
			ParticleSystem particleSystem = (ParticleSystem)class334_607.Method06511(intPtr709, 1);
			particleSystem.randomSeed = Class383.Method07608(intPtr709, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr709, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00295(IntPtr intPtr710)
	{
		try
		{
			Class334 class334_608 = Class314.Method01031().Method00589(intPtr710);
			ParticleSystem particleSystem = (ParticleSystem)class334_608.Method06511(intPtr710, 1);
			particleSystem.time = (float)Class383.Method07594(intPtr710, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr710, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03150(IntPtr intPtr711)
	{
		try
		{
			Class334 class334_609 = Class314.Method01031().Method00589(intPtr711);
			ParticleSystem particleSystem = (ParticleSystem)class334_609.Method06511(intPtr711, 1);
			particleSystem.startDelay = (float)Class383.Method07594(intPtr711, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr711, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method00304(IntPtr intPtr712)
	{
		try
		{
			Class334 class334_610 = Class314.Method01031().Method05992(intPtr712);
			if (Class383.Method07605(intPtr712) == 1)
			{
				ParticleSystem particleSystem5 = new ParticleSystem();
				class334_610.Method03480(intPtr712, particleSystem5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr712, "PhotonSetPosition" + ex);
		}
		return Class383.Method07549(intPtr712, "ServerList");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03151(IntPtr intPtr713)
	{
		try
		{
			Class334 class334_611 = Class314.Method01031().Method00589(intPtr713);
			ParticleSystem particleSystem = (ParticleSystem)class334_611.Method06511(intPtr713, 1);
			Class383.Method07512(intPtr713, particleSystem.playbackSpeed);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr713, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03152(IntPtr intPtr714)
	{
		try
		{
			Class334 class334_612 = Class314.Method01031().Method00589(intPtr714);
			ParticleSystem particleSystem = (ParticleSystem)class334_612.Method06511(intPtr714, 1);
			Color color106;
			class334_612.Method00607(intPtr714, 2, out color106);
			particleSystem.startColor = color106;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr714, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method03153(IntPtr intPtr715)
	{
		try
		{
			Class334 class334_613 = Class314.Method01033().Method05992(intPtr715);
			ParticleSystem particleSystem = (ParticleSystem)class334_613.Method06494(intPtr715, 0);
			switch (Class383.Method07605(intPtr715))
			{
			case 0:
				particleSystem.Pause();
				return 0;
			case 1:
				if (Class383.Method07632(intPtr715, 4) == Enum082.LUA_TNIL)
				{
					bool withChildren = Class383.Method07539(intPtr715, 5);
					particleSystem.Pause(withChildren);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr715, "Region" + ex);
		}
		return Class383.Method07549(intPtr715, "ShowAvatars");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03154(IntPtr intPtr716)
	{
		try
		{
			Class334 class334_614 = Class314.Method01031().Method00589(intPtr716);
			ParticleSystem particleSystem = (ParticleSystem)class334_614.Method06511(intPtr716, 1);
			particleSystem.startSpeed = (float)Class383.Method07594(intPtr716, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr716, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method03155(IntPtr intPtr717)
	{
		try
		{
			Class334 class334_615 = Class314.Method01033().Method00589(intPtr717);
			ParticleSystem particleSystem = (ParticleSystem)class334_615.Method06494(intPtr717, 0);
			particleSystem.randomSeed = Class383.Method07608(intPtr717, 3);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr717, "..." + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03156(IntPtr intPtr718)
	{
		try
		{
			Class334 class334_616 = Class314.Method01031().Method00589(intPtr718);
			ParticleSystem particleSystem = (ParticleSystem)class334_616.Method06511(intPtr718, 1);
			class334_616.Method03480(intPtr718, particleSystem.simulationSpace);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr718, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03157(IntPtr intPtr719)
	{
		try
		{
			Class334 class334_617 = Class314.Method01031().Method00589(intPtr719);
			ParticleSystem particleSystem = (ParticleSystem)class334_617.Method06511(intPtr719, 1);
			Class383.Method07512(intPtr719, particleSystem.startRotation);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr719, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03158(IntPtr intPtr720)
	{
		try
		{
			Class334 class334_618 = Class314.Method01031().Method00589(intPtr720);
			ParticleSystem particleSystem = (ParticleSystem)class334_618.Method06511(intPtr720, 1);
			ParticleSystemSimulationSpace particleSystemSimulationSpace1;
			class334_618.Method00607(intPtr720, 2, out particleSystemSimulationSpace1);
			particleSystem.simulationSpace = particleSystemSimulationSpace1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr720, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03159(IntPtr intPtr721)
	{
		try
		{
			Class334 class334_619 = Class314.Method01031().Method00589(intPtr721);
			ParticleSystem particleSystem = (ParticleSystem)class334_619.Method06511(intPtr721, 1);
			Class383.Method07512(intPtr721, particleSystem.gravityModifier);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr721, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00281(IntPtr intPtr722)
	{
		try
		{
			Class334 class334_620 = Class314.Method01031().Method00589(intPtr722);
			ParticleSystem particleSystem = (ParticleSystem)class334_620.Method06511(intPtr722, 1);
			switch (Class383.Method07605(intPtr722))
			{
			case 1:
				particleSystem.Clear();
				return 0;
			case 2:
				if (Class383.Method07632(intPtr722, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool withChildren = Class383.Method07539(intPtr722, 2);
					particleSystem.Clear(withChildren);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr722, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr722, "invalid arguments to UnityEngine.ParticleSystem.Clear!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03160(IntPtr intPtr723)
	{
		try
		{
			Class334 class334_621 = Class314.Method01031().Method00589(intPtr723);
			ParticleSystem particleSystem = (ParticleSystem)class334_621.Method06511(intPtr723, 1);
			Class383.Method07512(intPtr723, particleSystem.startSpeed);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr723, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03161(IntPtr intPtr724)
	{
		try
		{
			Class334 class334_622 = Class314.Method01031().Method00589(intPtr724);
			ParticleSystem particleSystem = (ParticleSystem)class334_622.Method06511(intPtr724, 1);
			particleSystem.startRotation = (float)Class383.Method07594(intPtr724, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr724, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03162(IntPtr intPtr725)
	{
		try
		{
			Class334 class334_623 = Class314.Method01031().Method00589(intPtr725);
			ParticleSystem particleSystem = (ParticleSystem)class334_623.Method06511(intPtr725, 1);
			Class383.Method07616(intPtr725, particleSystem.maxParticles);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr725, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03163(IntPtr intPtr726)
	{
		try
		{
			Class334 class334_624 = Class314.Method01031().Method00589(intPtr726);
			ParticleSystem particleSystem = (ParticleSystem)class334_624.Method06511(intPtr726, 1);
			Class383.Method07512(intPtr726, particleSystem.emissionRate);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr726, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03164(IntPtr intPtr727)
	{
		try
		{
			Class334 class334_625 = Class314.Method01031().Method00589(intPtr727);
			ParticleSystem particleSystem = (ParticleSystem)class334_625.Method06511(intPtr727, 1);
			switch (Class383.Method07605(intPtr727))
			{
			case 1:
				particleSystem.Play();
				return 0;
			case 2:
				if (Class383.Method07632(intPtr727, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool withChildren = Class383.Method07539(intPtr727, 2);
					particleSystem.Play(withChildren);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr727, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr727, "invalid arguments to UnityEngine.ParticleSystem.Play!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03165(IntPtr intPtr728)
	{
		try
		{
			Class334 class334_626 = Class314.Method01031().Method00589(intPtr728);
			ParticleSystem particleSystem = (ParticleSystem)class334_626.Method06511(intPtr728, 1);
			particleSystem.startLifetime = (float)Class383.Method07594(intPtr728, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr728, "c# exception:" + ex);
		}
		return 0;
	}

	private static int Method03166(IntPtr intPtr729)
	{
		try
		{
			Class334 class334_627 = Class314.Method01031().Method05992(intPtr729);
			ParticleSystem particleSystem = (ParticleSystem)class334_627.Method06494(intPtr729, 0);
			ParticleSystemSimulationSpace particleSystemSimulationSpace2;
			class334_627.Method00607(intPtr729, 1, out particleSystemSimulationSpace2);
			particleSystem.simulationSpace = particleSystemSimulationSpace2;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr729, "System.Core," + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00302(IntPtr intPtr730)
	{
		try
		{
			Class334 class334_628 = Class314.Method01031().Method00589(intPtr730);
			ParticleSystem particleSystem = (ParticleSystem)class334_628.Method06511(intPtr730, 1);
			Class383.Method07512(intPtr730, particleSystem.time);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr730, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03167(IntPtr intPtr731)
	{
		try
		{
			Class334 class334_629 = Class314.Method01031().Method00589(intPtr731);
			ParticleSystem particleSystem = (ParticleSystem)class334_629.Method06511(intPtr731, 1);
			GameObject go = (GameObject)class334_629.Method02215(intPtr731, 2, typeof(GameObject));
			List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
			int collisionEvents2 = particleSystem.GetCollisionEvents(go, collisionEvents);
			Class383.Method07616(intPtr731, collisionEvents2);
			return 1;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr731, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03168(IntPtr intPtr732)
	{
		try
		{
			Class334 class334_630 = Class314.Method01031().Method00589(intPtr732);
			ParticleSystem particleSystem = (ParticleSystem)class334_630.Method06511(intPtr732, 1);
			Class383.Method07512(intPtr732, particleSystem.duration);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr732, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03169(IntPtr intPtr733)
	{
		try
		{
			Class334 class334_631 = Class314.Method01031().Method00589(intPtr733);
			ParticleSystem particleSystem = (ParticleSystem)class334_631.Method06511(intPtr733, 1);
			Class383.Method07512(intPtr733, particleSystem.startDelay);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr733, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03170(IntPtr intPtr734)
	{
		try
		{
			Class334 class334_632 = Class314.Method01031().Method00589(intPtr734);
			ParticleSystem particleSystem = (ParticleSystem)class334_632.Method06511(intPtr734, 1);
			particleSystem.startSize = (float)Class383.Method07594(intPtr734, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr734, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03171(IntPtr intPtr735)
	{
		try
		{
			Class334 class334_633 = Class314.Method01031().Method00589(intPtr735);
			ParticleSystem particleSystem = (ParticleSystem)class334_633.Method06511(intPtr735, 1);
			switch (Class383.Method07605(intPtr735))
			{
			case 1:
			{
				bool iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2 = particleSystem.IsAlive();
				Class383.Method07606(intPtr735, iJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI2);
				return 1;
			}
			case 2:
				if (Class383.Method07632(intPtr735, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool withChildren = Class383.Method07539(intPtr735, 2);
					bool flag1495 = particleSystem.IsAlive(withChildren);
					Class383.Method07606(intPtr735, flag1495);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr735, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr735, "invalid arguments to UnityEngine.ParticleSystem.IsAlive!");
	}

	private static int Method03172(IntPtr intPtr736)
	{
		try
		{
			Class334 class334_634 = Class314.Method01031().Method05992(intPtr736);
			ParticleSystem particleSystem = (ParticleSystem)class334_634.Method06511(intPtr736, 0);
			Class383.Method07512(intPtr736, particleSystem.startRotation);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr736, "fPQPJrkNjg==" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method00271(IntPtr intPtr737)
	{
		try
		{
			Class334 class334_635 = Class314.Method01031().Method00589(intPtr737);
			if (Class383.Method07605(intPtr737) == 1)
			{
				ParticleSystem particleSystem6 = new ParticleSystem();
				class334_635.Method03480(intPtr737, particleSystem6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr737, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr737, "invalid arguments to UnityEngine.ParticleSystem constructor!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03173(IntPtr intPtr738)
	{
		try
		{
			Class334 class334_636 = Class314.Method01031().Method00589(intPtr738);
			ParticleSystem particleSystem = (ParticleSystem)class334_636.Method06511(intPtr738, 1);
			switch (Class383.Method07605(intPtr738))
			{
			case 1:
				particleSystem.Stop();
				return 0;
			case 2:
				if (Class383.Method07632(intPtr738, 2) == Enum082.LUA_TBOOLEAN)
				{
					bool withChildren = Class383.Method07539(intPtr738, 2);
					particleSystem.Stop(withChildren);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr738, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr738, "invalid arguments to UnityEngine.ParticleSystem.Stop!");
	}

	public static void Method00262(IntPtr intPtr739)
	{
		Class334 class334_637 = Class314.Method01031().Method00589(intPtr739);
		Type typeFromHandle = typeof(ParticleSystem);
		Class089.Method02098(typeFromHandle, intPtr739, class334_637, 0, 10, 22, 16);
		Class089.Method02101(intPtr739, -3, "SetParticles", Method03183);
		Class089.Method02101(intPtr739, -3, "GetParticles", Method03136);
		Class089.Method02101(intPtr739, -3, "GetCollisionEvents", Method03167);
		Class089.Method02101(intPtr739, -3, "Simulate", Method03137);
		Class089.Method02101(intPtr739, -3, "Play", Method03164);
		Class089.Method02101(intPtr739, -3, "Stop", Method03173);
		Class089.Method02101(intPtr739, -3, "Pause", Method03139);
		Class089.Method02101(intPtr739, -3, "Clear", Method00281);
		Class089.Method02101(intPtr739, -3, "IsAlive", Method03171);
		Class089.Method02101(intPtr739, -3, "Emit", Method03178);
		Class089.Method02101(intPtr739, -2, "startDelay", Method03169);
		Class089.Method02101(intPtr739, -2, "isPlaying", Method03140);
		Class089.Method02101(intPtr739, -2, "isStopped", Method03145);
		Class089.Method02101(intPtr739, -2, "isPaused", Method03175);
		Class089.Method02101(intPtr739, -2, "loop", Method03181);
		Class089.Method02101(intPtr739, -2, "playOnAwake", Method03185);
		Class089.Method02101(intPtr739, -2, "time", Method00302);
		Class089.Method02101(intPtr739, -2, "duration", Method03168);
		Class089.Method02101(intPtr739, -2, "playbackSpeed", Method03151);
		Class089.Method02101(intPtr739, -2, "particleCount", Method03148);
		Class089.Method02101(intPtr739, -2, "safeCollisionEventSize", Method03144);
		Class089.Method02101(intPtr739, -2, "enableEmission", Method03174);
		Class089.Method02101(intPtr739, -2, "emissionRate", Method03163);
		Class089.Method02101(intPtr739, -2, "startSpeed", Method03160);
		Class089.Method02101(intPtr739, -2, "startSize", Method03138);
		Class089.Method02101(intPtr739, -2, "startColor", Method03176);
		Class089.Method02101(intPtr739, -2, "startRotation", Method03157);
		Class089.Method02101(intPtr739, -2, "startLifetime", Method03180);
		Class089.Method02101(intPtr739, -2, "gravityModifier", Method03159);
		Class089.Method02101(intPtr739, -2, "maxParticles", Method03162);
		Class089.Method02101(intPtr739, -2, "simulationSpace", Method03156);
		Class089.Method02101(intPtr739, -2, "randomSeed", Method03141);
		Class089.Method02101(intPtr739, -1, "startDelay", Method03150);
		Class089.Method02101(intPtr739, -1, "loop", Method03146);
		Class089.Method02101(intPtr739, -1, "playOnAwake", Method03142);
		Class089.Method02101(intPtr739, -1, "time", Method00295);
		Class089.Method02101(intPtr739, -1, "playbackSpeed", Method03143);
		Class089.Method02101(intPtr739, -1, "enableEmission", Method03135);
		Class089.Method02101(intPtr739, -1, "emissionRate", Method03184);
		Class089.Method02101(intPtr739, -1, "startSpeed", Method03154);
		Class089.Method02101(intPtr739, -1, "startSize", Method03170);
		Class089.Method02101(intPtr739, -1, "startColor", Method03152);
		Class089.Method02101(intPtr739, -1, "startRotation", Method03161);
		Class089.Method02101(intPtr739, -1, "startLifetime", Method03165);
		Class089.Method02101(intPtr739, -1, "gravityModifier", Method03182);
		Class089.Method02101(intPtr739, -1, "maxParticles", Method03179);
		Class089.Method02101(intPtr739, -1, "simulationSpace", Method03158);
		Class089.Method02101(intPtr739, -1, "randomSeed", Method03149);
		Class089.Method02100(typeFromHandle, intPtr739, class334_637, null, null, null, null, null);
		Class089.Method02104(typeFromHandle, intPtr739, Method00271, 1, 0, 0);
		Class089.Method02105(typeFromHandle, intPtr739, class334_637);
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03174(IntPtr intPtr740)
	{
		try
		{
			Class334 class334_638 = Class314.Method01031().Method00589(intPtr740);
			ParticleSystem particleSystem = (ParticleSystem)class334_638.Method06511(intPtr740, 1);
			Class383.Method07606(intPtr740, particleSystem.enableEmission);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr740, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03175(IntPtr intPtr741)
	{
		try
		{
			Class334 class334_639 = Class314.Method01031().Method00589(intPtr741);
			ParticleSystem particleSystem = (ParticleSystem)class334_639.Method06511(intPtr741, 1);
			Class383.Method07606(intPtr741, particleSystem.isPaused);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr741, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03176(IntPtr intPtr742)
	{
		try
		{
			Class334 class334_640 = Class314.Method01031().Method00589(intPtr742);
			ParticleSystem particleSystem = (ParticleSystem)class334_640.Method06511(intPtr742, 1);
			class334_640.Method06492(intPtr742, particleSystem.startColor);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr742, "c# exception:" + ex);
		}
		return 1;
	}

	private static int Method03177(IntPtr intPtr743)
	{
		try
		{
			Class334 class334_641 = Class314.Method01033().Method05993(intPtr743);
			ParticleSystem particleSystem = (ParticleSystem)class334_641.Method06494(intPtr743, 1);
			class334_641.Method06492(intPtr743, particleSystem.startColor);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr743, "uploadProgress" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03178(IntPtr intPtr744)
	{
		try
		{
			Class334 class334_642 = Class314.Method01031().Method00589(intPtr744);
			ParticleSystem particleSystem = (ParticleSystem)class334_642.Method06511(intPtr744, 1);
			int num = Class383.Method07605(intPtr744);
			if (num == 2 && Class383.Method07632(intPtr744, 2) == Enum082.LUA_TNUMBER)
			{
				int count = Class383.Method07515(intPtr744, 2);
				particleSystem.Emit(count);
				return 0;
			}
			if (num == 2 && class334_642.Method06490<ParticleSystem.Particle>(intPtr744, 2))
			{
				ParticleSystem.Particle particle1;
				class334_642.Method00607(intPtr744, 2, out particle1);
				particleSystem.Emit(particle1);
				return 0;
			}
			if (num == 6 && class334_642.Method06490<Vector3>(intPtr744, 2) && class334_642.Method06490<Vector3>(intPtr744, 3) && Class383.Method07632(intPtr744, 4) == Enum082.LUA_TNUMBER && Class383.Method07632(intPtr744, 5) == Enum082.LUA_TNUMBER && class334_642.Method06490<Color32>(intPtr744, 6))
			{
				Vector3 vector3_570;
				class334_642.Method00607(intPtr744, 2, out vector3_570);
				Vector3 IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2;
				class334_642.Method00607(intPtr744, 3, out IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2);
				float size = (float)Class383.Method07594(intPtr744, 4);
				float lifetime = (float)Class383.Method07594(intPtr744, 5);
				Color32 IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2;
				class334_642.Method00607(intPtr744, 6, out IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				particleSystem.Emit(vector3_570, IJJIJJJJJIIIJJIJIJIJJIIIJJJJIIIIIIIJJJIJJIJIIII2, size, lifetime, IJIJIJJIIIIIIIJIIJIIJIIJJJIJJJIJJJJJJIJIIIIJJII2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr744, "c# exception:" + ex);
		}
		return Class383.Method07549(intPtr744, "invalid arguments to UnityEngine.ParticleSystem.Emit!");
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03179(IntPtr intPtr745)
	{
		try
		{
			Class334 class334_643 = Class314.Method01031().Method00589(intPtr745);
			ParticleSystem particleSystem = (ParticleSystem)class334_643.Method06511(intPtr745, 1);
			particleSystem.maxParticles = Class383.Method07515(intPtr745, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr745, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03180(IntPtr intPtr746)
	{
		try
		{
			Class334 class334_644 = Class314.Method01031().Method00589(intPtr746);
			ParticleSystem particleSystem = (ParticleSystem)class334_644.Method06511(intPtr746, 1);
			Class383.Method07512(intPtr746, particleSystem.startLifetime);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr746, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03181(IntPtr intPtr747)
	{
		try
		{
			Class334 class334_645 = Class314.Method01031().Method00589(intPtr747);
			ParticleSystem particleSystem = (ParticleSystem)class334_645.Method06511(intPtr747, 1);
			Class383.Method07606(intPtr747, particleSystem.loop);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr747, "c# exception:" + ex);
		}
		return 1;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03182(IntPtr intPtr748)
	{
		try
		{
			Class334 class334_646 = Class314.Method01031().Method00589(intPtr748);
			ParticleSystem particleSystem = (ParticleSystem)class334_646.Method06511(intPtr748, 1);
			particleSystem.gravityModifier = (float)Class383.Method07594(intPtr748, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr748, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03183(IntPtr intPtr749)
	{
		try
		{
			Class334 class334_647 = Class314.Method01031().Method00589(intPtr749);
			ParticleSystem particleSystem = (ParticleSystem)class334_647.Method06511(intPtr749, 1);
			ParticleSystem.Particle[] particles = (ParticleSystem.Particle[])class334_647.Method02215(intPtr749, 2, typeof(ParticleSystem.Particle[]));
			int size = Class383.Method07515(intPtr749, 3);
			particleSystem.SetParticles(particles, size);
			return 0;
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr749, "c# exception:" + ex);
		}
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03184(IntPtr intPtr750)
	{
		try
		{
			Class334 class334_648 = Class314.Method01031().Method00589(intPtr750);
			ParticleSystem particleSystem = (ParticleSystem)class334_648.Method06511(intPtr750, 1);
			particleSystem.emissionRate = (float)Class383.Method07594(intPtr750, 2);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr750, "c# exception:" + ex);
		}
		return 0;
	}

	[Attribute002(typeof(Delegate029))]
	private static int Method03185(IntPtr intPtr751)
	{
		try
		{
			Class334 class334_649 = Class314.Method01031().Method00589(intPtr751);
			ParticleSystem particleSystem = (ParticleSystem)class334_649.Method06511(intPtr751, 1);
			Class383.Method07606(intPtr751, particleSystem.playOnAwake);
		}
		catch (Exception ex)
		{
			return Class383.Method07549(intPtr751, "c# exception:" + ex);
		}
		return 1;
	}
}
