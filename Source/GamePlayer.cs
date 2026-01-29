using ConsoleSeaBattle.Networking;

namespace ConsoleSeaBattle;

public class GamePlayer
{
	public int Id;
	public string Username;
	public Board Board;

	public Action<FireResponse>? OnShot;

	public GamePlayer(int id, string username, Board board)
	{
		this.Id = id;
		this.Username = username;

		this.Board = board;
	}

	public void Shoot(GamePlayer target, Coordinate coords)
	{
#if NETWORK_LOGGING
		Console.WriteLine($"{Id} I am shooting to {target.Id}! {coords.X}, {coords.Y}");
#endif

		Client.Instance!.PlayerShot_Send(target, coords);
	}

	public void Shot(Coordinate coords)
	{
#if NETWORK_LOGGING
		Console.WriteLine($"{Id} I am get shot! {coords.X}, {coords.Y}");
#endif
		OnShot?.Invoke(Board.Fire(coords));
	}
}