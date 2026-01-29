using System.Diagnostics;
using System.Text.RegularExpressions;

namespace ConsoleSeaBattle;

internal class GameState_ShipPlacement : IGameState
{
	public static readonly string SelectedColor = $"\e[38;2;{/*R*/ 170};{/*G*/ 219};{/*B*/ 37}m";

	private enum ShipPlacementDirection
	{
		Horizontal,
		Vertical,
	}
	private enum ShipPlaceResponse
	{
		None,
		SuccessfullyPlaced,
		AlreadyPlaced,
		InvalidPosition,
		OutOfShips,
		NotAllShipsPlaced,
	}

	private Board? m_Board;

	private int m_OldMouseX = 0, m_OldMouseY = 0;

	private bool m_HasSelectedShip = false;
	private ShipSize m_SelectedShipSize = ShipSize.Single;
	private ShipPlacementDirection m_SelectedShipDirection = ShipPlacementDirection.Horizontal;

	private ShipPlaceResponse m_CurrentPlaceResponse = ShipPlaceResponse.None;

	private bool m_IpInputSelected = false;
	private string m_ServerIp = "";

	private const uint GhostShipId = 0;

	private bool CanPlay =>
		m_Board!.PlacedShipCount_SingleDeck == Board.MaxShipCount_SingleDeck &&
		m_Board.PlacedShipCount_DoubleDeck == Board.MaxShipCount_DoubleDeck &&
		m_Board.PlacedShipCount_ThreeDeck == Board.MaxShipCount_ThreeDeck &&
		m_Board.PlacedShipCount_FourDeck == Board.MaxShipCount_FourDeck;

	private bool CanStartServer => CanPlay;
	private bool CanStartClient => CanPlay && m_ServerIp.Split('.').Length == 4 && m_ServerIp.Split('.').All(x => !string.IsNullOrEmpty(x));

	public void OnEnter(GameContext context, object? state)
	{
		m_Board = new("You", true);

		Draw(context);
	}
	public void OnExit(GameContext context)
	{
		m_Board!.RemoveAllGhostShips();
	}

	public void OnUpdate(GameContext context)
	{
		if (context.InputState.PresedKeys.Contains(KeyCode.H))
		{
			m_Board!.SetShip(new Coordinate(3, 0), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(1, 1), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(6, 8), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(3, 4), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(0, 3), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(1, 3), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(6, 5), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(6, 6), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(0, 7), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(0, 8), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(7, 1), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(7, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(7, 3), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.PlacedShipCount_ThreeDeck++;

			m_Board.SetShip(new Coordinate(3, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(4, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(5, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.PlacedShipCount_ThreeDeck++;

			m_Board.SetShip(new Coordinate(3, 6), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 7), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 8), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 9), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.PlacedShipCount_FourDeck++;

			Debug.Assert(m_Board.PlacedShipCount_SingleDeck == Board.MaxShipCount_SingleDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_DoubleDeck == Board.MaxShipCount_DoubleDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_ThreeDeck == Board.MaxShipCount_ThreeDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_FourDeck == Board.MaxShipCount_FourDeck, "Not all ships are placed");

			m_ServerIp = "127.0.0.1";
			Draw(context);
			return;
		}
		if (context.InputState.PresedKeys.Contains(KeyCode.G))
		{
			m_Board!.SetShip(new Coordinate(0, 0), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(0, 9), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(9, 9), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(9, 0), m_Board.NextPlacedShipId(ShipSize.Single));
			m_Board.PlacedShipCount_SingleDeck++;

			m_Board.SetShip(new Coordinate(0, 3), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(1, 3), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(6, 5), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(6, 6), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(0, 6), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.SetShip(new Coordinate(0, 7), m_Board.NextPlacedShipId(ShipSize.Double));
			m_Board.PlacedShipCount_DoubleDeck++;

			m_Board.SetShip(new Coordinate(7, 1), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(7, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(7, 3), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.PlacedShipCount_ThreeDeck++;

			m_Board.SetShip(new Coordinate(3, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(4, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.SetShip(new Coordinate(5, 2), m_Board.NextPlacedShipId(ShipSize.Three));
			m_Board.PlacedShipCount_ThreeDeck++;

			m_Board.SetShip(new Coordinate(3, 6), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 7), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 8), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.SetShip(new Coordinate(3, 9), m_Board.NextPlacedShipId(ShipSize.Four));
			m_Board.PlacedShipCount_FourDeck++;

			Debug.Assert(m_Board.PlacedShipCount_SingleDeck == Board.MaxShipCount_SingleDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_DoubleDeck == Board.MaxShipCount_DoubleDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_ThreeDeck == Board.MaxShipCount_ThreeDeck, "Not all ships are placed");
			Debug.Assert(m_Board.PlacedShipCount_FourDeck == Board.MaxShipCount_FourDeck, "Not all ships are placed");

			Draw(context);
			return;
		}

		DrawStatusBar();
		if (!DrawRightPanel(context))
			return;

		if (context.InputState.PresedKeys.Length == 0 && !context.InputState.MouseButtonStates.Any(x => x) && !(m_HasSelectedShip && (context.InputState.MouseX != m_OldMouseX || context.InputState.MouseY != m_OldMouseY)))
			return;

		Board board = m_Board!;

		bool leftMouseButtonPressed = context.InputState.MouseButtonStates[0];
		bool rightMouseButtonPressed = context.InputState.MouseButtonStates[1];

		bool resetButtonPressed = leftMouseButtonPressed && (context.InputState.MouseX >= 1 && context.InputState.MouseX < 1 + "[Reset]".Length && context.InputState.MouseY >= CustomConsole.WindowHeight - (Drawer.StatusBarHeight) && context.InputState.MouseY < CustomConsole.WindowHeight - (Drawer.StatusBarHeight - 1));
		if (resetButtonPressed || context.InputState.PresedKeys.Contains(KeyCode.R))
		{
			Reset(board);
			Draw(context);
			return;
		}

		if (context.InputState.PresedKeys.Contains(KeyCode.Escape))
		{
			m_HasSelectedShip = false;
			board.RemoveAllGhostShips();
			Draw(context);
		}

		if (context.InputState.MouseButtonStates[1])
		{
			if (m_SelectedShipDirection == ShipPlacementDirection.Vertical)
				m_SelectedShipDirection = ShipPlacementDirection.Horizontal;
			else
				m_SelectedShipDirection = ShipPlacementDirection.Vertical;
		}

		if (!m_IpInputSelected)
		{
			if (context.InputState.PresedKeys.Contains(KeyCode.D1))
			{
				m_HasSelectedShip = true;
				m_SelectedShipSize = ShipSize.Single;
			}
			else if (context.InputState.PresedKeys.Contains(KeyCode.D2))
			{
				m_HasSelectedShip = true;
				m_SelectedShipSize = ShipSize.Double;
			}
			else if (context.InputState.PresedKeys.Contains(KeyCode.D3))
			{
				m_HasSelectedShip = true;
				m_SelectedShipSize = ShipSize.Three;
			}
			else if (context.InputState.PresedKeys.Contains(KeyCode.D4))
			{
				m_HasSelectedShip = true;
				m_SelectedShipSize = ShipSize.Four;
			}
		}

		if (!board.MouseCoordsInsideBoard(context.InputState.MouseCoordinates))
			return;

		if (m_HasSelectedShip)
		{
			board.RemoveAllGhostShips();
			Coordinate cellCoords = board.MouseToCellCoords(context.InputState.MouseCoordinates);

			if (context.InputState.MouseButtonStates[0])
				m_CurrentPlaceResponse = DrawShip(cellCoords, m_Board!.NextPlacedShipId(m_SelectedShipSize), (Coordinate coords, uint id, bool _) => board.SetShip(coords, id), true);

			DrawShip(cellCoords, GhostShipId, board.SetGhostShip, false);

			Draw(context);
		}
		m_OldMouseX = context.InputState.MouseX;
		m_OldMouseY = context.InputState.MouseY;
	}

	private ShipPlaceResponse TryPlaceShip(Board board, ShipSize size, Coordinate[] coords)
	{
		if (m_Board!.PlacedShipCount(size) >= Board.MaxShipCount(size)) return ShipPlaceResponse.OutOfShips;
		if (!coords.All(board.ValidCellCoords)) return ShipPlaceResponse.InvalidPosition;

		foreach (Coordinate coord in coords)
		{
			for (int y = -1; y < 2; y++)
			{
				for (int x = -1; x < 2; x++)
				{
					if (board.Cells.TryGetValue(new Coordinate((uint)(coord.X - x), (uint)(coord.Y - y)), out Cell? cell))
					{
						if (cell?.ShipId != null)
							return ShipPlaceResponse.AlreadyPlaced;
					}
				}
			}
		}
		return ShipPlaceResponse.SuccessfullyPlaced;
	}

	private void Draw(GameContext context)
	{
		Drawer.Clear();
		Drawer.DrawBoard(m_Board!, false);
	}

	private ShipPlaceResponse DrawShip(Coordinate cellCoords, uint shipId, Action<Coordinate, uint, bool> setShipFunc, bool placeShip)
	{
		switch (m_SelectedShipSize)
		{
			case ShipSize.Single:
			{
				Coordinate shipCoords = new Coordinate(cellCoords.X, cellCoords.Y);

				ShipPlaceResponse shipPlaceResponse = TryPlaceShip(m_Board!, ShipSize.Single, [shipCoords]);
				if (shipPlaceResponse == ShipPlaceResponse.SuccessfullyPlaced)
				{
					setShipFunc(shipCoords, shipId, true);

					if (placeShip)
						m_Board!.PlacedShipCount_SingleDeck++;
				}
				else if (!placeShip)
				{
					if (m_Board!.ValidCellCoords(shipCoords)) setShipFunc(shipCoords, shipId, false);
				}

				return shipPlaceResponse;
			}
			case ShipSize.Double:
			{
				Coordinate shipCoords1 = new Coordinate(cellCoords.X + 0, cellCoords.Y);
				Coordinate shipCoords2 = new Coordinate(cellCoords.X + 1, cellCoords.Y);

				if (m_SelectedShipDirection == ShipPlacementDirection.Vertical)
				{
					shipCoords1.X = shipCoords2.X = cellCoords.X;

					shipCoords1.Y = cellCoords.Y + 0;
					shipCoords2.Y = cellCoords.Y + 1;
				}

				ShipPlaceResponse shipPlaceResponse = TryPlaceShip(m_Board!, ShipSize.Double, [shipCoords1, shipCoords2]);
				if (shipPlaceResponse == ShipPlaceResponse.SuccessfullyPlaced)
				{
					setShipFunc(shipCoords1, shipId, true);
					setShipFunc(shipCoords2, shipId, true);

					if (placeShip)
						m_Board!.PlacedShipCount_DoubleDeck++;
				}
				else if (!placeShip)
				{
					if (m_Board!.ValidCellCoords(shipCoords1)) setShipFunc(shipCoords1, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords2)) setShipFunc(shipCoords2, shipId, false);
				}
				return shipPlaceResponse;
			}
			case ShipSize.Three:
			{
				Coordinate shipCoords1 = new Coordinate(cellCoords.X - 1, cellCoords.Y);
				Coordinate shipCoords2 = new Coordinate(cellCoords.X + 0, cellCoords.Y);
				Coordinate shipCoords3 = new Coordinate(cellCoords.X + 1, cellCoords.Y);

				if (m_SelectedShipDirection == ShipPlacementDirection.Vertical)
				{
					shipCoords1.X = shipCoords2.X = shipCoords3.X = cellCoords.X;

					shipCoords1.Y = cellCoords.Y - 1;
					shipCoords2.Y = cellCoords.Y + 0;
					shipCoords3.Y = cellCoords.Y + 1;
				}

				ShipPlaceResponse shipPlaceResponse = TryPlaceShip(m_Board!, ShipSize.Three, [shipCoords1, shipCoords2, shipCoords3]);
				if (shipPlaceResponse == ShipPlaceResponse.SuccessfullyPlaced)
				{
					setShipFunc(shipCoords1, shipId, true);
					setShipFunc(shipCoords2, shipId, true);
					setShipFunc(shipCoords3, shipId, true);

					if (placeShip)
						m_Board!.PlacedShipCount_ThreeDeck++;
				}
				else if (!placeShip)
				{
					if (m_Board!.ValidCellCoords(shipCoords1)) setShipFunc(shipCoords1, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords2)) setShipFunc(shipCoords2, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords3)) setShipFunc(shipCoords3, shipId, false);
				}
				return shipPlaceResponse;
			}
			case ShipSize.Four:
			{
				Coordinate shipCoords1 = new Coordinate(cellCoords.X - 1, cellCoords.Y);
				Coordinate shipCoords2 = new Coordinate(cellCoords.X + 0, cellCoords.Y);
				Coordinate shipCoords3 = new Coordinate(cellCoords.X + 1, cellCoords.Y);
				Coordinate shipCoords4 = new Coordinate(cellCoords.X + 2, cellCoords.Y);

				if (m_SelectedShipDirection == ShipPlacementDirection.Vertical)
				{
					shipCoords1.X = shipCoords2.X = shipCoords3.X = shipCoords4.X = cellCoords.X;

					shipCoords1.Y = cellCoords.Y - 1;
					shipCoords2.Y = cellCoords.Y + 0;
					shipCoords3.Y = cellCoords.Y + 1;
					shipCoords4.Y = cellCoords.Y + 2;
				}

				ShipPlaceResponse shipPlaceResponse = TryPlaceShip(m_Board!, ShipSize.Four, [shipCoords1, shipCoords2, shipCoords3, shipCoords4]);
				if (shipPlaceResponse == ShipPlaceResponse.SuccessfullyPlaced)
				{
					setShipFunc(shipCoords1, shipId, true);
					setShipFunc(shipCoords2, shipId, true);
					setShipFunc(shipCoords3, shipId, true);
					setShipFunc(shipCoords4, shipId, true);

					if (placeShip)
						m_Board!.PlacedShipCount_FourDeck++;
				}
				else if (!placeShip)
				{
					if (m_Board!.ValidCellCoords(shipCoords1)) setShipFunc(shipCoords1, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords2)) setShipFunc(shipCoords2, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords3)) setShipFunc(shipCoords3, shipId, false);
					if (m_Board!.ValidCellCoords(shipCoords4)) setShipFunc(shipCoords4, shipId, false);
				}
				return shipPlaceResponse;
			}
		}
		Debug.Assert(false, "Unknown ShipSize");
		return ShipPlaceResponse.InvalidPosition;
	}

	private bool DrawRightPanel(GameContext context)
	{
		uint cursorPosX = Drawer.LeftBarSize + Board.Width * (Drawer.CellWidth - 1) + Drawer.BoardSpacing;
		uint cursorPosY = Drawer.TopBarSize + 1;

		bool leftMouseButtonPressed = context.InputState.MouseButtonStates[0];

		void DrawShipButton(GameContext context, ShipSize shipSize)
		{
			string buttonColor = Board.GridColor;
			if (m_HasSelectedShip && m_SelectedShipSize == shipSize)
				buttonColor = SelectedColor;

			CustomConsole.Write(buttonColor);

			uint shipSizeInt = Ship.ShipSizeToInt(shipSize);
			uint buttonWidth = (uint)"┌───┬───┬───┬───┬───┐".Length;
			uint buttonHeight = 3;

			if (context.InputState.PresedKeys.Length > 0 || context.InputState.MouseButtonStates.Any(x => x))
			{
				uint buttonPosX = cursorPosX - 1;
				uint buttonPosY = cursorPosY;

				if (leftMouseButtonPressed && context.InputState.MouseX >= buttonPosX && context.InputState.MouseX < buttonPosX + buttonWidth && context.InputState.MouseY >= buttonPosY && context.InputState.MouseY < buttonPosY + buttonHeight)
				{
					m_IpInputSelected = false;
					m_HasSelectedShip = true;
					m_SelectedShipSize = shipSize;
				}
			}

			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.WriteLine("┌───┬───┬───┬───┬───┐");

			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.Write("│\e[0m");

			{
				CustomConsole.Write(" \e[4m");

				CustomConsole.Write(shipSizeInt.ToString());

				CustomConsole.Write("\e[24m ");
				CustomConsole.Write(buttonColor);
				CustomConsole.Write("│");
			}

			string shipColor = Ship.ShipStateToColorString(ShipState.Normal, true, false);
			CustomConsole.Write(shipColor);

			for (uint i = 0; i < shipSizeInt; i++)
			{
				CustomConsole.Write("   ");
				if (i < shipSizeInt - 1)
					CustomConsole.Write("│");
			}

			CustomConsole.Write("\e[0m");
			CustomConsole.Write(buttonColor);

			for (uint i = shipSizeInt; i < 4; i++)
				CustomConsole.Write("│   ");
			CustomConsole.Write("│  ");

			CustomConsole.Write("\e[0m");
			uint max = Board.MaxShipCount(shipSize);
			uint available = max - m_Board!.PlacedShipCount(shipSize);

			if (available == 0) CustomConsole.Write("\e[31m");
			CustomConsole.WriteLine($"{available}\e[0m from {max} are available");

			CustomConsole.Write(buttonColor);
			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.WriteLine("└───┴───┴───┴───┴───┘");
		}

		DrawShipButton(context, ShipSize.Single);
		DrawShipButton(context, ShipSize.Double);
		DrawShipButton(context, ShipSize.Three);
		DrawShipButton(context, ShipSize.Four);

		cursorPosY++; // Space

		// Server IP field
		{
			uint buttonWidth = (uint)"┌───┬───┬───┬───┐".Length;
			uint buttonHeight = 3;

			if (m_IpInputSelected && context.InputState.PresedKeys.Length > 0)
			{
				switch (context.InputState.PresedKeys[0])
				{
					case KeyCode.Escape:
					{
						m_IpInputSelected = false;
						break;
					}
					case KeyCode.Back:
					{
						if (!string.IsNullOrEmpty(m_ServerIp))
							m_ServerIp = m_ServerIp.Substring(0, m_ServerIp.Length - 1);
						break;
					}
					case KeyCode.Oem1:
					case KeyCode.Oem2:
					case KeyCode.OemPeriod:
					case KeyCode.Decimal:
					case KeyCode.Tab:
					case KeyCode.Right:
					case KeyCode.Space:
					{
						if (!string.IsNullOrEmpty(m_ServerIp) && !m_ServerIp.EndsWith("."))
							m_ServerIp += ".";
						break;
					}

					case KeyCode.D0:
					case KeyCode.Numpad0:
					case KeyCode.D1:
					case KeyCode.Numpad1:
					case KeyCode.D2:
					case KeyCode.Numpad2:
					case KeyCode.D3:
					case KeyCode.Numpad3:
					case KeyCode.D4:
					case KeyCode.Numpad4:
					case KeyCode.D5:
					case KeyCode.Numpad5:
					case KeyCode.D6:
					case KeyCode.Numpad6:
					case KeyCode.D7:
					case KeyCode.Numpad7:
					case KeyCode.D8:
					case KeyCode.Numpad8:
					case KeyCode.D9:
					case KeyCode.Numpad9:
					{
						m_ServerIp += Regex.Replace(context.InputState.PresedKeys[0].ToString(), "[^0-9]", "");

						string[] digits = m_ServerIp.Split('.');
						for (int i = 0; i < digits.Length; i++)
						{
							string currentDigit = digits[i];

							if (currentDigit.Length == 3 && digits.Length < 4 && i == digits.Length - 1)
								m_ServerIp += ".";
						}
						break;
					}
				}

				{
					string[] digits = m_ServerIp.Split('.');
					if (digits.Length > 4)
					{
						m_ServerIp = m_ServerIp.Substring(0, m_ServerIp.Length - 1);
					}
					else
					{
						foreach (string currentDigit in digits)
						{
							if (currentDigit.Length > 3)
							{
								if (currentDigit == ".")
									m_ServerIp = m_ServerIp.Substring(0, m_ServerIp.Length - 1);
								else if (digits.Length == 4)
									m_ServerIp = m_ServerIp.Substring(0, m_ServerIp.Length - 1);
								else
									m_ServerIp = m_ServerIp.Substring(0, m_ServerIp.Length - 1) + "." + currentDigit.Substring(3);
							}
						}
					}
				}
			}
			if (context.InputState.MouseButtonStates.Any(x => x))
			{
				uint buttonPosX = cursorPosX - 1;
				uint buttonPosY = cursorPosY - 1;

				if (leftMouseButtonPressed && context.InputState.MouseX >= buttonPosX && context.InputState.MouseX < buttonPosX + buttonWidth && context.InputState.MouseY >= buttonPosY && context.InputState.MouseY < buttonPosY + buttonHeight)
				{
					m_IpInputSelected = true;
					m_HasSelectedShip = false;
				}
			}

			string buttonColor = Board.GridColor;
			if (m_IpInputSelected)
				buttonColor = SelectedColor;

			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.Write($"{buttonColor}┌───┬───┬───┬───┐");

			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.Write($"{buttonColor}│");
			{
				string[] ipDigits = m_ServerIp.Split('.');
				for (int i = 0; i < ipDigits.Length; i++)
				{
					string currentDigit = ipDigits[i];
					if (string.IsNullOrEmpty(currentDigit))
						currentDigit = " ";

					CustomConsole.Write("\e[0m");
					CustomConsole.Write(new String(' ', (3 - currentDigit.Length) / 2));

					for (int j = 0; j < currentDigit.Length; j++)
					{
						if (m_IpInputSelected && i == ipDigits.Length - 1 && j == currentDigit.Length - 1)
							CustomConsole.Write("\e[4m");

						CustomConsole.Write("" + currentDigit[j]);

						if (m_IpInputSelected && i == ipDigits.Length - 1 && j == currentDigit.Length - 1)
							CustomConsole.Write("\e[24m");
					}

					CustomConsole.Write(new String(' ', (3 - currentDigit.Length + 1) / 2));
					CustomConsole.Write(buttonColor);

					CustomConsole.Write("│");
				}
				for (int i = ipDigits.Length + 1; i <= 4; i++)
				{
					CustomConsole.Write(" ");

					if (m_IpInputSelected && i == ipDigits.Length)
						CustomConsole.Write("\e[4m");

					CustomConsole.Write(" ");

					if (m_IpInputSelected && i == ipDigits.Length)
						CustomConsole.Write("\e[24m");

					CustomConsole.Write(" │");
				}
			}
			CustomConsole.Write($"  \e[0mServer IP here {Board.GridColor}(Optional)");

			CustomConsole.CursorPosition = (cursorPosX, cursorPosY++);
			CustomConsole.Write($"{buttonColor}└───┴───┴───┴───┘");

			cursorPosY++; // Space
		}

		// Start server button
		{
			uint buttonPosX = cursorPosX;
			uint buttonPosY = cursorPosY - 1;
			CustomConsole.CursorPosition = (buttonPosX + 1, buttonPosY + 1);

			bool buttonPressed = leftMouseButtonPressed && (context.InputState.MouseX >= buttonPosX && context.InputState.MouseX < buttonPosX + "[Start server]".Length && context.InputState.MouseY >= buttonPosY && context.InputState.MouseY < buttonPosY + 1);
			if (buttonPressed)
			{
				if (CanStartServer)
				{
					context.IsServer = true;
					Networking.Server.Start(2, 26950);

					Game.EnterState<GameState_Playing>(m_Board);
					return false;
				}
				else
					m_CurrentPlaceResponse = ShipPlaceResponse.NotAllShipsPlaced;
			}

			if (CanStartServer)
				CustomConsole.Write("\e[100m\e[97m");
			else
				CustomConsole.Write($"\e[48;2;{/*R*/ 54};{/*G*/ 54};{/*B*/ 54}m\e[90m");

			CustomConsole.WriteLine($"[Start server]\e[0m");
		}

		// Connect to server button
		{
			uint buttonPosX = cursorPosX + (uint)("[Start server]".Length + 1);
			uint buttonPosY = cursorPosY - 1;
			CustomConsole.CursorPosition = (buttonPosX + 1, buttonPosY + 1);

			bool buttonPressed = leftMouseButtonPressed && (context.InputState.MouseX >= buttonPosX && context.InputState.MouseX < buttonPosX + "[Connect to server]".Length && context.InputState.MouseY >= buttonPosY && context.InputState.MouseY < buttonPosY + 1);
			if (buttonPressed)
			{
				if (CanStartClient)
				{
					context.IsServer = false;
					context.ServerIp = m_ServerIp;

					Game.EnterState<GameState_Playing>(m_Board);
					return false;
				}
				else
					m_CurrentPlaceResponse = ShipPlaceResponse.NotAllShipsPlaced;
			}

			if (CanStartClient)
				CustomConsole.Write("\e[100m\e[97m");
			else
				CustomConsole.Write($"\e[48;2;{/*R*/ 54};{/*G*/ 54};{/*B*/ 54}m\e[90m");

			CustomConsole.WriteLine($"[Connect to server]\e[0m");
		}
		return true;
	}

	private void DrawStatusBar()
	{
		uint statusBarInitialPosY = CustomConsole.WindowHeight - Drawer.StatusBarHeight;
		uint statusBarPosY = statusBarInitialPosY;
		uint statusBarWidth = CustomConsole.WindowWidth;
		CustomConsole.CursorPosition = (0, statusBarPosY);

		// Status bar
		{
			// Top line
			{
				CustomConsole.Write(Board.GridColor);

				//statusBarWidth -= (uint)playTimeString.Length + 2;
				//CustomConsole.Write(new String('─', playTimeString.Length + 2));
				//CustomConsole.Write("┬");

				//statusBarWidth -= (uint)movesString.Length + 2;
				//CustomConsole.Write(new String('─', movesString.Length + 2));
				//CustomConsole.Write("┬");

				//statusBarWidth -= (uint)fireString.Length + 2;
				//CustomConsole.Write(new String('─', fireString.Length + 2));
				//CustomConsole.Write("┬");

				//statusBarWidth -= shipListWidth + 6;
				//CustomConsole.Write(new String('─', (int)statusBarWidth));
				//CustomConsole.Write("┬");

				CustomConsole.Write(new String('─', (int)statusBarWidth));

				statusBarPosY++;
				CustomConsole.CursorPosition = (1, statusBarPosY);
			}

			//// Content
			//{
			//	CustomConsole.Write($" \e[37m{playTimeString} {Board.GridColor}│\e[0m {context.Moves} \e[90mmoves {Board.GridColor}│\e[0m \e[90m{fireString} {Board.GridColor}│\e[0m");
			//	statusBarPosY++;
			//}

			//// Bottom line
			//{
			//	statusBarWidth = statusBarTopWidth;
			//	CustomConsole.CursorPosition = (0, statusBarPosY);
			//	CustomConsole.Write(Board.GridColor);

			//	statusBarWidth -= (uint)playTimeString.Length + 3;
			//	CustomConsole.Write(new String('─', playTimeString.Length + 2));
			//	CustomConsole.Write("┴");

			//	statusBarWidth -= (uint)movesString.Length + 3;
			//	CustomConsole.Write(new String('─', movesString.Length + 2));
			//	CustomConsole.Write("┴");

			//	statusBarWidth -= (uint)fireString.Length + 3;
			//	CustomConsole.Write(new String('─', fireString.Length + 2));
			//	CustomConsole.Write("┘");
			//}
		}

		CustomConsole.CursorPosition = (0, statusBarPosY);
		CustomConsole.WriteLine($" \e[2K\e[100m\e[97m[\e[4mR\e[24meset]\e[0m  \e[90mPlace(LMB)  Rotate ship(RMB)  Cancel placement(Escape)\e[0m");
		statusBarPosY += 2;

		string status = "";
		switch (m_CurrentPlaceResponse)
		{
			case ShipPlaceResponse.None: break;
			case ShipPlaceResponse.SuccessfullyPlaced:
			{
				status = "Placed.";
				break;
			}
			case ShipPlaceResponse.AlreadyPlaced:
			{
				status = "The place is occupied.";
				break;
			}
			case ShipPlaceResponse.InvalidPosition:
			{
				status = "Invalid position.";
				break;
			}
			case ShipPlaceResponse.OutOfShips:
			{
				status = "Out of ships.";
				break;
			}
			case ShipPlaceResponse.NotAllShipsPlaced:
			{
				status = "Not all ships are placed.";
				break;
			}
			default:
			{
				Debug.Assert(false, "Unknown ShipPlaceResponse");
				break;
			}
		}
		CustomConsole.CursorPosition = (0, statusBarPosY);
		CustomConsole.Write($" {Board.BarsColor}Status:\e[0m {status}");
	}

	private void Reset(Board board)
	{
		m_IpInputSelected = false;

		board.RemoveAllShips();
		board.RemoveAllGhostShips();

		m_Board!.PlacedShipCount_SingleDeck = 0;
		m_Board!.PlacedShipCount_DoubleDeck = 0;
		m_Board!.PlacedShipCount_ThreeDeck = 0;
		m_Board!.PlacedShipCount_FourDeck = 0;
	}
}
