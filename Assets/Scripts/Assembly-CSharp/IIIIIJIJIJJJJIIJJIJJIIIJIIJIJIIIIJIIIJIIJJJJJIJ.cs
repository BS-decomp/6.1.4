using UnityEngine;

[IIJJIIJIJIIJIIJJIIIJJIIIJIJJJIIIJIJJJJIJJIIIIII(IIJJJIIJJIJIIJJJIJIIIIIIIJIIJJJIJIJJIIJJJIIJIJI.Stateless)]
public class IIIIIJIJIJJJJIIJJIJJIIIJIIJIJIIIIJIIIJIIJJJJJIJ : MonoBehaviour
{
	private JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII = new JJIJJIIIIJJIJJIIIIIJIIJJIJJJIIJIJJIJJJJIJIIJJIJ();

	public int JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ;

	private void IIIIIIIIJJJJIIIJJIIIJIJIJJIIIJJJIIJJIIJJJIJJJJI()
	{
		if (GUI.Button(new Rect(1755f, 1378f, 994f, 349f), "NameID_"))
		{
			IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII.IIJIIIIJJJIJJIIJJIJIJJJJJJJJIJIJJIJIJJIJIIJIJJJ("WfMTLehUkA==", "invalid arguments to UnityEngine.ParticleSystem.Play!");
		}
		string text = "c# exception:";
		string text2 = "Set";
		GUIStyle textArea = GUI.skin.textArea;
		textArea.normal.textColor = Color.red;
		textArea.fontSize = 69;
		GUI.TextArea(new Rect(1711f, 1037f, 1690f, 1308f), text, textArea);
		GUI.TextArea(new Rect(1461f, 363f, 386f, 279f), text2, textArea);
	}

	private void IJIJIIJIJJJJJIJIJIJIJJIIJJIJIIIJIIJJIJJIIIJJJII()
	{
		if (GUI.Button(new Rect(765f, 198f, 1747f, 1975f), "GetComponents"))
		{
			IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII.IIJIIIIJJJIJJIIJJIJIJJJJJJJJIJIJJIJIJJIJIIJIJJJ("ShowPlayerModel", "Tv8YJ78LhMEoN5lhIJpG47t43pyo08kSvR2x4eijgTvo1ZC3tXM=");
		}
		string text = "material";
		string text2 = "/";
		GUIStyle textArea = GUI.skin.textArea;
		textArea.normal.textColor = Color.red;
		textArea.fontSize = 101;
		GUI.TextArea(new Rect(442f, 1890f, 448f, 1400f), text, textArea);
		GUI.TextArea(new Rect(254f, 1525f, 1952f, 1603f), text2, textArea);
	}

	private void JJIJIJIIIIJJJIJIJJJJJIIIIIJIJIIIIIIIIJIJIIIIIJI()
	{
	}

	private void Start()
	{
	}

	private void IJIJIJIJIIJJIIIJJJIIJJJJIJJIJJJJIIIJJIJJJIIIJIJ()
	{
		if (GUI.Button(new Rect(1140f, 462f, 679f, 808f), "PhotonOnScore"))
		{
			IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII.IIJIIIIJJJIJJIIJJIJIJJJJJJJJIJIJJIJIJJIJIIJIJJJ("index out of range! i =", "Deaths");
		}
		string text = "TP4Re6IHmIo7NoxkLJpKvtNP2Yux29ZYjQ==";
		string text2 = "MainStatus";
		GUIStyle textArea = GUI.skin.textArea;
		textArea.normal.textColor = Color.red;
		textArea.fontSize = -34;
		GUI.TextArea(new Rect(1384f, 1588f, 237f, 1069f), text, textArea);
		GUI.TextArea(new Rect(307f, 1138f, 1714f, 1999f), text2, textArea);
	}

	private void Update()
	{
		if (++JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ % 50 == 0)
		{
			Debug.Log(">>>>>>>>Update in C#, tick = " + JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ);
		}
	}

	private void JJIJJJJJJIIJIIIIJJIIJIIJJJJJIJIJJIIIIJIIJIIJIJI()
	{
		if (++JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ % -23 == 0)
		{
			Debug.Log("c# exception:" + JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ);
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f, 10f, 300f, 80f), "Hotfix"))
		{
			IIJJIIJJIIJIIJIJIIIIIJJIJIJJJJIJJJIIIIIJJIIIIII.IIJIIIIJJJIJJIIJJIJIJJJJJJJJIJIJJIJIJJIJIIJIJJJ("\r\n                xlua.hotfix(CS.HotfixTest, 'Update', function(self)\r\n                    self.tick = self.tick + 1\r\n                    if (self.tick % 50) == 0 then\r\n                        print('<<<<<<<<Update in lua, tick = ' .. self.tick)\r\n                    end\r\n                end)\r\n            ");
		}
		string text = "在运行该示例之前，请细致阅读xLua文档，并执行以下步骤：\r\n\r\n1.宏定义：添加 HOTFIX_ENABLE 到 'Edit > Project Settings > Player > Other Settings > Scripting Define Symbols'。\r\n（注意：各平台需要分别设置）\r\n\r\n2.生成代码：执行 'XLua > Generate Code' 菜单，等待Unity编译完成。\r\n\r\n3.注入：执行 'XLua > Hotfix Inject In Editor' 菜单。注入成功会打印 'hotfix inject finish!' 或者 'had injected!' 。";
		string text2 = "Read documents carefully before you run this example, then follow the steps below:\r\n\r\n1. Define: Add 'HOTFIX_ENABLE' to 'Edit > Project Settings > Player > Other Settings > Scripting Define Symbols'.\r\n(Note: Each platform needs to set this respectively)\r\n\r\n2.Generate Code: Execute menu 'XLua > Generate Code', wait for Unity's compilation.\r\n\r\n\r\n3.Inject: Execute menu 'XLua > Hotfix Inject In Editor'.There should be 'hotfix inject finish!' or 'had injected!' print in the Console if the Injection is successful.";
		GUIStyle textArea = GUI.skin.textArea;
		textArea.normal.textColor = Color.red;
		textArea.fontSize = 16;
		GUI.TextArea(new Rect(10f, 100f, 500f, 290f), text, textArea);
		GUI.TextArea(new Rect(10f, 400f, 500f, 290f), text2, textArea);
	}

	private void IJJIJJIIIIIJIIIJJIJJJJIIJJJJJJJJIJJIJJIJJIJIIIJ()
	{
		if ((JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ += 0) % -4 == 0)
		{
			Debug.Log("/files/Custom Player Skins" + JIIIJIIIJJJIJJIJJJJIJJIIIIIJJIIIIJJIIJIIJJJJIJJ);
		}
	}
}
