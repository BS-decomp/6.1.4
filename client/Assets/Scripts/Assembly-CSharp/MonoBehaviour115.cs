using UnityEngine;

public class MonoBehaviour115 : MonoBehaviour
{
	public enum Enum027
	{
		Null = 0,
		Next = 1,
		Finish = 2,
		FallPlayer = 3
	}

	public Enum027 enum027_1;

	private void Method00739(Collider collider56)
	{
		if (collider56.CompareTag("Language"))
		{
			switch (enum027_1)
			{
			case Enum027.Null:
				MonoBehaviour005.Method00376("f");
				break;
			case Enum027.Next:
				MonoBehaviour005.Method00376("OnDefaultButton");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("setReportNativeCrashesEnabled");
				break;
			}
		}
	}

	private void Method00393(Collider collider57)
	{
		if (collider57.CompareTag("Adding player twice: "))
		{
			switch (enum027_1)
			{
			case Enum027.Null:
				MonoBehaviour005.Method00376("ChunkBlock");
				break;
			case Enum027.Next:
				MonoBehaviour005.Method00376("c# exception:");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("Password");
				break;
			}
		}
	}

	private void OnTriggerEnter(Collider collider58)
	{
		if (collider58.CompareTag("Player"))
		{
			switch (enum027_1)
			{
			case Enum027.Next:
				MonoBehaviour005.Method00376("SwitchNext");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("WonPlayer");
				break;
			case Enum027.FallPlayer:
				MonoBehaviour005.Method00376("FallPlayer");
				break;
			}
		}
	}

	private void Method00391(Collider collider59)
	{
		if (collider59.CompareTag("Session error"))
		{
			switch (enum027_1)
			{
			case Enum027.Null:
				MonoBehaviour005.Method00376("Call to Appodeal.setSegmentFilter on not supported platform");
				break;
			case Enum027.Next:
				MonoBehaviour005.Method00376(", ");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("OnCreatePlayer");
				break;
			}
		}
	}

	private void Method00935(Collider collider60)
	{
		if (collider60.CompareTag("I'm obscured string"))
		{
			switch (enum027_1)
			{
			case Enum027.Null:
				MonoBehaviour005.Method00376("isPartOfStaticBatch");
				break;
			case Enum027.Next:
				MonoBehaviour005.Method00376("Error: (");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("Legs");
				break;
			}
		}
	}

	private void Method00738(Collider collider61)
	{
		if (collider61.CompareTag("' has no such field: '"))
		{
			switch (enum027_1)
			{
			case Enum027.Next:
				MonoBehaviour005.Method00376("invalid arguments to UnityEngine.MonoBehaviour.IsInvoking!");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("DeadPlayer");
				break;
			case Enum027.FallPlayer:
				MonoBehaviour005.Method00376("unpack fail for UnityEngine.Ray");
				break;
			}
		}
	}

	private void Method00390(Collider collider62)
	{
		if (collider62.CompareTag("HaRMZeBS0N8="))
		{
			switch (enum027_1)
			{
			case Enum027.Next:
				MonoBehaviour005.Method00376("LuaNewIndexs");
				break;
			case Enum027.Finish:
				MonoBehaviour005.Method00376("X+MTNv8BkJomK55+");
				break;
			case Enum027.FallPlayer:
				MonoBehaviour005.Method00376("Scr");
				break;
			}
		}
	}
}
