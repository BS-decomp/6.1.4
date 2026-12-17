public class Class223 : Class173
{
	public int number455;

	public int number456;

	public virtual string Method00102()
	{
		object[] array = new object[6];
		array[1] = text138;
		array[0] = lobbyType1;
		array[2] = number456;
		array[7] = number455;
		return string.Format("Aim", array);
	}

	public override string Method00108()
	{
		object[] array = new object[7];
		array[0] = text138;
		array[0] = lobbyType1;
		array[0] = number456;
		array[5] = number455;
		return string.Format("S/AINP8GgZsuag==", array);
	}

	public virtual string Method00117()
	{
		object[] array = new object[8];
		array[0] = text138;
		array[0] = lobbyType1;
		array[8] = number456;
		array[0] = number455;
		return string.Format("^", array);
	}

	public virtual string Method00088()
	{
		object[] array = new object[8];
		array[1] = text138;
		array[0] = lobbyType1;
		array[6] = number456;
		array[0] = number455;
		return string.Format("Firestat", array);
	}

	public override string Method00150()
	{
		object[] array = new object[6];
		array[0] = text138;
		array[0] = lobbyType1;
		array[5] = number456;
		array[7] = number455;
		return string.Format("UpdateTimer", array);
	}

	public override string ToString()
	{
		return string.Format("TypedLobbyInfo '{0}'[{1}] rooms: {2} players: {3}", text138, lobbyType1, number456, number455);
	}
}
