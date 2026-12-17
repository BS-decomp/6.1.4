using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MonoBehaviour270 : MonoBehaviour
{
	public bool flag393;

	protected Class083 class083_1;

	[NonSerialized]
	protected vp_State vp_State1;

	protected bool flag394;

	protected Transform transform97;

	protected Transform transform98;

	protected Transform transform99;

	protected AudioSource audioSource9;

	protected Collider collider12;

	public List<vp_State> listOfvp_State2 = new List<vp_State>();

	public List<MonoBehaviour270> listOfMonoBehaviour270_1 = new List<MonoBehaviour270>();

	public List<MonoBehaviour270> listOfMonoBehaviour270_2 = new List<MonoBehaviour270>();

	public List<MonoBehaviour270> listOfMonoBehaviour270_3 = new List<MonoBehaviour270>();

	public List<Renderer> listOfRenderer1 = new List<Renderer>();

	public List<AudioSource> listOfAudioSource1 = new List<AudioSource>();

	protected int number563;

	public Class083 Class083Prop1
	{
		get
		{
			return Method05090();
		}
	}

	public vp_State vp_StateProp1
	{
		get
		{
			return Method05074();
		}
	}

	public float NumberProp77
	{
		get
		{
			return Method05094();
		}
	}

	public float NumberProp78
	{
		get
		{
			return Method05071();
		}
	}

	public Transform TransformProp19
	{
		get
		{
			return Method05069();
		}
	}

	public Transform TransformProp20
	{
		get
		{
			return Method05092();
		}
	}

	public Transform TransformProp21
	{
		get
		{
			return Method05087();
		}
	}

	public AudioSource AudioSourceProp2
	{
		get
		{
			return Method05072();
		}
	}

	public Collider ColliderProp2
	{
		get
		{
			return Method05076();
		}
	}

	public bool FlagProp109
	{
		get
		{
			return Method05086();
		}
		set
		{
			Method05073(value);
		}
	}

	public Transform Method05069()
	{
		if (transform97 == null)
		{
			transform97 = base.transform;
		}
		return transform97;
	}

	public void Method05070()
	{
		if (this == null)
		{
			return;
		}
		if (Class221.Method03089(base.gameObject))
		{
			foreach (AudioSource item in listOfAudioSource1)
			{
				if (item.isPlaying && !item.loop)
				{
					Method05073(false);
					number563 = TimerManager.In(766f, () =>
					{
						Method05096();
					});
					return;
				}
			}
		}
		Method03086();
	}

	public float Method05071()
	{
		return Time.smoothDeltaTime * MonoBehaviour403.float60;
	}

	public AudioSource Method05072()
	{
		if (audioSource9 == null)
		{
			audioSource9 = (AudioSource)base.GetComponent<AudioSource>();
		}
		return audioSource9;
	}

	public void Method05073(bool flag1117)
	{
		foreach (Renderer item in listOfRenderer1)
		{
			if (!(item == null))
			{
				item.enabled = flag1117;
			}
		}
	}

	public vp_State Method05074()
	{
		return vp_State1;
	}

	[SpecialName]
	public Class083 Method05075()
	{
		return class083_1;
	}

	public Class228 Method00699(TextAsset textAsset11)
	{
		Class228 result = Class228.Method04624(this, textAsset11);
		Method05089();
		Method01258();
		return result;
	}

	public void Method01864(string text1353, bool flag1118 = true, bool flag1120 = false, bool flag1119 = false)
	{
		class083_1.Method01864(text1353, flag1118);
		if (!flag1120)
		{
			return;
		}
		foreach (MonoBehaviour270 item in listOfMonoBehaviour270_1)
		{
			if (flag1119 || (Class221.Method03089(item.gameObject) && item.enabled))
			{
				item.Method01864(text1353, flag1118, true, flag1119);
			}
		}
	}

	public Collider Method05076()
	{
		if (collider12 == null)
		{
			collider12 = (Collider)base.GetComponent<Collider>();
		}
		return collider12;
	}

	public void Method05077()
	{
		listOfAudioSource1.Clear();
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>(false);
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			AudioSource item = componentsInChildren[i];
			listOfAudioSource1.Add(item);
		}
	}

	public void Method05078()
	{
		listOfMonoBehaviour270_1.Clear();
		MonoBehaviour270[] componentsInChildren = GetComponentsInChildren<MonoBehaviour270>(true);
		foreach (MonoBehaviour270 monoBehaviour270_3 in componentsInChildren)
		{
			if (monoBehaviour270_3.transform.parent == base.transform)
			{
				listOfMonoBehaviour270_1.Add(monoBehaviour270_3);
			}
		}
	}

	public virtual void Method03085()
	{
		TimerManager.Cancel(number563);
		Class221.Method03085(base.gameObject);
	}

	public Class228 Method02648(TextAsset textAsset12)
	{
		Class228 result = Class228.Method04624(this, textAsset12);
		Method05089();
		Method01258();
		return result;
	}

	[SpecialName]
	public vp_State Method05079()
	{
		return vp_State1;
	}

	public void Method05080(Class228 class228_6)
	{
		Class228.Method04615(this, class228_6);
		Method05089();
		Method01258();
	}

	public void Method05081()
	{
		listOfAudioSource1.Clear();
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>(true);
		foreach (AudioSource item in componentsInChildren)
		{
			listOfAudioSource1.Add(item);
		}
	}

	protected virtual void OnEnable()
	{
	}

	public void Method05082()
	{
		listOfRenderer1.Clear();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(false);
		foreach (Renderer item in componentsInChildren)
		{
			listOfRenderer1.Add(item);
		}
	}

	[CompilerGenerated]
	private void Method05083()
	{
		Method05096();
	}

	public void Method05084()
	{
		listOfRenderer1.Clear();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer item in componentsInChildren)
		{
			listOfRenderer1.Add(item);
		}
	}

	public void Method05085(bool flag1121 = true)
	{
		if (flag1121)
		{
			Method03085();
			{
				foreach (MonoBehaviour270 item in listOfMonoBehaviour270_2)
				{
					item.Method03085();
				}
				return;
			}
		}
		Method05096();
		foreach (MonoBehaviour270 item2 in listOfMonoBehaviour270_2)
		{
			item2.Method05096();
		}
	}

	protected virtual void LateUpdate()
	{
	}

	public bool Method05086()
	{
		return listOfRenderer1.Count > 0 && listOfRenderer1[0].enabled;
	}

	protected virtual void Method00385()
	{
	}

	protected virtual void Start()
	{
		Method05097();
	}

	public Transform Method05087()
	{
		if (transform99 == null)
		{
			transform99 = base.transform.root;
		}
		return transform99;
	}

	public void Method05088()
	{
		listOfMonoBehaviour270_3.Clear();
		MonoBehaviour270[] componentsInChildren = base.transform.root.GetComponentsInChildren<MonoBehaviour270>(true);
		foreach (MonoBehaviour270 monoBehaviour270_4 in componentsInChildren)
		{
			if (monoBehaviour270_4 != this)
			{
				listOfMonoBehaviour270_3.Add(monoBehaviour270_4);
			}
		}
	}

	public virtual void Method03086()
	{
		Class221.Method03085(base.gameObject, false);
	}

	public void Method05089()
	{
		vp_State vp_State2 = null;
		if (listOfvp_State2.Count == 0)
		{
			vp_State2 = new vp_State(GetType().Name, "Default");
			listOfvp_State2.Add(vp_State2);
		}
		else
		{
			for (int num = listOfvp_State2.Count - 1; num > -1; num--)
			{
				if (listOfvp_State2[num].Name == "Default")
				{
					vp_State2 = listOfvp_State2[num];
					listOfvp_State2.Remove(vp_State2);
					listOfvp_State2.Add(vp_State2);
				}
			}
			if (vp_State2 == null)
			{
				vp_State2 = new vp_State(GetType().Name, "Default");
				listOfvp_State2.Add(vp_State2);
			}
		}
		if (vp_State2.Preset == null || vp_State2.Preset.Method04625() == null)
		{
			vp_State2.Preset = new Class228();
		}
		if (vp_State2.TextAsset == null)
		{
			vp_State2.Preset.Method04610(this);
		}
		vp_State2.Enabled = true;
		vp_State1 = vp_State2;
	}

	public virtual void Method01258()
	{
	}

	public Class083 Method05090()
	{
		return class083_1;
	}

	public Class228 Method00699(string text1354)
	{
		Class228 result = Class228.Method04628(this, text1354);
		Method05089();
		Method01258();
		return result;
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void Update()
	{
		if (!flag394)
		{
			Method00385();
			flag394 = true;
		}
	}

	public void Method05091()
	{
		listOfMonoBehaviour270_2.Clear();
		MonoBehaviour270[] components = GetComponents<MonoBehaviour270>();
		foreach (MonoBehaviour270 monoBehaviour270_5 in components)
		{
			if (monoBehaviour270_5 != this)
			{
				listOfMonoBehaviour270_2.Add(monoBehaviour270_5);
			}
		}
	}

	public Transform Method05092()
	{
		if (transform98 == null)
		{
			transform98 = base.transform.parent;
		}
		return transform98;
	}

	[SpecialName]
	public AudioSource Method05093()
	{
		if (audioSource9 == null)
		{
			audioSource9 = (AudioSource)base.GetComponent<AudioSource>();
		}
		return audioSource9;
	}

	public float Method05094()
	{
		return Time.deltaTime * MonoBehaviour403.float60;
	}

	protected virtual void Awake()
	{
		Method05078();
		Method05091();
		Method05088();
		Method05084();
		Method05081();
		class083_1 = new Class083(this, listOfvp_State2);
		Method05090().Method01864("Default", base.enabled);
	}

	protected virtual void FixedUpdate()
	{
	}

	public bool Method05095(string text1355)
	{
		return class083_1.Method01868(text1355);
	}

	public void Method05096()
	{
		if (this == null)
		{
			return;
		}
		if (Class221.Method03089(base.gameObject))
		{
			foreach (AudioSource item in listOfAudioSource1)
			{
				if (item.isPlaying && !item.loop)
				{
					Method05073(false);
					number563 = TimerManager.In(0.1f, () =>
					{
						Method05096();
					});
					return;
				}
			}
		}
		Method03086();
	}

	public void Method05097()
	{
		class083_1.Method01714();
		Method01258();
	}
}
