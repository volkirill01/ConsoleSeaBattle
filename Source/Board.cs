using System.Diagnostics;

namespace ConsoleSeaBattle;

public enum FireResponse
{
	Hit,
	Miss,
	Destroyed,
	AlreadyHit,
	InvalidPosition,
}
public class Board
{
	public const uint Width = 10;
	public const uint Height = 10;

	public const uint MaxShipCount_SingleDeck = 4;
	public const uint MaxShipCount_DoubleDeck = 3;
	public const uint MaxShipCount_ThreeDeck = 2;
	public const uint MaxShipCount_FourDeck = 1;
	public const uint MaxShipCount_All = MaxShipCount_SingleDeck + MaxShipCount_DoubleDeck + MaxShipCount_ThreeDeck + MaxShipCount_FourDeck;
	public static uint MaxShipCount(ShipSize size)
	{
		switch (size)
		{
			case ShipSize.Single:	return MaxShipCount_SingleDeck;
			case ShipSize.Double:	return MaxShipCount_DoubleDeck;
			case ShipSize.Three:	return MaxShipCount_ThreeDeck;
			case ShipSize.Four:		return MaxShipCount_FourDeck;
		}
		Debug.Assert(false, "Unknown ShipSize");
		return 0;
	}

	public static readonly string GridColor = $"\e[38;2;{/*R*/ 62};{/*G*/ 62};{/*B*/ 62}m";
	public static readonly string SelectedGridColor = $"\e[38;2;{/*R*/ 67};{/*G*/ 109};{/*B*/ 122}m";
	public static readonly string BarsColor = $"\e[38;2;{/*R*/ 131};{/*G*/ 167};{/*B*/ 169}m";

	public bool IsPlayer;
	public string Name;

	public Dictionary<Coordinate, Cell> Cells = new();
	public Dictionary<Coordinate, Cell> GhostCells = new();
	public Dictionary<uint, Ship> Ships = new();
	public Dictionary<uint, Ship> GhostShips = new();

	public uint PlacedShipCount_SingleDeck = 0;
	public uint PlacedShipCount_DoubleDeck = 0;
	public uint PlacedShipCount_ThreeDeck = 0;
	public uint PlacedShipCount_FourDeck = 0;
	public uint PlacedShipCount_All => PlacedShipCount_SingleDeck + PlacedShipCount_DoubleDeck + PlacedShipCount_ThreeDeck + PlacedShipCount_FourDeck;

	public Board(string name, bool isPlayer)
	{
		this.Name = name;
		this.IsPlayer = isPlayer;

		Clear();
	}

	public uint ShipCount(ShipSize size, ShipState state)
	{
		uint count = 0;

		foreach (Ship ship in Ships.Values)
		{
			if (ship.Size == size && ship.State == state)
				count++;
		}
		return count;
	}
	public uint PlacedShipCount(ShipSize size)
	{
		switch (size)
		{
			case ShipSize.Single:	return PlacedShipCount_SingleDeck;
			case ShipSize.Double:	return PlacedShipCount_DoubleDeck;
			case ShipSize.Three:	return PlacedShipCount_ThreeDeck;
			case ShipSize.Four:		return PlacedShipCount_FourDeck;
		}
		Debug.Assert(false, "Unknown ShipSize");
		return 0;
	}
	public uint NextPlacedShipId(ShipSize size)
	{
		switch (size)
		{
			case ShipSize.Single:	return PlacedShipCount_SingleDeck;
			case ShipSize.Double:	return PlacedShipCount_DoubleDeck + MaxShipCount_SingleDeck;
			case ShipSize.Three:	return PlacedShipCount_ThreeDeck + MaxShipCount_SingleDeck + MaxShipCount_DoubleDeck;
			case ShipSize.Four:		return PlacedShipCount_FourDeck + MaxShipCount_SingleDeck + MaxShipCount_DoubleDeck + MaxShipCount_ThreeDeck;
		}
		Debug.Assert(false, "Unknown ShipSize");
		return 0;
	}

	public Coordinate MouseToCellCoords(Coordinate mouseCoords)
	{
		// TODO: Account for board position in Console window
		int boardLocalMouseX = (int)mouseCoords.X - (int)Drawer.LeftBarSize;
		int boardLocalMouseY = (int)mouseCoords.Y - (int)Drawer.TopBarSize;
		uint cellX = (uint)boardLocalMouseX / (Drawer.CellWidth - 1);
		uint cellY = (uint)boardLocalMouseY / (Drawer.CellHeight - 1);

		return new Coordinate(cellX, cellY);
	}
	public bool ValidCellCoords(Coordinate coords)
	{
		if ((int)coords.X < 0) return false;
		if ((int)coords.X >= Width) return false;
		if ((int)coords.Y < 0) return false;
		if ((int)coords.Y >= Height) return false;

		return true;
	}
	public bool MouseCoordsInsideBoard(Coordinate coords)
	{
		// TODO: Account for board position in Console window
		if ((int)coords.X < (int)Drawer.LeftBarSize) return false;
		if ((int)coords.X > (int)(Drawer.LeftBarSize + Width * (Drawer.CellWidth - 1) - 1)) return false;
		if ((int)coords.Y < (int)Drawer.TopBarSize) return false;
		if ((int)coords.Y > (int)(Drawer.TopBarSize + Height * (Drawer.CellHeight - 1) - 1)) return false;

		return true;
	}

	public void SetShip(Coordinate coords, uint id)
	{
		Cells[coords].ShipId = id;
	}
	public void RemoveAllShips()
	{
		foreach (var (_, cell) in Cells)
			cell.ShipId = null;

		Ships.Clear();

		for (uint i = 0; i < MaxShipCount_SingleDeck; i++)
		{
			uint id = (uint)Ships.Count;
			Ships[id] = new Ship(id, ShipSize.Single);
		}
		for (uint i = 0; i < MaxShipCount_DoubleDeck; i++)
		{
			uint id = (uint)Ships.Count;
			Ships[id] = new Ship(id, ShipSize.Double);
		}
		for (uint i = 0; i < MaxShipCount_ThreeDeck; i++)
		{
			uint id = (uint)Ships.Count;
			Ships[id] = new Ship(id, ShipSize.Three);
		}
		for (uint i = 0; i < MaxShipCount_FourDeck; i++)
		{
			uint id = (uint)Ships.Count;
			Ships[id] = new Ship(id, ShipSize.Four);
		}
	}

	public void SetGhostShip(Coordinate coords, uint id, bool shipValid)
	{
		GhostCells[coords].ShipId = id;

		Ship ship = GhostShips[id];
		if (!shipValid)
			ship.State = ShipState.Destroyed;
	}
	public void RemoveAllGhostShips()
	{
		foreach (var (_, cell) in GhostCells)
			cell.ShipId = null;

		GhostShips.Clear();

		for (uint i = 0; i < MaxShipCount_SingleDeck; i++)
		{
			uint id = (uint)GhostShips.Count;
			GhostShips[id] = new Ship(id, ShipSize.Single);
		}
		for (uint i = 0; i < MaxShipCount_DoubleDeck; i++)
		{
			uint id = (uint)GhostShips.Count;
			GhostShips[id] = new Ship(id, ShipSize.Double);
		}
		for (uint i = 0; i < MaxShipCount_ThreeDeck; i++)
		{
			uint id = (uint)GhostShips.Count;
			GhostShips[id] = new Ship(id, ShipSize.Three);
		}
		for (uint i = 0; i < MaxShipCount_FourDeck; i++)
		{
			uint id = (uint)GhostShips.Count;
			GhostShips[id] = new Ship(id, ShipSize.Four);
		}
	}

	public FireResponse Fire(Coordinate coords)
	{
		if (!Cells.TryGetValue(coords, out Cell? firedCell))
			return FireResponse.InvalidPosition;

		// Cell is already been fired
		if (firedCell.State != CellState.Normal)
			return FireResponse.AlreadyHit;

		// Cell was empty
		if (firedCell.ShipId == null)
		{
			firedCell.State = CellState.Miss;
			return FireResponse.Miss;
		}

		// Ship was hit
		firedCell.State = CellState.Hit;
		foreach (var (_, cell) in Cells)
		{
			if (cell.ShipId == null) continue;

			if (cell.ShipId == firedCell.ShipId && cell.State == CellState.Normal)
				return FireResponse.Hit;
		}

		// Ship was destroyed
		foreach (var (_, cell) in Cells)
		{
			if (cell.ShipId == null) continue;
			if (cell.ShipId != firedCell.ShipId) continue;

			Ships[cell.ShipId.Value].State = ShipState.Destroyed;
		}
		return FireResponse.Destroyed;
	}

	public void Clear()
	{
		Cells.Clear();
		Ships.Clear();
		GhostCells.Clear();
		GhostShips.Clear();

		for (uint y = 0; y < Board.Height; y++)
		{
			for (uint x = 0; x < Board.Width; x++)
				Cells[new Coordinate(x, y)] = new Cell();
		}
		for (uint y = 0; y < Board.Height; y++)
		{
			for (uint x = 0; x < Board.Width; x++)
				GhostCells[new Coordinate(x, y)] = new Cell();
		}

		RemoveAllShips();
		RemoveAllGhostShips();
	}
}
