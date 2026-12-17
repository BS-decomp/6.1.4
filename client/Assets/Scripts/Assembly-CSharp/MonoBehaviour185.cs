using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using UnityEngine;

public class MonoBehaviour185 : MonoBehaviour
{
	public Rect rect9 = new Rect(0f, 100f, 120f, 100f);

	public int number380 = 101;

	public bool flag276 = true;

	private PhotonPeer photonPeer1;

	public PhotonPeer PhotonPeerProp1
	{
		get
		{
			return Method03887();
		}
		set
		{
			Method03883(value);
		}
	}

	private void Method03881(int number1965)
	{
		GUILayout.Label(string.Format("Rtt:{0,4} +/-{1,3}", Method03887().RoundTripTime, Method03887().RoundTripTimeVariance));
		bool isSimulationEnabled = Method03887().IsSimulationEnabled;
		bool flag = GUILayout.Toggle(isSimulationEnabled, "Simulate");
		if (flag != isSimulationEnabled)
		{
			Method03887().IsSimulationEnabled = flag;
		}
		float num = Method03887().NetworkSimulationSettings.IncomingLag;
		GUILayout.Label("Lag " + num);
		num = GUILayout.HorizontalSlider(num, 0f, 500f);
		Method03887().NetworkSimulationSettings.IncomingLag = (int)num;
		Method03887().NetworkSimulationSettings.OutgoingLag = (int)num;
		float num2 = Method03887().NetworkSimulationSettings.IncomingJitter;
		GUILayout.Label("Jit " + num2);
		num2 = GUILayout.HorizontalSlider(num2, 0f, 100f);
		Method03887().NetworkSimulationSettings.IncomingJitter = (int)num2;
		Method03887().NetworkSimulationSettings.OutgoingJitter = (int)num2;
		float num3 = Method03887().NetworkSimulationSettings.IncomingLossPercentage;
		GUILayout.Label("Loss " + num3);
		num3 = GUILayout.HorizontalSlider(num3, 0f, 10f);
		Method03887().NetworkSimulationSettings.IncomingLossPercentage = (int)num3;
		Method03887().NetworkSimulationSettings.OutgoingLossPercentage = (int)num3;
		if (GUI.changed)
		{
			rect9.height = 100f;
		}
		GUI.DragWindow();
	}

	[SpecialName]
	public void Method03882(PhotonPeer photonPeer2)
	{
		photonPeer1 = photonPeer2;
	}

	public void Method03883(PhotonPeer photonPeer3)
	{
		photonPeer1 = photonPeer3;
	}

	[SpecialName]
	public void Method03884(PhotonPeer photonPeer4)
	{
		photonPeer1 = photonPeer4;
	}

	public void Method00394()
	{
		Method03884(Class033.class378_1);
	}

	[SpecialName]
	public PhotonPeer Method03885()
	{
		return photonPeer1;
	}

	[SpecialName]
	public PhotonPeer Method03886()
	{
		return photonPeer1;
	}

	public PhotonPeer Method03887()
	{
		return photonPeer1;
	}

	private void Method03888(int number1966)
	{
		GUILayout.Label("No peer to communicate with. ");
	}

	[SpecialName]
	public void Method03889(PhotonPeer photonPeer5)
	{
		photonPeer1 = photonPeer5;
	}

	public void Start()
	{
		Method03883(Class033.class378_1);
	}

	public void OnGUI()
	{
		if (flag276)
		{
			if (Method03887() == null)
			{
				rect9 = GUILayout.Window(number380, rect9, Method03888, "Netw. Sim.");
			}
			else
			{
				rect9 = GUILayout.Window(number380, rect9, Method03881, "Netw. Sim.");
			}
		}
	}
}
