using System.Diagnostics;
using System.Text;

namespace ConsoleSeaBattle;

internal static class Drawer
{
	internal const uint LeftBarSize = 4; // 2 for spacing 2 for number (10 is maximum number, so 2 character to draw it)
	internal const uint TopBarSize = 4; // 1 for number, 1 for board name, 1 for spacing, 1 for top space
	internal const uint BoardSpacing = 4;
	internal const uint BoardCount = 2;

	internal const uint CellWidth = 5;
	internal const uint CellHeight = 3;
	internal const uint StatusBarHeight = 4;

	private static uint m_CurrentBoard = 0;
	private static uint m_CurrentColumn = 0;
	private static uint m_CurrentRow = 0;
	private static uint CursorPosX => LeftBarSize + (m_CurrentBoard * (LeftBarSize + BoardSpacing + Board.Width * (CellWidth - 1))) + m_CurrentColumn * (CellWidth - 1) + 1;
	private static uint CursorPosY => TopBarSize + m_CurrentRow * (CellHeight - 1) + 1;

	internal static void Setup()
	{
		Debug.Assert(CellWidth >= 3, "Card minimum width is 3. 2 for outline, 1 for cell content");
		Debug.Assert(CellHeight >= 3, "Card minimum height is 3. 2 for outline, 1 for cell content");

		CustomConsole.Setup();
		CustomConsole.Title = Constants.GameName;
		//CustomConsole.Resizable = false;
		CustomConsole.MouseInput = false;
		CustomConsole.CursorVisible = false;

		uint boardWidth = LeftBarSize + (CellWidth - 1) * Board.Width + 1;
		CustomConsole.WindowWidth = boardWidth * BoardCount + BoardSpacing * (BoardCount - 1) +
									1; // Space
		CustomConsole.WindowHeight= TopBarSize +
									(CellHeight - 1) * Board.Height + 1 +
									StatusBarHeight +
									1; // Space
	}

	internal static void NextColumn()
	{
		m_CurrentColumn += 1;
	}
	internal static void NextRow()
	{
		m_CurrentColumn = 0;
		m_CurrentRow += 1;
	}

	internal static void NextBoard()
	{
		m_CurrentColumn = 0;
		m_CurrentRow = 0;
		m_CurrentBoard += 1;
	}

	internal static void Clear()
	{
		CustomConsole.Clear();
		CustomConsole.CursorPosition = (0, 0);
		m_CurrentBoard = 0;
		m_CurrentColumn = 0;
		m_CurrentRow = 0;
	}
	internal static void Flush()
	{
		CustomConsole.Flush();
	}

	internal static void DrawBoard(Board board, bool selected)
	{
		DrawTopBar(board);
		DrawLeftBar();

		for (uint y = 0; y < Board.Height; y++)
		{
			for (uint x = 0; x < Board.Width; x++)
			{
				DrawCell(board, new Coordinate(x, y), selected);
				NextColumn();
			}
			NextRow();
		}
	}

	private static void DrawLeftBar()
	{
		StringBuilder sb = new();

		sb.Append(Board.BarsColor); // Cells color
		uint barPositionX = m_CurrentBoard * (LeftBarSize + BoardSpacing + Board.Width * (CellWidth - 1)) + 1;
		sb.Append($"\e[{TopBarSize + 1 + CellHeight / 2};{barPositionX}H"); // Bar position

		for (int i = 1; i < Board.Height + 1; i++)
		{
			string numberStr = i.ToString();

			int width = (int)CellWidth;
			width -= (int)CellWidth / 2 + 1;
			width -= numberStr.Length - 1;

			sb.Append($"\e[{width}C");

			sb.Append(numberStr);
			width -= numberStr.Length;

			sb.Append($"\e[{barPositionX}G");
			sb.Append($"\e[{CellHeight - 1}B");
		}

		sb.Append("\e[0m");
		CustomConsole.Write(sb.ToString());
	}
	private static void DrawTopBar(Board board)
	{
		StringBuilder sb = new();

		sb.Append($"\e[0m\e[2;{LeftBarSize + m_CurrentBoard * (LeftBarSize + BoardSpacing + Board.Width * (CellWidth - 1)) + 1}H"); // Bar position
		sb.Append(board.Name);
		sb.Append(":");

		sb.Append(Board.BarsColor);
		sb.Append($"\e[{TopBarSize};{LeftBarSize + m_CurrentBoard * (LeftBarSize + BoardSpacing + Board.Width * (CellWidth - 1)) + 1}H"); // Bar position

		for (int i = 0; i < Board.Width; i++)
		{
			char c = (char)('A' + i);

			sb.Append($"\e[{CellWidth / 2}C");
			sb.Append(c);
			sb.Append($"\e[{CellWidth / 2 - 1}C");
		}

		sb.Append("\e[0m");
		CustomConsole.Write(sb.ToString());
	}

	[Flags]
	private enum ShipCellDirection
	{
		None = 0,
		Top = 1 << 0,
		Bottom = 1 << 1,
		Left = 1 << 2,
		Right = 1 << 3,
		Middle = 1 << 4,
	}
	internal static void DrawCell(Board board, Coordinate coord, bool selected)
	{
		string gridColor = selected ? Board.SelectedGridColor : Board.GridColor;

		board.Cells.TryGetValue(coord, out Cell? cell);
		board.GhostCells.TryGetValue(coord, out Cell? ghostCell);
		Debug.Assert(cell != null);
		Debug.Assert(ghostCell != null);
		board.Ships.TryGetValue(cell.ShipId ?? uint.MaxValue, out Ship? ship);
		board.GhostShips.TryGetValue(ghostCell.ShipId ?? uint.MaxValue, out Ship? ghostShip);

		ShipCellDirection shipCellDirection = ShipCellDirection.None;
		{
			HashSet<(int, int)> cellNeighbors = new();
			if (ship != null)
			{
				cellNeighbors = new(board.Cells.Where(kvp =>
				{
					if (kvp.Value.ShipId != ship.Id)
						return false;

					uint x = kvp.Key.X;
					uint y = kvp.Key.Y;

					return (x == coord.X - 1 && y == coord.Y) || // Left
						   (x == coord.X + 1 && y == coord.Y) || // Right
						   (x == coord.X && y == coord.Y + 1) || // Top
						   (x == coord.X && y == coord.Y - 1);   // Bottom
				}).Select(kvp => ((int)coord.X - (int)kvp.Key.X, (int)coord.Y - (int)kvp.Key.Y)));
			}

			if (cellNeighbors.Contains((-1, 0)))
				shipCellDirection |= ShipCellDirection.Left;
			if (cellNeighbors.Contains((1, 0)))
				shipCellDirection |= ShipCellDirection.Right;
			if (cellNeighbors.Contains((0, 1)))
				shipCellDirection |= ShipCellDirection.Top;
			if (cellNeighbors.Contains((0, -1)))
				shipCellDirection |= ShipCellDirection.Bottom;
		}
		{
			HashSet<(int, int)> cellNeighbors = new();
			if (ghostShip != null)
			{
				cellNeighbors = new(board.GhostCells.Where(kvp =>
				{
					if (kvp.Value.ShipId != ghostShip.Id)
						return false;

					uint x = kvp.Key.X;
					uint y = kvp.Key.Y;

					return (x == coord.X - 1 && y == coord.Y) || // Left
						   (x == coord.X + 1 && y == coord.Y) || // Right
						   (x == coord.X && y == coord.Y + 1) || // Top
						   (x == coord.X && y == coord.Y - 1);   // Bottom
				}).Select(kvp => ((int)coord.X - (int)kvp.Key.X, (int)coord.Y - (int)kvp.Key.Y)));
			}

			if (cellNeighbors.Contains((-1, 0)))
				shipCellDirection |= ShipCellDirection.Left;
			if (cellNeighbors.Contains((1, 0)))
				shipCellDirection |= ShipCellDirection.Right;
			if (cellNeighbors.Contains((0, 1)))
				shipCellDirection |= ShipCellDirection.Top;
			if (cellNeighbors.Contains((0, -1)))
				shipCellDirection |= ShipCellDirection.Bottom;
		}

		CustomConsole.Write(gridColor);
		CustomConsole.Write($"\e[{CursorPosY};{CursorPosX}H");

		string shipColor = "";
		if (ghostShip != null)
			shipColor = Ship.ShipStateToColorString(ghostShip.State, board.IsPlayer, true);
		else if (ship != null)
			shipColor = Ship.ShipStateToColorString(ship.State, board.IsPlayer, false);

		if (coord.Y == 0)
		{
			if (coord.X == 0)
				CustomConsole.Write($"┌{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┬");
			else if (coord.X == Board.Width - 1)
				CustomConsole.Write($"┬{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┐");
			else
				CustomConsole.Write($"┬{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┬");
		}
		else
		{
			if (coord.X == 0)
				CustomConsole.Write($"├{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┼");
			else if (coord.X == Board.Width - 1)
				CustomConsole.Write($"┼{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┤");
			else
				CustomConsole.Write($"┼{(shipCellDirection.HasFlag(ShipCellDirection.Top) ? shipColor : "")}───\e[40m┼");
		}
		CustomConsole.Write($"\e[{CursorPosY + 1};{CursorPosX}H");

		{
			CustomConsole.Write($"{(shipCellDirection.HasFlag(ShipCellDirection.Right) ? shipColor : "")}│\e[40m");
			CustomConsole.Write(Cell.CellStateToColorString(cell, ship));
			if (ghostShip != null)
				CustomConsole.Write(Ship.ShipStateToColorString(ghostShip.State, board.IsPlayer, true));
			else if (ship != null)
				CustomConsole.Write(Ship.ShipStateToColorString(ship.State, board.IsPlayer, false));
			CustomConsole.Write(" ");

			//CustomConsole.Write(cell.ShipId == null ? " " : cell.ShipId.ToString()!);
			CustomConsole.Write(Cell.CellStateToString(cell));

			CustomConsole.Write(" ");
			CustomConsole.Write("\e[40m");

			CustomConsole.Write(gridColor);
			CustomConsole.Write($"{(shipCellDirection.HasFlag(ShipCellDirection.Left) ? shipColor : "")}│\e[40m");
		}
		CustomConsole.Write($"\e[{CursorPosY + 2};{CursorPosX}H");

		if (coord.Y == Board.Height - 1)
		{
			if (coord.X == 0)
				CustomConsole.Write($"└{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┴");
			else if (coord.X == Board.Width - 1)
				CustomConsole.Write($"┴{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┘");
			else
				CustomConsole.Write($"┴{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┴");
		}
		else
		{
			if (coord.X == 0)
				CustomConsole.Write($"├{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┼");
			else if (coord.X == Board.Width - 1)
				CustomConsole.Write($"┼{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┤");
			else
				CustomConsole.Write($"┼{(shipCellDirection.HasFlag(ShipCellDirection.Bottom) ? shipColor : "")}───\e[40m┼");
		}
		CustomConsole.Write($"\e[{CursorPosY + 3};{CursorPosX}H");
		CustomConsole.Write("\e[0m");
	}
}
