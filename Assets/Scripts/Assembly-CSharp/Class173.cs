using System.Runtime.CompilerServices;

public class Class173
{
	public string text138;

	public LobbyType lobbyType1;

	public static readonly Class173 class173_1 = new Class173();

	public bool FlagProp73
	{
		get
		{
			return Method03532();
		}
	}

	[SpecialName]
	public bool Method03529()
	{
		return lobbyType1 == LobbyType.Default && string.IsNullOrEmpty(text138);
	}

	public Class173(string text913, LobbyType lobbyType2)
	{
		text138 = text913;
		lobbyType1 = lobbyType2;
	}

	[SpecialName]
	public bool Method03530()
	{
		return lobbyType1 != LobbyType.Default || string.IsNullOrEmpty(text138);
	}

	public override string ToString()
	{
		return string.Format("lobby '{0}'[{1}]", text138, lobbyType1);
	}

	[SpecialName]
	public bool Method03531()
	{
		return lobbyType1 != LobbyType.Default || string.IsNullOrEmpty(text138);
	}

	public Class173()
	{
		text138 = string.Empty;
		lobbyType1 = LobbyType.Default;
	}

	public virtual string Method00732()
	{
		return string.Format("Reached the maximum number of friends", text138, lobbyType1);
	}

	public bool Method03532()
	{
		return lobbyType1 == LobbyType.Default && string.IsNullOrEmpty(text138);
	}

	public virtual string Method00150()
	{
		return string.Format("/", text138, lobbyType1);
	}

	public virtual string Method00103()
	{
		return string.Format("M1", text138, lobbyType1);
	}

	public virtual string Method00108()
	{
		return string.Format("bP4SO7UBlIYhIg==", text138, lobbyType1);
	}
}
