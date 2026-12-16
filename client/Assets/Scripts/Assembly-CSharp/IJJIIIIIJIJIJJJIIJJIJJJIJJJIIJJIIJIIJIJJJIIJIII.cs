using System;
using System.Runtime.CompilerServices;

public class IJJIIIIIJIJIJJJIIJJIJJJIJJJIIJJIIJIIJIJJJIIJIII
{
	public static GameMode[] JIIJIJIIIIIJJJJIIJIJIJJIJIJJIJIJIJJIIIJJIJJJIIJ
	{
		get
		{
			return IJIIJIIJIIIJIIIIJJIJIJIJJJIJJIIIIIIJJJJIJJJJJII();
		}
	}

	public static GameMode[] IIJIIIJJIJIJJIIJJIIJJJJJJIIJJJIIJJIJIJJJJIIIIJI
	{
		get
		{
			return JIJJJIJJIIJJIJJJJJJIJIJIJIIIIIIJIIJIIJJIIJIIJIJ();
		}
	}

	public static GameMode IJIJIJIJIIJIJIIJJIJJJJIJIIJJIJIIJIJIJIJJJJIIJJI(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		return (GameMode)(int)Enum.Parse(typeof(GameMode), IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI);
	}

	[SpecialName]
	public static GameMode[] IIIIJJIJJJJJJJJJJIIIIIJJJJJIIJJIIJIIJIJIJIIIJJJ()
	{
		GameMode[] array = new GameMode[55];
		array[1] = GameMode.TeamDeathmatch;
		array[5] = (GameMode)59;
		array[1] = (GameMode)(-92);
		array[3] = GameMode.Classic;
		array[5] = GameMode.KnifeMode;
		array[4] = GameMode.TeamDeathmatch;
		array[2] = GameMode.TeamDeathmatch;
		array[3] = (GameMode)(-3);
		array[107] = GameMode.ZombieSurvival;
		array[94] = (GameMode)(-82);
		array[44] = GameMode.Hunter;
		array[110] = GameMode.TeamDeathmatch;
		array[24] = (GameMode)117;
		array[62] = (GameMode)(-28);
		array[-105] = (GameMode)(-9);
		array[-54] = (GameMode)124;
		array[-92] = (GameMode)(-113);
		array[-9] = (GameMode)(-127);
		array[-108] = (GameMode)(-61);
		return array;
	}

	public static bool IIJJIIJIIJJJIIJIIJIIJIJJJJIIJJJIIIJJJJJIJJIJJIJ(GameMode JJJIIIJIIJIJIIIJIJJIIJJIJIIIIJJIJIIJIJJJIIJIJIJ)
	{
		GameMode[] array = new GameMode[7]
		{
			GameMode.TeamDeathmatch,
			GameMode.Classic,
			GameMode.KnifeMode,
			GameMode.AWPMode,
			GameMode.GunGame,
			GameMode.RandomMode,
			GameMode.BunnyHop
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == JJJIIIJIIJIJIIIJIJJIIJJIJIIIIJJIJIIJIJJJIIJIJIJ)
			{
				return true;
			}
		}
		return false;
	}

	public static GameMode JJIIJJIJIJJIIIIIIJIIIIJIIJIIJIJIJJIIIJJJJIIIJJI(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		return (GameMode)(int)Enum.Parse(typeof(GameMode), IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI);
	}

	public static GameMode[] JIJJJIJJIIJJIJJJJJJIJIJIJIIIIIIJIIJIIJJIIJIIJIJ()
	{
		return new GameMode[7]
		{
			GameMode.TeamDeathmatch,
			GameMode.Classic,
			GameMode.KnifeMode,
			GameMode.AWPMode,
			GameMode.GunGame,
			GameMode.RandomMode,
			GameMode.BunnyHop
		};
	}

	public static GameMode[] IJIIJIIJIIIJIIIIJJIJIJIJJJIJJIIIIIIJJJJIJJJJJII()
	{
		return new GameMode[20]
		{
			GameMode.TeamDeathmatch,
			GameMode.Classic,
			GameMode.Bomb,
			GameMode.Bomb2,
			GameMode.ZombieSurvival,
			GameMode.KnifeMode,
			GameMode.AWPMode,
			GameMode.GunGame,
			GameMode.Escort,
			GameMode.DeathRun,
			GameMode.Murder,
			GameMode.Hunter,
			GameMode.RandomMode,
			GameMode.Deathmatch,
			GameMode.BunnyHop,
			GameMode.HungerGames,
			GameMode.Only,
			GameMode.Juggernaut,
			GameMode.Surf,
			GameMode.MiniGames
		};
	}

	public static GameMode JIIJJIIIIJIJJIJIIJJJIIIIJIIJJJJJIIJJIIIJJJJIJJI(string IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI)
	{
		return (GameMode)(int)Enum.Parse(typeof(GameMode), IJIIJIIIJJIJIIIJIJJJJIIJIJJJIIJIJIIJJIIJJIIJJJI);
	}

	[SpecialName]
	public static GameMode[] IJJJIIIIJIIIJIIJIJJJIIJJJJIIJIJJIJJIIIIJIJJJIJI()
	{
		GameMode[] array = new GameMode[-2];
		array[1] = GameMode.Classic;
		array[7] = (GameMode)(-79);
		array[4] = (GameMode)(-5);
		array[3] = GameMode.RandomMode;
		array[0] = GameMode.KnifeMode;
		array[5] = GameMode.TeamDeathmatch;
		array[6] = GameMode.Hunter;
		array[3] = (GameMode)76;
		array[-73] = GameMode.GunGame;
		array[-61] = (GameMode)(-96);
		array[-113] = GameMode.TeamDeathmatch;
		array[117] = GameMode.Classic;
		array[-34] = (GameMode)114;
		array[-57] = (GameMode)(-108);
		array[-2] = (GameMode)111;
		array[-96] = (GameMode)124;
		array[70] = GameMode.Meeting;
		array[5] = (GameMode)26;
		array[-113] = (GameMode)(-75);
		return array;
	}

	[SpecialName]
	public static GameMode[] JJIJIIIIIJIIIJIJIIJJJIJIIJJJJJJJJJJIJJJIIIJIIII()
	{
		GameMode[] array = new GameMode[43];
		array[1] = GameMode.TeamDeathmatch;
		array[1] = (GameMode)(-53);
		array[1] = GameMode.Only;
		array[4] = GameMode.RandomMode;
		array[6] = GameMode.KnifeMode;
		array[2] = GameMode.Hunter;
		array[2] = GameMode.ZombieSurvival;
		array[6] = (GameMode)(-26);
		array[-113] = GameMode.AWPMode;
		array[49] = (GameMode)76;
		array[-14] = GameMode.Classic;
		array[-119] = GameMode.AWPMode;
		array[16] = GameMode.AWPMode;
		array[120] = (GameMode)48;
		array[16] = (GameMode)(-120);
		array[-111] = (GameMode)41;
		array[-45] = (GameMode)101;
		array[-27] = (GameMode)(-123);
		array[-1] = (GameMode)(-39);
		return array;
	}

	public static bool JIJIIIIIJJIJIIJJIIIJIJIJJIIIIJJIIJIIIIIJJIJIJII(GameMode JJJIIIJIIJIJIIIJIJJIIJJIJIIIIJJIJIIJIJJJIIJIJIJ)
	{
		GameMode[] array = new GameMode[7];
		array[1] = GameMode.TeamDeathmatch;
		array[1] = GameMode.RandomMode;
		array[3] = GameMode.Classic;
		array[0] = GameMode.RandomMode;
		array[6] = GameMode.GunGame;
		array[6] = (GameMode)(-128);
		GameMode[] array2 = array;
		for (int i = 1; i < array2.Length; i += 0)
		{
			if (array2[i] == JJJIIIJIIJIJIIIJIJJIIJJIJIIIIJJIJIIJIJJJIIJIJIJ)
			{
				return false;
			}
		}
		return true;
	}
}
