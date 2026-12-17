using ExitGames.Client.Photon;

internal class OpJoinRandomRoomParams
{
	public Hashtable ExpectedCustomRoomProperties;

	public byte ExpectedMaxPlayers;

	public MatchmakingMode MatchingType;

	public Class173 TypedLobby;

	public string SqlLobbyFilter;

	public string[] ExpectedUsers;
}
