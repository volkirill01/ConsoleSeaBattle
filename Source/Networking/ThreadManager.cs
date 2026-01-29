namespace ConsoleSeaBattle.Networking;

public class ThreadManager
{
	private static readonly List<Action> m_ExecuteOnMainThread = new List<Action>();
	private static readonly List<Action> m_ExecuteCopiedOnMainThread = new List<Action>();
	private static bool m_ActionToExecuteOnMainThread = false;

	public static void ExecuteOnMainThread(Action _action)
	{
		if (_action == null)
		{
#if NETWORK_LOGGING
			Console.WriteLine("[ThreadManager] No action to execute on main thread!");
#endif
			return;
		}

		lock (m_ExecuteOnMainThread)
		{
			m_ExecuteOnMainThread.Add(_action);
			m_ActionToExecuteOnMainThread = true;
		}
	}

	public static void UpdateMain() // Should be called on the main thread
	{
		if (m_ActionToExecuteOnMainThread)
		{
			m_ExecuteCopiedOnMainThread.Clear();
			lock (m_ExecuteOnMainThread)
			{
				m_ExecuteCopiedOnMainThread.AddRange(m_ExecuteOnMainThread);
				m_ExecuteOnMainThread.Clear();
				m_ActionToExecuteOnMainThread = false;
			}

			for (int i = 0; i < m_ExecuteCopiedOnMainThread.Count; i++)
			{
				m_ExecuteCopiedOnMainThread[i]();
			}
		}
	}
}
