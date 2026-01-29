using System.Diagnostics;

namespace ConsoleSeaBattle;

public enum ShipSize
{
	Single,
	Double,
	Three,
	Four,
}
public enum ShipState
{
	Normal,
	Destroyed,
}

public class Ship
{
	public uint Id;
	public ShipSize Size;
	public ShipState State = ShipState.Normal;

	public Ship(uint id, ShipSize size)
	{
		this.Id = id;
		this.Size = size;
	}

	public static uint ShipSizeToInt(ShipSize shipSize)
	{
		switch (shipSize)
		{
			case ShipSize.Single:	return 1;
			case ShipSize.Double:	return 2;
			case ShipSize.Three:	return 3;
			case ShipSize.Four:		return 4;
		}
		Debug.Assert(false, "Unknown ShipSize");
		return 0;
	}
	public static string ShipStateToColorString(ShipState state, bool isPlayerBoard, bool isGhost)
	{
		switch (state)
		{
			case ShipState.Normal:
			{
				if (isGhost) return $"\e[48;2;{/*R*/ 146};{/*G*/ 160};{/*B*/ 161}m";
				if (isPlayerBoard) return $"\e[48;2;{/*R*/ 16};{/*G*/ 80};{/*B*/ 119}m";

				return "";
			}
			case ShipState.Destroyed:
			{
				if (isGhost) return $"\e[48;2;{/*R*/ 255};{/*G*/ 0};{/*B*/ 0}m";

				return $"\e[48;2;{/*R*/ 184};{/*G*/ 43};{/*B*/ 11}m"; ;
			}
		}
		Debug.Assert(false, "Unknown ShipState");
		return "";
	}
}
