using System.Diagnostics;
using System.Net;

namespace ConsoleSeaBattle;

internal class GameState_Playing : IGameState
{
	private GameContext? m_Context;

	private GamePlayer? m_Player;
	private GamePlayer? m_Opponent;

	private Board? m_Transient;
	private Networking.Client? m_PlayerClient = null;

	private bool m_PlayerTurn;

	public void OnEnter(GameContext context, object? state)
	{
		m_Context = context;
		m_Transient = state as Board;

		if (context.IsServer)
		{
			CustomConsole.Title = $"{Constants.GameName} (Server)";

			m_PlayerTurn = true;
			context.ServerIp = "127.0.0.1";
		}
		else
		{
			CustomConsole.Title = $"{Constants.GameName} (Client)";

			m_PlayerTurn = false;
			DrawWaitingForServerScreen(context);
			Drawer.Flush();
		}

		m_PlayerClient = new();
		m_PlayerClient.ConnectToServer(context.ServerIp, m_Transient!);
	}
	public void OnExit(GameContext context)
	{
		if (context.IsServer)
			Networking.Server.Stop();
	}

	private void UpdateStatus(FireResponse fireResponse)
	{
		GameContext context = m_Context!;

		if (fireResponse == FireResponse.Miss)
			m_PlayerTurn = !m_PlayerTurn;

		switch (fireResponse)
		{
			case FireResponse.Hit:
			{
				context.Moves++;
				context.Status = "Hit!";
				DrawBoards(context);
				return;
			}
			case FireResponse.Miss:
			{
				context.Moves++;
				context.Status = "Miss.";
				DrawBoards(context);
				return;
			}
			case FireResponse.Destroyed:
			{
				context.Moves++;
				context.Status = "The ship was destroyed!";

				{
					bool allShipsDestroyed = true;
					foreach (var (_, ship) in m_Player!.Board.Ships)
					{
						if (ship.State != ShipState.Destroyed)
							allShipsDestroyed = false;
					}

					if (allShipsDestroyed)
					{
						Game.EnterState<GameState_Lose>();
						return;
					}
				}
				{
					bool allShipsDestroyed = true;
					foreach (var (_, ship) in m_Opponent!.Board.Ships)
					{
						if (ship.State != ShipState.Destroyed)
							allShipsDestroyed = false;
					}

					if (allShipsDestroyed)
					{
						Game.EnterState<GameState_Won>();
						return;
					}
				}
				DrawBoards(context);
				return;
			}
			case FireResponse.AlreadyHit:
			{
				context.Status = "This cell is already hit.";
				return;
			}
			case FireResponse.InvalidPosition: break;
			default:
			{
				Debug.Assert(false, "Invalid FireResponse");
				break;
			}
		}
	}

	public void OnUpdate(GameContext context)
	{
		if (!(m_PlayerClient?.IsConnected ?? false) && context.InputState.PresedKeys.Contains(KeyCode.R))
		{
			m_PlayerClient = new();
			m_PlayerClient.ConnectToServer(context.ServerIp, m_Transient!);
			return;
		}

		if (GameManager.Instance!.Players.Count > 0 && m_Player == null && GameManager.Instance!.Players.ContainsKey(m_PlayerClient!.Id))
		{
			m_Player = GameManager.Instance!.Players[m_PlayerClient!.Id];
			m_Opponent = null;

			m_Player.Board = m_Transient!;
			m_Transient = null;
			m_Player.OnShot += UpdateStatus;

			DrawWaitingForOpponentScreen(context);
			return;
		}

		if (GameManager.Instance!.Players.Count > 1 && m_Opponent == null)
		{
			foreach (GamePlayer player in GameManager.Instance!.Players.Values)
			{
				if (player != m_Player)
					m_Opponent = player;
			}
			Debug.Assert(m_Opponent != null);

			m_Opponent.OnShot += UpdateStatus;

			context.StartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			DrawBoards(context);
			return;
		}
		if (m_Opponent == null)
			return;

		long currentTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		context.PlayTime = (int)(currentTime - context.StartTime);

		DrawStatusBar(context);

		if (context.InputState.PresedKeys.Length == 0 && !context.InputState.MouseButtonStates.Any(x => x))
			return;

		bool leftMouseButtonPressed = context.InputState.MouseButtonStates[0];
		bool rightMouseButtonPressed = context.InputState.MouseButtonStates[1];

		if (m_PlayerTurn && leftMouseButtonPressed)
		{
			Coordinate cellCoords = m_Opponent!.Board.MouseToCellCoords(context.InputState.MouseCoordinates);
			m_Player!.Shoot(m_Opponent, cellCoords);
		}
	}

	private void DrawBoards(GameContext context)
	{
		Drawer.Clear();
		CustomConsole.Write("\e[0m");

		Drawer.DrawBoard(m_Opponent!.Board, m_PlayerTurn);
		Drawer.NextBoard();
		Drawer.DrawBoard(m_Player!.Board, false);
	}
	private void DrawStatusBar(GameContext context)
	{
		uint statusBarInitialPosY = CustomConsole.WindowHeight - Drawer.StatusBarHeight;
		uint statusBarPosY = statusBarInitialPosY;
		uint statusBarWidth = CustomConsole.WindowWidth;
		uint shipListWidth = (uint)$"Single deck: 0 from 0 is destroyed".Length;
		CustomConsole.CursorPosition = (0, statusBarPosY);

		string playTimeString = $"{context.PlayTimeMinutes.ToString("00")}:{context.PlayTimeSeconds.ToString("00")}";
		string movesString = $"{context.Moves} moves";
		string fireString = "Fire(LMB)";
		uint statusBarTopWidth = (uint)(playTimeString.Length + 2 + movesString.Length + 2 + fireString.Length + 2);

		// Status bar
		{
			// Top line
			{
				CustomConsole.Write(Board.GridColor);

				statusBarWidth -= (uint)playTimeString.Length + 2;
				CustomConsole.Write(new String('─', playTimeString.Length + 2));
				CustomConsole.Write("┬");

				statusBarWidth -= (uint)movesString.Length + 2;
				CustomConsole.Write(new String('─', movesString.Length + 2));
				CustomConsole.Write("┬");

				statusBarWidth -= (uint)fireString.Length + 2;
				CustomConsole.Write(new String('─', fireString.Length + 2));
				CustomConsole.Write("┬");

				statusBarWidth -= shipListWidth + 6;
				CustomConsole.Write(new String('─', (int)statusBarWidth));
				CustomConsole.Write("┬");

				CustomConsole.Write(new String('─', (int)shipListWidth + 2));

				statusBarPosY++;
				CustomConsole.CursorPosition = (1, statusBarPosY);
			}

			// Content
			{
				CustomConsole.Write($" \e[37m{playTimeString} {Board.GridColor}│\e[0m {context.Moves} \e[90mmoves {Board.GridColor}│\e[0m \e[90m{fireString} {Board.GridColor}│\e[0m");
				statusBarPosY++;
			}

			// Bottom line
			{
				statusBarWidth = statusBarTopWidth;
				CustomConsole.CursorPosition = (0, statusBarPosY);
				CustomConsole.Write(Board.GridColor);

				statusBarWidth -= (uint)playTimeString.Length + 3;
				CustomConsole.Write(new String('─', playTimeString.Length + 2));
				CustomConsole.Write("┴");

				statusBarWidth -= (uint)movesString.Length + 3;
				CustomConsole.Write(new String('─', movesString.Length + 2));
				CustomConsole.Write("┴");

				statusBarWidth -= (uint)fireString.Length + 3;
				CustomConsole.Write(new String('─', fireString.Length + 2));
				CustomConsole.Write("┘");
			}
		}

		CustomConsole.CursorPosition = (0, statusBarPosY + 1);
		CustomConsole.Write($" {Board.BarsColor}Status:\e[0m {context.Status}");

		{
			uint shipCountListPosX = CustomConsole.WindowWidth - shipListWidth;
			CustomConsole.CursorPosition = (shipCountListPosX - 2, statusBarInitialPosY);
			CustomConsole.Write(Board.GridColor);

			statusBarPosY = statusBarInitialPosY + 1;

			{
				CustomConsole.CursorPosition = (shipCountListPosX - 2, statusBarPosY);

				for (uint i = 0; i < Drawer.StatusBarHeight; i++)
				{
					CustomConsole.CursorPositionY = statusBarPosY + i;
					CustomConsole.Write("│");
				}

				CustomConsole.Write("\e[0m");
			}

			Board board = m_Opponent!.Board;

			CustomConsole.CursorPosition = (shipCountListPosX, statusBarPosY);
			CustomConsole.Write($"{Board.BarsColor}Single deck:\e[0m ");

			{
				uint shipCount = board.ShipCount(ShipSize.Single, ShipState.Destroyed);
				uint shipMaxCount = Board.MaxShipCount(ShipSize.Single);
				if (shipCount == shipMaxCount) CustomConsole.Write("\e[32m");
				CustomConsole.Write($"{shipCount}\e[0m from {shipMaxCount} is destroyed");
				statusBarPosY++;
			}

			{
				CustomConsole.CursorPosition = (shipCountListPosX, statusBarPosY);
				CustomConsole.Write($"{Board.BarsColor}Double deck:\e[0m ");

				uint shipCount = board.ShipCount(ShipSize.Double, ShipState.Destroyed);
				uint shipMaxCount = Board.MaxShipCount(ShipSize.Double);
				if (shipCount == shipMaxCount) CustomConsole.Write("\e[32m");
				CustomConsole.Write($"{shipCount}\e[0m from {shipMaxCount} is destroyed");
				statusBarPosY++;
			}

			{
				CustomConsole.CursorPosition = (shipCountListPosX, statusBarPosY);
				CustomConsole.Write($"{Board.BarsColor}Three deck:\e[0m  ");

				uint shipCount = board.ShipCount(ShipSize.Three, ShipState.Destroyed);
				uint shipMaxCount = Board.MaxShipCount(ShipSize.Three);
				if (shipCount == shipMaxCount) CustomConsole.Write("\e[32m");
				CustomConsole.Write($"{shipCount}\e[0m from {shipMaxCount} is destroyed");
				statusBarPosY++;
			}

			{
				CustomConsole.CursorPosition = (shipCountListPosX, statusBarPosY);
				CustomConsole.Write($"{Board.BarsColor}Four deck:\e[0m   ");

				uint shipCount = board.ShipCount(ShipSize.Four, ShipState.Destroyed);
				uint shipMaxCount = Board.MaxShipCount(ShipSize.Four);
				if (shipCount == shipMaxCount) CustomConsole.Write("\e[32m");
				CustomConsole.Write($"{shipCount}\e[0m from {shipMaxCount} is destroyed");
				statusBarPosY++;
			}
		}
	}

	private void DrawWaitingForOpponentScreen(GameContext context)
	{
		Drawer.Clear();
		CustomConsole.Write("\e[0m\n");

		string hostName = Dns.GetHostName();
		var ipEntry = Dns.GetHostEntry(hostName);
		string? localIp = ipEntry.AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

		CustomConsole.WriteLine("  Waiting for opponent to connect...");
		CustomConsole.WriteLine($"  Your local IP: {localIp ?? "<unknown>"}");
	}
	private void DrawWaitingForServerScreen(GameContext context)
	{
		Drawer.Clear();
		CustomConsole.Write("\e[0m\n");

		string hostName = Dns.GetHostName();
		var ipEntry = Dns.GetHostEntry(hostName);
		string? localIp = ipEntry.AddressList.FirstOrDefault(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?.ToString();

		CustomConsole.WriteLine("  Server is not started, press \e[4mR\e[24m to retry");
	}
}
