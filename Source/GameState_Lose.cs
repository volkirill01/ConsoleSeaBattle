namespace ConsoleSeaBattle;

internal class GameState_Lose : IGameState
{
	public void OnEnter(GameContext context, object? state)
	{
		Drawer.Clear();

		string youStr = """
			░██    ░██  ░███████  ░██    ░██
			░██    ░██ ░██    ░██ ░██    ░██
			░██    ░██ ░██    ░██ ░██    ░██
			░██   ░███ ░██    ░██ ░██   ░███
			 ░█████░██  ░███████   ░█████░██
			       ░██                      
			 ░███████                       
			""";
		string loseStr = """
			                                     ░██
			░██                                  ░██
			░██  ░███████   ░███████   ░███████  ░██
			░██ ░██    ░██ ░██        ░██    ░██ ░██
			░██ ░██    ░██  ░███████  ░█████████ ░██
			░██ ░██    ░██        ░██ ░██           
			░██  ░███████   ░███████   ░███████  ░██
			""";

		youStr = youStr.Replace("\r", "");
		loseStr = loseStr.Replace("\r", "");
		uint youIndentX = (CustomConsole.WindowWidth - (uint)youStr.Split('\n')[0].Length) / 2 + 1;
		uint youIndentY = (CustomConsole.WindowHeight - (uint)(youStr.Split('\n').Length + loseStr.Split('\n').Length)) / 2 - 1;

		uint loseIndentX = (CustomConsole.WindowWidth - (uint)loseStr.Split('\n')[0].Length) / 2 + 1;
		uint loseIndentY = youIndentY + (uint)loseStr.Split('\n').Length;

		CustomConsole.CursorPositionY = youIndentY;
		foreach (string line in youStr.Split('\n'))
		{
			CustomConsole.CursorPositionX = youIndentX;
			CustomConsole.CursorPositionY++;
			CustomConsole.WriteLine($"\e[31m{line}\e[0m");
		}
		CustomConsole.CursorPositionY = loseIndentY;
		foreach (string line in loseStr.Split('\n'))
		{
			CustomConsole.CursorPositionX = loseIndentX;
			CustomConsole.CursorPositionY++;
			CustomConsole.WriteLine($"\e[31m{line}\e[0m");
		}

		CustomConsole.CursorPositionX = (CustomConsole.WindowWidth - (uint)"Press R to restart the game".Length) / 2;
		CustomConsole.CursorPositionY += 3;
		CustomConsole.WriteLine("Press \e[4mR\e[24m to restart the game");
	}

	public void OnUpdate(GameContext context)
	{
		if (context.InputState.PresedKeys.Length > 0 || context.InputState.MouseButtonStates.Any(x => x))
		{
			bool leftMouseButtonPressed = context.InputState.MouseButtonStates[0];
			bool rightMouseButtonPressed = context.InputState.MouseButtonStates[1];

			bool resetButtonPressed = leftMouseButtonPressed && (context.InputState.MouseX >= 0 && context.InputState.MouseX < "[Restart]".Length && context.InputState.MouseY >= CustomConsole.WindowHeight - (Drawer.StatusBarHeight - 1) && context.InputState.MouseY < CustomConsole.WindowHeight - (Drawer.StatusBarHeight - 2));
			if (resetButtonPressed || context.InputState.PresedKeys.Contains(KeyCode.R))
			{
				Game.Restart(context.Args!);
				return;
			}
		}
		return;
	}
}
