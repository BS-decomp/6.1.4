using System;
using System.Runtime.CompilerServices;
using System.Timers;
using ExitGames.Client.Photon;

public class MonoBehaviour164 : MonoBehaviour109
{
	private bool flag237;

	private Timer timer1;

	public static int number350 = 2000;

	private byte byteValue96;

	private byte byteValue97;

	private byte byteValue98;

	[CompilerGenerated]
	private static TimerManager.Callback callback121;

	[Attribute012]
	private void Method03651(Class067 class067_65)
	{
		double num = Class033.Method01119();
		if (class067_65.Method01684() + (double)MonoBehaviour403.int1 > num)
		{
			byteValue97 = 0;
			if (class067_65.Method01684() - num >= (double)MonoBehaviour403.int1)
			{
				byteValue96++;
				if (byteValue96 >= MonoBehaviour403.int3)
				{
					MonoBehaviour309.text204 = Class214.Method00607("ServerAdminSpeedHack");
					MonoBehaviour178.Method00934("Server Time Error");
				}
			}
		}
		else
		{
			byteValue97++;
			if (byteValue97 >= MonoBehaviour403.int3)
			{
				MonoBehaviour178.Method03760();
			}
		}
	}

	private void OnEnable()
	{
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Combine(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		Class033.delegate017_2 = (Class033.Delegate017)Delegate.Combine(Class033.delegate017_2, new Class033.Delegate017(OnPhotonPlayerPropertiesChanged));
	}

	private void Method00932()
	{
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Combine(Class033.delegate019_1, new Class033.Delegate019(Method03657));
		Class033.delegate017_2 = (Class033.Delegate017)Delegate.Combine(Class033.delegate017_2, new Class033.Delegate017(OnPhotonPlayerPropertiesChanged));
	}

	private void OnApplicationPause(bool flag947)
	{
		if (Class033.Method01096())
		{
			return;
		}
		flag237 = flag947;
		if (flag237)
		{
			if (timer1 != null)
			{
				return;
			}
			timer1 = new Timer();
			timer1.Elapsed += delegate
			{
				timer1.Stop();
				timer1 = null;
				if (flag237)
				{
					Class033.Method01162();
					Class033.class378_1.SendOutgoingCommands();
				}
			};
			timer1.Interval = number350;
			timer1.Enabled = true;
		}
		else if (timer1 != null)
		{
			timer1.Stop();
			timer1 = null;
		}
	}

	private void Method03652()
	{
		if (Class033.Method01174() >= 200)
		{
			MonoBehaviour067.Method00549(Class214.Method00607("High Ping"));
			byteValue98++;
			if (byteValue98 > MonoBehaviour403.int3)
			{
				MonoBehaviour309.text204 = Class214.Method00607("High Ping");
				Class033.Method01162();
			}
		}
		else if (byteValue98 > 0)
		{
			byteValue98--;
		}
	}

	[CompilerGenerated]
	private static void Method03653()
	{
		int num = Class033.Method01085().Method05807();
		for (int i = 0; i < Class033.Method01090().Length; i++)
		{
			if (Class033.Method01090()[i].Method05807() == num)
			{
				Class033.Method01162();
			}
		}
		if (Class033.Method01096())
		{
			return;
		}
		if (Class033.Method01084().Method05497() != Class280.Method05497())
		{
			Class033.Method01162();
		}
		if (Class280.Method05497() == "50Traps")
		{
			if (Class033.Method01084().Method00777() > 32)
			{
				object value;
				Class033.Method01084().Method00608().TryGetValue("xor", out value);
				if (value.ToString() != Class243.Method04914("QvAEJbw="))
				{
					Class033.Method01162();
				}
			}
		}
		else if (Class033.Method01084().Method00777() > 13)
		{
			object value2;
			Class033.Method01084().Method00608().TryGetValue("xor", out value2);
			if (value2.ToString() != Class243.Method04914("QvAEJbw="))
			{
				Class033.Method01162();
			}
		}
		if (num != CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID) || num <= 0)
		{
			Class033.Method01162();
		}
		if (string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName)) || Class033.Method01085().Method00596() != CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName))
		{
			Class033.Method01162();
		}
	}

	private void OnPhotonPlayerPropertiesChanged(object[] arrayOfObject36)
	{
		Class012 class012_194 = (Class012)arrayOfObject36[MonoBehaviour403.int0];
		Hashtable hashtable = (Hashtable)arrayOfObject36[MonoBehaviour403.int1];
		if (class012_194.flag29 && (hashtable.ContainsKey(Class305.text223) || hashtable.ContainsKey(Class305.text217)))
		{
			Class033.Method01162();
		}
	}

	private void Method03654(Class067 class067_66)
	{
		double num = Class033.Method01119();
		if (class067_66.Method01684() + (double)MonoBehaviour403.int1 > num)
		{
			byteValue97 = 0;
			if (class067_66.Method01684() - num >= (double)MonoBehaviour403.int1)
			{
				byteValue96 += 0;
				if (byteValue96 >= MonoBehaviour403.int3)
				{
					MonoBehaviour309.text204 = Class214.Method00607("c# exception:", false);
					MonoBehaviour178.Method00934("ControllerManager.SetRotation");
				}
			}
		}
		else
		{
			byteValue97 += 0;
			if (byteValue97 >= MonoBehaviour403.int3)
			{
				MonoBehaviour178.Method03760();
			}
		}
	}

	private void Method03655()
	{
		if (Class033.Method00622())
		{
			Class183.Method01184("PhotonCheckTime", PhotonTargets.All);
		}
	}

	private void Start()
	{
		if (!Class033.Method01096() && !Class280.Method05486(Class033.Method01084().Method05811()) && !Class280.flag418)
		{
			Class033.Method01162();
			return;
		}
		Class183.Method03784("OnTest", Method03659);
		Class183.Method03784("PhotonCheckTime", Method03651);
		TimerManager.In(MonoBehaviour403.int5, -MonoBehaviour403.int1, MonoBehaviour403.int5, Method03656);
		TimerManager.In(MonoBehaviour403.int10, -MonoBehaviour403.int1, MonoBehaviour403.int10, Method03655);
		if (Class033.Method01084().Method05823())
		{
			TimerManager.In(MonoBehaviour403.int2, -MonoBehaviour403.int1, MonoBehaviour403.int2, Method03652);
		}
		TimerManager.In(MonoBehaviour403.float1, () =>
		{
			int num = Class033.Method01085().Method05807();
			for (int i = 0; i < Class033.Method01090().Length; i++)
			{
				if (Class033.Method01090()[i].Method05807() == num)
				{
					Class033.Method01162();
				}
			}
			if (!Class033.Method01096())
			{
				if (Class033.Method01084().Method05497() != Class280.Method05497())
				{
					Class033.Method01162();
				}
				if (Class280.Method05497() == "50Traps")
				{
					if (Class033.Method01084().Method00777() > 32)
					{
						object value;
						Class033.Method01084().Method00608().TryGetValue("xor", out value);
						if (value.ToString() != Class243.Method04914("QvAEJbw="))
						{
							Class033.Method01162();
						}
					}
				}
				else if (Class033.Method01084().Method00777() > 13)
				{
					object value2;
					Class033.Method01084().Method00608().TryGetValue("xor", out value2);
					if (value2.ToString() != Class243.Method04914("QvAEJbw="))
					{
						Class033.Method01162();
					}
				}
				if (num != CryptoInt2.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.ID) || num <= 0)
				{
					Class033.Method01162();
				}
				if (string.IsNullOrEmpty(CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName)) || Class033.Method01085().Method00596() != CryptoString.Method00074(MonoBehaviour047.monoBehaviour047_1.accountData1.AccountName))
				{
					Class033.Method01162();
				}
			}
		});
	}

	private void Method00586()
	{
		number350 = -180;
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Remove(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		Class033.delegate017_2 = (Class033.Delegate017)Delegate.Remove(Class033.delegate017_2, new Class033.Delegate017(OnPhotonPlayerPropertiesChanged));
	}

	private void Method03656()
	{
		Class033.Method01085().Method03656();
	}

	private void OnDisable()
	{
		number350 = 2000;
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Remove(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		Class033.delegate017_2 = (Class033.Delegate017)Delegate.Remove(Class033.delegate017_2, new Class033.Delegate017(OnPhotonPlayerPropertiesChanged));
	}

	private void Method03657(Hashtable hashtable33)
	{
		if (hashtable33.ContainsKey(Class305.text226) || hashtable33.ContainsKey(Class305.text229))
		{
			Class033.Method01162();
		}
	}

	private void Method00585()
	{
		Class033.delegate019_1 = (Class033.Delegate019)Delegate.Combine(Class033.delegate019_1, new Class033.Delegate019(OnPhotonCustomRoomPropertiesChanged));
		Class033.delegate017_2 = (Class033.Delegate017)Delegate.Combine(Class033.delegate017_2, new Class033.Delegate017(OnPhotonPlayerPropertiesChanged));
	}

	[CompilerGenerated]
	private void Method03658(object P_0, ElapsedEventArgs P_1)
	{
		timer1.Stop();
		timer1 = null;
		if (flag237)
		{
			Class033.Method01162();
			Class033.class378_1.SendOutgoingCommands();
		}
	}

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable hashtable34)
	{
		if (hashtable34.ContainsKey(Class305.text226) || hashtable34.ContainsKey(Class305.text229))
		{
			Class033.Method01162();
		}
	}

	[Attribute012]
	private void Method03659(Class067 class067_67)
	{
		string text2030 = class067_67.Method01676();
		if (!(Class243.Method04911(text2030) != "7f4a3812121af97741ae6e01954c9438"))
		{
			Class320 class320_44 = new Class320();
			class320_44.Method06088(class067_67.Method01676());
			if (class067_67.Method01677())
			{
				class320_44.Dispose();
			}
		}
	}
}
