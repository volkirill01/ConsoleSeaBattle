namespace ConsoleSeaBattle;

public interface IGameState
{
	public void OnEnter(GameContext context, object? state) { }
	public void OnUpdate(GameContext context) { }
	public void OnExit(GameContext context) { }
}
