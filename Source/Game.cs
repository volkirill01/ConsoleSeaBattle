using System.Diagnostics;

namespace ConsoleSeaBattle;

public struct InputState
{
	public int MouseX;
	public int MouseY;
	public Coordinate MouseCoordinates => new Coordinate((uint)MouseX, (uint)MouseY);
	public KeyCode[] PresedKeys;
	public bool[] MouseButtonStates;

	public InputState()
	{
		MouseX = 0;
		MouseY = 0;
		PresedKeys = [];
		MouseButtonStates = new bool[3];
	}
}
public class GameContext
{
	private GameManager m_GameManager;

	public InputState InputState;

	public long StartTime;
	public int PlayTime; // In seconds
	public int PlayTimeMinutes => PlayTime / 60;
	public int PlayTimeSeconds => PlayTime % 60;

	public int Moves;
	public string Status;

	public string[]? Args;

	public string ServerIp;
	public bool IsServer;

	public GameContext()
	{
		m_GameManager = new();

		InputState = new();

		StartTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		PlayTime = 0;

		Moves = 0;
		Status = "";

		ServerIp = "127.0.0.1";
		IsServer = true;
	}
}

public static class Game
{
	private static GameContext m_Context = new();
	private static IGameState? m_State = null;

	private static void Init(string[] args)
	{
		AppDomain.CurrentDomain.ProcessExit += (s, e) => { OnExit(); };

		Drawer.Setup();

		Restart(args);
	}
	public static void Run(string[] args)
	{
		Init(args);

		Debug.Assert(m_State != null);
		while (true)
		{
			(int mouseX, int mouseY, KeyCode[] presedKeys, bool[] mouseButtonStates) = CustomConsole.ReadInput();
			m_Context.InputState.MouseX = mouseX;
			m_Context.InputState.MouseY = mouseY;
			m_Context.InputState.PresedKeys = presedKeys;
			m_Context.InputState.MouseButtonStates = mouseButtonStates;

			Networking.ThreadManager.UpdateMain();
			m_State.OnUpdate(m_Context);
			Drawer.Flush();
		}
	}
	public static void OnExit()
	{
		if (m_State != null)
			m_State.OnExit(m_Context);
	}

	public static void EnterState<T>(object? state = null) where T : class, IGameState, new()
	{
		if (m_State != null)
			m_State.OnExit(m_Context);

		m_State = new T();
		m_State.OnEnter(m_Context, state);
	}

	public static void Restart(string[] args)
	{
		m_Context = new();
		m_Context.Args = args;

		EnterState<GameState_ShipPlacement>();
	}

}
