using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Play Sound")]
public class MonoBehaviour090 : MonoBehaviour
{
	[Attribute007]
	public enum Enum020
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		Custom = 5,
		OnEnable = 6,
		OnDisable = 7
	}

	public AudioClip audioClip1;

	public Enum020 enum020_1;

	[Range(0f, 1f)]
	public float number228 = 1f;

	[Range(0f, 2f)]
	public float number229 = 1f;

	private bool flag154;

	private bool FlagProp53
	{
		get
		{
			return Method02361();
		}
	}

	private void Method02358(bool flag804)
	{
		if (Method02361() && (!flag804 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag804);
		}
	}

	public void Method01657()
	{
		Class147.Method03056(audioClip1, number228, number229);
	}

	public void Method01656()
	{
		Class147.Method03056(audioClip1, number228, number229);
	}

	public void Method02005()
	{
		Class147.Method03056(audioClip1, number228, number229);
	}

	private void Method00728()
	{
		if (Method02361() && enum020_1 == Enum020.OnClick)
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	[SpecialName]
	private bool Method02359()
	{
		if (!base.enabled)
		{
			return true;
		}
		MonoBehaviour176 component = GetComponent<MonoBehaviour176>();
		return !(component == null) && component.Method03739();
	}

	private void Method00716()
	{
		if (enum020_1 == Enum020.OnMouseOut)
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	private void Method02360(bool flag805)
	{
		if (Method02361() && (!flag805 || MonoBehaviour319.Method05733() == MonoBehaviour319.Enum078.Controller))
		{
			Method02362(flag805);
		}
	}

	private bool Method02361()
	{
		if (!base.enabled)
		{
			return false;
		}
		MonoBehaviour176 component = GetComponent<MonoBehaviour176>();
		return component == null || component.Method03739();
	}

	private void Method02362(bool flag806)
	{
		if (enum020_1 == Enum020.OnMouseOver)
		{
			if (flag154 == flag806)
			{
				return;
			}
			flag154 = flag806;
		}
		if (Method02361() && ((flag806 && enum020_1 == Enum020.OnMouseOver) || (!flag806 && enum020_1 == Enum020.OnMouseOut)))
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	private void Method00675(bool flag807)
	{
		if (enum020_1 == Enum020.OnPress)
		{
			if (flag154 == flag807)
			{
				return;
			}
			flag154 = flag807;
		}
		if (Method02361() && ((flag807 && enum020_1 == Enum020.OnPress) || (!flag807 && enum020_1 == Enum020.OnRelease)))
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	private void OnEnable()
	{
		if (enum020_1 == Enum020.OnEnable)
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	public void Method02363()
	{
		Class147.Method03056(audioClip1, number228, number229);
	}

	private void Method02364(bool flag808)
	{
		if (enum020_1 == Enum020.OnPress)
		{
			if (flag154 == flag808)
			{
				return;
			}
			flag154 = flag808;
		}
		if (Method02361() && ((flag808 && enum020_1 == Enum020.OnMouseOut) || (!flag808 && enum020_1 == Enum020.OnClick)))
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}

	private void OnDisable()
	{
		if (enum020_1 == Enum020.OnDisable)
		{
			Class147.Method03056(audioClip1, number228, number229);
		}
	}
}
