using ConsoleSeaBattle.Networking;
using System.Diagnostics;

namespace ConsoleSeaBattle;

public class GameManager
{
	public static GameManager? Instance { get; private set; }

	public Dictionary<int, GamePlayer> Players = new();

	public GameManager()
	{
		Instance = this;
	}

	public void SpawnPlayer(int id, string username, Board board)
	{
		GamePlayer player = new(id, username, board);
		player.Board = board;

#if NETWORK_LOGGING
		if (id == Client.Instance!.Id)
		{
			Console.WriteLine($"[GameManager] Spawning local player {id}");
		}
		else
		{
			Console.WriteLine($"[GameManager] Spawning network player {id}");
		}
#endif

		Players.Add(id, player);
	}
	public void RemovePlayer(int id)
	{
		Debug.Assert(Players.ContainsKey(id));

#if NETWORK_LOGGING
		Console.WriteLine($"[GameManager] Removing player {id}");
#endif

		Players.Remove(id);
	}

	public void RemoveAllPlayers()
	{
		Players.Clear();
	}
}
