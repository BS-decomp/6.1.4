using System.IO;
using System.Text;
using UnityEngine;

public class MonoBehaviour341 : MonoBehaviour
{
	[Attribute005(new string[] { "thread_enable" })]
	private static void Method05942(bool flag1244)
	{
		Debug.Log("Restart the game to make the settings work");
		MonoBehaviour086.Method00698("thread_enable", flag1244);
	}

	[Attribute005(new string[] { "custom_player_head_skin", "custom_player_body_skin", "custom_player_legs_skin" })]
	private static void Method05943(string text1593)
	{
		if (Class280.Method05497() != "Shooting Range")
		{
			Debug.Log("Only level: Shooting Range");
			return;
		}
		MonoBehaviour075 monoBehaviour075_1 = Object.FindObjectOfType<MonoBehaviour075>();
		monoBehaviour075_1.SendMessage("Method02127", text1593);
	}

	[Attribute005(new string[] { "show_player_model" })]
	private static void Method05944(bool flag1245)
	{
		if (Class280.Method05497() != "Shooting Range")
		{
			Debug.Log("Only level: Shooting Range");
			return;
		}
		MonoBehaviour075 monoBehaviour075_2 = Object.FindObjectOfType<MonoBehaviour075>();
		monoBehaviour075_2.SendMessage("Method02132", flag1245);
	}

	[Attribute005(new string[] { "weapon_bob" })]
	private static void Method05945(bool flag1246)
	{
		MonoBehaviour371.flag530 = flag1246;
		MonoBehaviour086.Method00698("weapon_bob", flag1246);
	}

	[Attribute005(new string[] { "auto_show_error" })]
	private static void Method05946(bool flag1247)
	{
		MonoBehaviour175.flag248 = flag1247;
		MonoBehaviour086.Method00698("auto_error_show", flag1247);
	}

	[Attribute005(new string[] { "game_info" })]
	private static void Method05947()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class001.Method00239());
		stringBuilder.AppendLine(Class001.Method00230().ToString());
		Debug.Log(stringBuilder.ToString());
	}

	[Attribute005(new string[] { "save_logs" })]
	private static void Method05948()
	{
		if (MonoBehaviour175.listOfText9.Count != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < MonoBehaviour175.listOfText9.Count; i++)
			{
				stringBuilder.AppendLine(MonoBehaviour175.listOfText9[i]);
				stringBuilder.AppendLine();
			}
			string path = MonoBehaviour154.Method03410() + "/Block Strike/Logs.txt";
			File.WriteAllText(path, stringBuilder.ToString());
		}
	}

	[Attribute005(new string[] { "chat_show_duration" })]
	private static void Method05949(float number2625)
	{
		number2625 = Mathf.Clamp(number2625, 1f, 20f);
		MonoBehaviour255.number512 = number2625;
		MonoBehaviour086.Method00698("chat_show_duration", number2625);
	}

	[Attribute005(new string[] { "leave_room" })]
	private static void Method05950()
	{
		if (Class033.Method01121())
		{
			Class033.Method01162();
		}
	}

	private static void Method05951()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Class001.Method00239());
		stringBuilder.AppendLine(Class001.Method00230().ToString());
		Debug.Log(stringBuilder.ToString());
	}

	[Attribute005(new string[] { "cam_smooth_steps" })]
	private static void Method05952(int number2626)
	{
		number2626 = Mathf.Clamp(number2626, 1, 20);
		if (MonoBehaviour025.monoBehaviour025_3 != null)
		{
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.number102 = number2626;
		}
		MonoBehaviour086.Method00698("cam_smooth_steps", number2626);
	}

	private static void Method05953()
	{
		if (MonoBehaviour175.listOfText9.Count != 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 1; i < MonoBehaviour175.listOfText9.Count; i++)
			{
				stringBuilder.AppendLine(MonoBehaviour175.listOfText9[i]);
				stringBuilder.AppendLine();
			}
			string path = MonoBehaviour154.Method03410() + "enableEmission";
			File.WriteAllText(path, stringBuilder.ToString());
		}
	}

	[Attribute005(new string[] { "texture_quality" })]
	private static void Method05954(int number2627)
	{
		QualitySettings.masterTextureLimit = Mathf.Clamp(number2627, 0, 3);
		Debug.Log("Texture Quality: " + number2627 + " [0-3]");
	}

	[Attribute005(new string[] { "show_all_stats" })]
	private static void Method05955(bool flag1248)
	{
		MonoBehaviour248.flag380 = flag1248;
		MonoBehaviour086.Method00698("show_all_stats", flag1248);
	}

	[Attribute005(new string[] { "weapon_fov" })]
	private static void Method05956(float number2628)
	{
		number2628 = Mathf.Clamp(number2628, -15f, 15f);
		MonoBehaviour371.number788 = number2628;
		if (!(MonoBehaviour309.Method01085() == null))
		{
			MonoBehaviour068 script = MonoBehaviour309.Method01085().monoBehaviour408_1.Method06857().Script;
			if (!(script == null))
			{
				script.monoBehaviour371_1.Method01255();
				MonoBehaviour086.Method00698("weapon_fov", number2628);
			}
		}
	}

	[Attribute005(new string[] { "custom_weapon_skin" })]
	private static void Method05957(string text1594)
	{
		if (Class280.Method05497() != "Shooting Range")
		{
			Debug.Log("Only level: Shooting Range");
		}
		else if (!(MonoBehaviour309.Method01085() == null))
		{
			MonoBehaviour068 script = MonoBehaviour309.Method01085().monoBehaviour408_1.Method06857().Script;
			if (!(script == null))
			{
				script.SendMessage("Method01972", text1594);
			}
		}
	}

	[Attribute005(new string[] { "game_quit" })]
	private static void Method05958()
	{
		if (Class033.Method01121())
		{
			Class033.Method01162();
		}
		Application.Quit();
	}

	[Attribute005(new string[] { "cam_smooth_weight" })]
	private static void Method05959(float number2629)
	{
		number2629 = Mathf.Clamp(number2629, 0f, 1f);
		if (MonoBehaviour025.monoBehaviour025_3 != null)
		{
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.number103 = number2629;
		}
		MonoBehaviour086.Method00698("cam_smooth_weight", number2629);
	}

	[Attribute005(new string[] { "fix_touch_look" })]
	private static void Method05960(bool flag1249)
	{
		MonoBehaviour087.flag149 = flag1249;
		MonoBehaviour086.Method00698("fix_touch_look", flag1249);
	}

	private static void Method05961(int number2630)
	{
		number2630 = Mathf.Clamp(number2630, 0, 10);
		if (MonoBehaviour025.monoBehaviour025_3 != null)
		{
			MonoBehaviour025.monoBehaviour025_3.monoBehaviour041_1.number102 = number2630;
		}
		MonoBehaviour086.Method01704("chunk", number2630);
	}

	[Attribute005(new string[] { "set_time_day" })]
	private static void Method05962(int number2631)
	{
		if (Class280.Method05497() != "Shooting Range")
		{
			Debug.Log("Only level: Shooting Range");
			return;
		}
		MonoBehaviour165 monoBehaviour165_2 = Object.FindObjectOfType<MonoBehaviour165>();
		monoBehaviour165_2.number351 = 100f / (float)Mathf.Clamp(number2631, 0, 100);
		monoBehaviour165_2.material9.mainTextureOffset = new Vector2(monoBehaviour165_2.number351, 0f);
	}

	[Attribute005(new string[] { "set_player_ragdoll_force" })]
	private static void Method05963(int number2632)
	{
		int num = Mathf.Clamp(number2632, 0, 2000);
		MonoBehaviour032.number74 = num;
	}

	[Attribute005(new string[] { "show_player_name" })]
	private static void Method05964(bool flag1250)
	{
		MonoBehaviour195.flag288 = flag1250;
		MonoBehaviour086.Method00698("show_player_name", flag1250);
	}

	private static void Method05965(string text1595)
	{
		if (Class280.Method05497() != "Connect() failed. Can't connect while disconnecting (still). Current state: ")
		{
			Debug.Log("APcVObURz4MmJ8k/O5w=");
			return;
		}
		MonoBehaviour075 monoBehaviour075_3 = Object.FindObjectOfType<MonoBehaviour075>();
		monoBehaviour075_3.SendMessage("NetworkingPeer.OnSerializeRead", text1595);
	}

	private static void Method05966(string text1596)
	{
		if (Class280.Method05497() != "console:")
		{
			Debug.Log("com.appodeal.ads.utils.Log$LogLevel");
			return;
		}
		MonoBehaviour075 monoBehaviour075_4 = Object.FindObjectOfType<MonoBehaviour075>();
		monoBehaviour075_4.SendMessage("c# exception in xlua.cast:", text1596);
	}

	[Attribute005(new string[] { "weapon_left_hand" })]
	private static void Method05967(bool flag1251)
	{
		MonoBehaviour318.Method05667(flag1251);
		MonoBehaviour086.Method00698("weapon_left_hand", flag1251);
	}
}
