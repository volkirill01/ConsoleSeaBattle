using System.Diagnostics;

namespace ConsoleSeaBattle;

public struct Coordinate
{
	public uint X;
	public uint Y;

	public Coordinate(uint x, uint y)
	{
		this.X = x;
		this.Y = y;
	}
}

public enum CellState
{
	Normal = 0,

	Hit,
	Miss,
}

public class Cell
{
	public uint? ShipId;
	public CellState State = CellState.Normal;
	public const int SizeOf = sizeof(uint) + sizeof(int);

	public Cell() { }
	public Cell(uint? shipId = null)
	{
		this.ShipId = shipId;
	}

	public static string CellStateToColorString(Cell cell, Ship? ship)
	{
		switch (cell.State)
		{
			case CellState.Normal:			return "\e[37m";

			case CellState.Hit:
			{
				if (ship != null && ship.State == ShipState.Destroyed)
					return $"\e[30m";

				return $"\e[38;2;{/*R*/ 255};{/*G*/ 0};{/*B*/ 0}m";
			}
			case CellState.Miss:			return $"\e[38;2;{/*R*/ 102};{/*G*/ 126};{/*B*/ 128}m";
		}
		Debug.Assert(false, "Unknown CellState");
		return "";
	}
	public static string CellStateToString(Cell cell)
	{
		switch (cell.State)
		{
			case CellState.Normal:			return " ";

			case CellState.Hit:				return "X";
			case CellState.Miss:			return "●"; // ●○·
		}
		Debug.Assert(false, "Unknown CellState");
		return "";
	}

}
