using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class Class296 : Interface016
{
	private YandexAppMetricaConfig? yandexAppMetricaConfig1;

	private Delegate044 delegate044_1;

	public YandexAppMetricaConfig? YandexAppMetricaConfigProp1
	{
		get
		{
			return Method05650();
		}
	}

	public abstract bool FlagProp98 { get; set; }

	public abstract string TextProp43 { get; }

	public abstract int NumberProp67 { get; }

	public event Delegate044 Event011
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			Method05648(value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			Method05649(value);
		}
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method05648(Delegate044 delegate044_2)
	{
		this.delegate044_1 = (Delegate044)Delegate.Combine(this.delegate044_1, delegate044_2);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void Method05649(Delegate044 delegate044_3)
	{
		this.delegate044_1 = (Delegate044)Delegate.Remove(this.delegate044_1, delegate044_3);
	}

	public YandexAppMetricaConfig? Method05650()
	{
		return yandexAppMetricaConfig1;
	}

	public virtual void Method04241(string text1489)
	{
		Method05651(new YandexAppMetricaConfig(text1489));
	}

	public virtual void Method04242(YandexAppMetricaConfig yandexAppMetricaConfig8)
	{
		Method05651(yandexAppMetricaConfig8);
	}

	private void Method05651(YandexAppMetricaConfig yandexAppMetricaConfig9)
	{
		yandexAppMetricaConfig1 = yandexAppMetricaConfig9;
		Delegate044 delegate044_6 = this.delegate044_1;
		if (delegate044_6 != null)
		{
			delegate044_6(yandexAppMetricaConfig9);
		}
	}

	public abstract void Method04257();

	public abstract void Method04251();

	public abstract void Method04259(string text1490);

	public abstract void Method04259(string text1491, Dictionary<string, object> dictionary161);

	public abstract void Method04259(string text1494, string text1492, string text1493);

	public abstract void Method04243(string text1495, string text1496);

	public abstract void Method04246(bool flag1187);

	public abstract void Method04254(YandexAppMetricaConfig.Coordinates coordinates3);

	public abstract void Method04247(uint uintValue30);

	public abstract void Method04261(bool flag1188);

	public abstract void Method04239(string text1497);

	public abstract void Method04249();

	public abstract void Method04258(string text1498, string text1499);

	public abstract bool Method04255();

	public abstract void Method04244(bool flag1189);

	public abstract string Method04262();

	public abstract int Method04256();
}
