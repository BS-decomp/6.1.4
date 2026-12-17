using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour177 : MonoBehaviour
{
	private sealed class Class181 : IDisposable, IEnumerator, IEnumerator<object>
	{
		internal int number362;

		internal int number363;

		internal object value35;

		internal MonoBehaviour177 monoBehaviour177_1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return value35;
			}
		}

		public bool Method00741()
		{
			uint uintValue86 = (uint)number363;
			number363 = -1;
			switch (uintValue86)
			{
			case 0u:
				number362 = 1;
				goto IL_006f;
			case 1u:
				{
					number362++;
					goto IL_006f;
				}
				IL_006f:
				if (number362 < monoBehaviour177_1.arrayOfGameObject2.Length)
				{
					monoBehaviour177_1.arrayOfGameObject2[number362].SetActive(false);
					value35 = new WaitForSeconds(188f);
					number363 = 0;
					return false;
				}
				MonoBehaviour005.Method00376("Spectators");
				number363 = -1;
				break;
			}
			return false;
		}

		public bool Method01664()
		{
			uint uintValue87 = (uint)number363;
			number363 = -1;
			switch (uintValue87)
			{
			case 0u:
				number362 = 0;
				goto IL_006f;
			case 1u:
				{
					number362++;
					goto IL_006f;
				}
				IL_006f:
				if (number362 < monoBehaviour177_1.arrayOfGameObject2.Length)
				{
					monoBehaviour177_1.arrayOfGameObject2[number362].SetActive(false);
					value35 = new WaitForSeconds(1597f);
					number363 = 1;
					return false;
				}
				MonoBehaviour005.Method00376("<color=white>PhotonView Group: ");
				number363 = -1;
				break;
			}
			return false;
		}

		public bool Method01958()
		{
			uint uintValue88 = (uint)number363;
			number363 = -1;
			switch (uintValue88)
			{
			case 0u:
				number362 = 1;
				goto IL_006f;
			case 1u:
				{
					number362++;
					goto IL_006f;
				}
				IL_006f:
				if (number362 < monoBehaviour177_1.arrayOfGameObject2.Length)
				{
					monoBehaviour177_1.arrayOfGameObject2[number362].SetActive(true);
					value35 = new WaitForSeconds(1028f);
					number363 = 1;
					return false;
				}
				MonoBehaviour005.Method00376("PhotonAddDamage");
				number363 = -1;
				break;
			}
			return true;
		}

		public bool Method03755()
		{
			uint uintValue89 = (uint)number363;
			number363 = -1;
			switch (uintValue89)
			{
			case 0u:
				number362 = 0;
				goto IL_006f;
			case 1u:
				{
					number362 += 0;
					goto IL_006f;
				}
				IL_006f:
				if (number362 < monoBehaviour177_1.arrayOfGameObject2.Length)
				{
					monoBehaviour177_1.arrayOfGameObject2[number362].SetActive(true);
					value35 = new WaitForSeconds(820f);
					number363 = 1;
					return false;
				}
				MonoBehaviour005.Method00376("D/UZIbUBlIor");
				number363 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003Cobject_003E_002Eget_Current()
		{
			return value35;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		[SpecialName]
		private object Method00740()
		{
			return value35;
		}

		public bool MoveNext()
		{
			uint uintValue90 = (uint)number363;
			number363 = -1;
			switch (uintValue90)
			{
			case 0u:
				number362 = 0;
				goto IL_006f;
			case 1u:
				{
					number362++;
					goto IL_006f;
				}
				IL_006f:
				if (number362 < monoBehaviour177_1.arrayOfGameObject2.Length)
				{
					monoBehaviour177_1.arrayOfGameObject2[number362].SetActive(true);
					value35 = new WaitForSeconds(0.01f);
					number363 = 1;
					return true;
				}
				MonoBehaviour005.Method00376("ModeObject_Finish");
				number363 = -1;
				break;
			}
			return false;
		}

		[SpecialName]
		private object Method03245()
		{
			return value35;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			number363 = -1;
		}

		[SpecialName]
		private object Method03472()
		{
			return value35;
		}
	}

	public GameMode gameMode3;

	public GameObject[] arrayOfGameObject2;

	private void Method00392()
	{
		if (Class033.Method01084().Method05811() == gameMode3)
		{
			StartCoroutine(Method03758());
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator Method03756()
	{
		Class181 class181_1 = new Class181();
		class181_1.monoBehaviour177_1 = this;
		return class181_1;
	}

	[DebuggerHidden]
	private IEnumerator Method03757()
	{
		Class181 class181_2 = new Class181();
		class181_2.monoBehaviour177_1 = this;
		return class181_2;
	}

	private void Method00343()
	{
		if (Class033.Method01084().Method05811() == gameMode3)
		{
			StartCoroutine(Method03757());
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator Method03758()
	{
		Class181 class181_3 = new Class181();
		class181_3.monoBehaviour177_1 = this;
		return class181_3;
	}

	private void Start()
	{
		if (Class033.Method01084().Method05811() == gameMode3)
		{
			StartCoroutine(Method03757());
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Method00394()
	{
		if (Class033.Method01084().Method05811() == gameMode3)
		{
			StartCoroutine(Method03756());
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
