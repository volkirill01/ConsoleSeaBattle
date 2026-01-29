using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace ConsoleSeaBattle;

public enum KeyCode : ushort
{
	// Mouse & control keys (often used in low-level input)
	LButton = 0x01,     // Left mouse button
	RButton = 0x02,     // Right mouse button
	Cancel = 0x03,     // Control-break processing
	MButton = 0x04,     // Middle mouse button (three-button mouse)
	XButton1 = 0x05,     // X1 mouse button
	XButton2 = 0x06,     // X2 mouse button

	// 0x07 – reserved

	Back = 0x08,     // BACKSPACE key
	Tab = 0x09,     // TAB key

	// 0x0A–0x0B – reserved

	Clear = 0x0C,     // CLEAR key
	Return = 0x0D,     // ENTER key

	// 0x0E–0x0F – unassigned

	Shift = 0x10,     // SHIFT key (either side)
	Control = 0x11,     // CTRL key (either side)
	Menu = 0x12,     // ALT key (either side)
	Pause = 0x13,     // PAUSE key
	Capital = 0x14,     // CAPS LOCK key

	// IME keys (Asian languages)
	Kana = 0x15,     // IME Kana mode
	Hangul = 0x15,     // IME Hangul mode (alias)
	ImeOn = 0x16,
	Junja = 0x17,
	Final = 0x18,
	Hanja = 0x19,     // IME Hanja mode
	Kanji = 0x19,     // IME Kanji mode (alias)
	ImeOff = 0x1A,
	Escape = 0x1B,     // ESC key
	Convert = 0x1C,     // IME convert
	NonConvert = 0x1D,     // IME nonconvert
	Accept = 0x1E,     // IME accept / Enter
	ModeChange = 0x1F,     // IME mode change request

	Space = 0x20,     // SPACEBAR
	Prior = 0x21,     // PAGE UP key
	Next = 0x22,     // PAGE DOWN key
	End = 0x23,     // END key
	Home = 0x24,     // HOME key
	Left = 0x25,     // LEFT ARROW key
	Up = 0x26,     // UP ARROW key
	Right = 0x27,     // RIGHT ARROW key
	Down = 0x28,     // DOWN ARROW key
	Select = 0x29,     // SELECT key
	Print = 0x2A,     // PRINT key (old)
	Execute = 0x2B,     // EXECUTE key
	Snapshot = 0x2C,     // PRINT SCREEN key
	Insert = 0x2D,     // INS key
	Delete = 0x2E,     // DEL key
	Help = 0x2F,     // HELP key

	// 0–9 keys
	D0 = 0x30,
	D1 = 0x31,
	D2 = 0x32,
	D3 = 0x33,
	D4 = 0x34,
	D5 = 0x35,
	D6 = 0x36,
	D7 = 0x37,
	D8 = 0x38,
	D9 = 0x39,

	// 0x3A–0x40 – undefined

	// A–Z keys
	A = 0x41,
	B = 0x42,
	C = 0x43,
	D = 0x44,
	E = 0x45,
	F = 0x46,
	G = 0x47,
	H = 0x48,
	I = 0x49,
	J = 0x4A,
	K = 0x4B,
	L = 0x4C,
	M = 0x4D,
	N = 0x4E,
	O = 0x4F,
	P = 0x50,
	Q = 0x51,
	R = 0x52,
	S = 0x53,
	T = 0x54,
	U = 0x55,
	V = 0x56,
	W = 0x57,
	X = 0x58,
	Y = 0x59,
	Z = 0x5A,

	LWin = 0x5B,     // Left Windows logo key
	RWin = 0x5C,     // Right Windows logo key
	Apps = 0x5D,     // Applications key (context menu)
					 // 0x5E        – reserved
	Sleep = 0x5F,     // Computer Sleep key

	// Numpad
	Numpad0 = 0x60,
	Numpad1 = 0x61,
	Numpad2 = 0x62,
	Numpad3 = 0x63,
	Numpad4 = 0x64,
	Numpad5 = 0x65,
	Numpad6 = 0x66,
	Numpad7 = 0x67,
	Numpad8 = 0x68,
	Numpad9 = 0x69,
	Multiply = 0x6A,     // Multiply key (*)
	Add = 0x6B,     // Add key (+)
	Separator = 0x6C,     // Separator key
	Subtract = 0x6D,     // Subtract key (-)
	Decimal = 0x6E,     // Decimal key (.)
	Divide = 0x6F,     // Divide key (/)

	// Function keys
	F1 = 0x70,
	F2 = 0x71,
	F3 = 0x72,
	F4 = 0x73,
	F5 = 0x74,
	F6 = 0x75,
	F7 = 0x76,
	F8 = 0x77,
	F9 = 0x78,
	F10 = 0x79,
	F11 = 0x7A,
	F12 = 0x7B,
	F13 = 0x7C,
	F14 = 0x7D,
	F15 = 0x7E,
	F16 = 0x7F,
	F17 = 0x80,
	F18 = 0x81,
	F19 = 0x82,
	F20 = 0x83,
	F21 = 0x84,
	F22 = 0x85,
	F23 = 0x86,
	F24 = 0x87,

	// 0x88–0x8F – reserved

	NumLock = 0x90,     // NUM LOCK key
	Scroll = 0x91,     // SCROLL LOCK key

	// 0x92–0x96 – OEM specific
	// 0x97–0x9F – unassigned

	LShift = 0xA0,     // Left SHIFT key
	RShift = 0xA1,     // Right SHIFT key
	LControl = 0xA2,     // Left CONTROL key
	RControl = 0xA3,     // Right CONTROL key
	LMenu = 0xA4,     // Left MENU key (Alt)
	RMenu = 0xA5,     // Right MENU key (Alt Gr)

	// Browser & multimedia keys
	BrowserBack = 0xA6,
	BrowserForward = 0xA7,
	BrowserRefresh = 0xA8,
	BrowserStop = 0xA9,
	BrowserSearch = 0xAA,
	BrowserFavorites = 0xAB,
	BrowserHome = 0xAC,
	VolumeMute = 0xAD,
	VolumeDown = 0xAE,
	VolumeUp = 0xAF,
	MediaNextTrack = 0xB0,
	MediaPrevTrack = 0xB1,
	MediaStop = 0xB2,
	MediaPlayPause = 0xB3,
	LaunchMail = 0xB4,
	LaunchMediaSelect = 0xB5,
	LaunchApp1 = 0xB6,
	LaunchApp2 = 0xB7,

	// 0xB8–0xB9 – reserved

	// OEM keys (layout dependent)
	Oem1 = 0xBA,     // ;:   (US)   – varies
	OemPlus = 0xBB,     // =+ 
	OemComma = 0xBC,     // ,< 
	OemMinus = 0xBD,     // -_ 
	OemPeriod = 0xBE,     // .> 
	Oem2 = 0xBF,     // /?   (US)
	Oem3 = 0xC0,     // `~   (US)

	// 0xC1–0xC2 – reserved

	GamepadA = 0xC3,
	GamepadB = 0xC4,
	GamepadX = 0xC5,
	GamepadY = 0xC6,
	GamepadRightShoulder = 0xC7,
	GamepadLeftShoulder = 0xC8,
	GamepadLeftTrigger = 0xC9,
	GamepadRightTrigger = 0xCA,
	GamepadDPadUp = 0xCB,
	GamepadDPadDown = 0xCC,
	GamepadDPadLeft = 0xCD,
	GamepadDPadRight = 0xCE,
	GamepadMenu = 0xCF,
	GamepadView = 0xD0,
	GamepadLeftThumbstickButton = 0xD1,
	GamepadRightThumbstickButton = 0xD2,
	GamepadLeftThumbstickUp = 0xD3,
	GamepadLeftThumbstickDown = 0xD4,
	GamepadLeftThumbstickRight = 0xD5,
	GamepadLeftThumbstickLeft = 0xD6,
	GamepadRightThumbstickUp = 0xD7,
	GamepadRightThumbstickDown = 0xD8,
	GamepadRightThumbstickRight = 0xD9,
	GamepadRightThumbstickLeft = 0xDA,

	// More OEM keys (very layout-dependent)
	Oem4 = 0xDB,     // [{ 
	Oem5 = 0xDC,     // \| 
	Oem6 = 0xDD,     // ]} 
	Oem7 = 0xDE,     // '" 
	Oem8 = 0xDF,     // §± (misc)

	// 0xE0 – reserved / OEM specific
	OemAx = 0xE1,     // AX layout (Japan)
	Oem102 = 0xE2,     // < > | (European extra key)
	IcoHelp = 0xE3,     // Help key on ICO
	Ico00 = 0xE4,     // 00 key on ICO

	// Process key – used with IME
	ProcessKey = 0xE5,

	// More OEM / legacy
	IcoClear = 0xE6,
	Packet = 0xE7,     // Used to pass Unicode chars (non-keyboard input)

	OemReset = 0xE9,
	OemJump = 0xEA,
	OemPa1 = 0xEB,
	OemPa2 = 0xEC,
	OemPa3 = 0xED,
	OemWsCtrl = 0xEE,
	OemCuSel = 0xEF,
	OemAttn = 0xF0,
	OemFinish = 0xF1,
	OemCopy = 0xF2,
	OemAuto = 0xF3,
	OemEnlW = 0xF4,
	OemBackTab = 0xF5,

	Attn = 0xF6,     // Attn key
	Crsel = 0xF7,     // CrSel key
	Exsel = 0xF8,     // ExSel key
	EraseEof = 0xF9,
	Play = 0xFA,
	Zoom = 0xFB,
	NoName = 0xFC,
	Pa1 = 0xFD,
	OemClear = 0xFE
}

internal class CustomConsole
{
	#region Platform
	private const int MF_BYCOMMAND = 0x00000000;
	private const int SC_MINIMIZE = 0xF020;
	private const int SC_MAXIMIZE = 0xF030;
	private const int SC_SIZE = 0xF000;
	private const int STD_INPUT_HANDLE = -10;
	private const uint ENABLE_EXTENDED_FLAGS = 0x0080;
	private const uint ENABLE_QUICK_EDIT_MODE = 0x0040;
	private const uint ENABLE_MOUSE_INPUT = 0x0010;
	private const int STD_OUTPUT_HANDLE = -11;
	private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

	[DllImport("user32.dll")]
	internal static extern int DeleteMenu(IntPtr hMenu, int nPosition, int wFlags);
	[DllImport("user32.dll")]
	private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern IntPtr GetConsoleWindow();
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetStdHandle(int nStdHandle);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

	[DllImport("kernel32.dll")]
	private static extern bool ReadConsoleInput(IntPtr hConsoleInput, [Out] INPUT_RECORD[] lpBuffer, uint nLength, out uint lpNumberOfEventsRead);
	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint GetNumberOfConsoleInputEvents(IntPtr hConsoleInput, out uint lpcNumberOfEvents);

	const ushort KEY_EVENT = 0x0001;
	const ushort MOUSE_EVENT = 0x0002;

	const uint LEFT_BUTTON_PRESSED = 0x0001;
	const uint RIGHT_BUTTON_PRESSED = 0x0002;
	const uint MIDDLE_BUTTON_PRESSED = 0x0004;

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	struct INPUT_RECORD
	{
		[FieldOffset(0)] public ushort EventType;
		[FieldOffset(2)] public ushort Reserved;
		[FieldOffset(4)] public KEY_EVENT_RECORD KeyEvent;
		[FieldOffset(4)] public MOUSE_EVENT_RECORD MouseEvent;
	}

	[StructLayout(LayoutKind.Sequential)]
	struct KEY_EVENT_RECORD
	{
		[MarshalAs(UnmanagedType.Bool)]
		public bool bKeyDown;
		public ushort wRepeatCount;
		public ushort wVirtualKeyCode;
		public ushort wVirtualScanCode;
		public char UnicodeChar;
		public uint dwControlKeyState;
	}

	[StructLayout(LayoutKind.Sequential)]
	struct MOUSE_EVENT_RECORD
	{
		public COORD dwMousePosition;
		public uint dwButtonState;
		public uint dwControlKeyState;
		public uint dwEventFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	struct COORD
	{
		public short X;
		public short Y;
	}

	static INPUT_RECORD[] records = new INPUT_RECORD[128];
	static COORD lastMousePos = new COORD();
	static uint lastButtonState = 0;
	#endregion

	private static StringBuilder m_SB = new();

	public static bool AutoFlush = false;

	private static (uint, uint) m_CursorPos = (0, 0);

	public static string Title
	{
		get => System.Console.Title;
		set => System.Console.Title = value;
	}
	public static bool CursorVisible
	{
		get => System.Console.CursorVisible;
		set => System.Console.CursorVisible = value;
	}

	public static uint CursorPositionX
	{
		get => m_CursorPos.Item1;
		set
		{
			m_CursorPos.Item1 = value;
			m_SB.Append($"\e[{m_CursorPos.Item2};{m_CursorPos.Item1}H");
		}
	}
	public static uint CursorPositionY
	{
		get => m_CursorPos.Item2;
		set
		{
			m_CursorPos.Item2 = value;
			m_SB.Append($"\e[{m_CursorPos.Item2};{m_CursorPos.Item1}H");
		}
	}
	public static (uint, uint) CursorPosition
	{
		get => m_CursorPos;
		set
		{
			m_CursorPos = value;
			m_SB.Append($"\e[{value.Item2};{value.Item1}H");
		}
	}

	public static uint WindowWidth
	{
		get => (uint)System.Console.WindowWidth;
		set
		{
			System.Console.WindowWidth = (int)value;
			System.Console.BufferWidth = System.Console.WindowWidth;
		}
	}
	public static uint WindowHeight
	{
		get => (uint)System.Console.WindowHeight;
		set
		{
			System.Console.WindowHeight = (int)value;
			System.Console.BufferHeight = System.Console.WindowHeight;
		}
	}

	public static bool Resizable
	{
		set
		{
			IntPtr handle = GetConsoleWindow();

			Debug.Assert(handle != IntPtr.Zero, "Failed to get console window handle");

			if (value)
			{
				GetSystemMenu(handle, bRevert: true);
			}
			else
			{
				IntPtr sysMenu = GetSystemMenu(handle, bRevert: false);
				if (sysMenu == IntPtr.Zero)
				{
					Debug.Fail("GetSystemMenu failed");
					return;
				}

				DeleteMenu(sysMenu, SC_MINIMIZE, MF_BYCOMMAND);
				DeleteMenu(sysMenu, SC_MAXIMIZE, MF_BYCOMMAND);
				DeleteMenu(sysMenu, SC_SIZE, MF_BYCOMMAND);
			}
		}
	}
	public static bool MouseInput
	{
		set
		{
			IntPtr handle = GetStdHandle(STD_INPUT_HANDLE);
			uint mode = 0;

			Debug.Assert(handle != IntPtr.Zero, "Failed to get console input handle");

			Debug.Assert(GetConsoleMode(handle, out mode), "Failed to get console mode");

			mode |= ENABLE_EXTENDED_FLAGS;
			mode |= ENABLE_MOUSE_INPUT;
			if (value)
				mode |= ENABLE_QUICK_EDIT_MODE;
			else
				mode &= ~ENABLE_QUICK_EDIT_MODE;

			Debug.Assert(SetConsoleMode(handle, mode), "Failed to set console mode");
		}
	}

	internal static (int mouseX, int mouseY, KeyCode[] presedKeys, bool[] mouseButtonStates) ReadInput()
	{
		IntPtr handle = GetStdHandle(STD_INPUT_HANDLE);
		if (handle == IntPtr.Zero) return (-1, -1, [], new bool[3]);

		if (GetNumberOfConsoleInputEvents(handle, out uint numEvents) == 0 || numEvents == 0)
			return (-1, -1, [], new bool[3]);

		if (!ReadConsoleInput(handle, records, 128, out uint read))
			return (-1, -1, [], new bool[3]);

		List<KeyCode> pressedKeysList = new();
		bool[] pressedButtons = new bool[3]; // 0: left, 1: right, 2: middle
		bool hasInput = false;

		for (int i = 0; i < read; i++)
		{
			if (records[i].EventType == MOUSE_EVENT)
			{
				var mouse = records[i].MouseEvent;
				// Update position on any mouse event
				if (mouse.dwMousePosition.X != lastMousePos.X || mouse.dwMousePosition.Y != lastMousePos.Y)
				{
					lastMousePos = mouse.dwMousePosition;
					hasInput = true;
				}

				// Handle button state changes
				if (mouse.dwEventFlags == 0) // Button press/release event
				{
					uint currentState = mouse.dwButtonState;
					uint newlyPressed = currentState & ~lastButtonState;

					if ((newlyPressed & LEFT_BUTTON_PRESSED) != 0) pressedButtons[0] = true;
					if ((newlyPressed & RIGHT_BUTTON_PRESSED) != 0) pressedButtons[1] = true;
					if ((newlyPressed & MIDDLE_BUTTON_PRESSED) != 0) pressedButtons[2] = true;

					if (newlyPressed != 0) hasInput = true;

					lastButtonState = currentState;
				}
			}
			else if (records[i].EventType == KEY_EVENT)
			{
				var key = records[i].KeyEvent;
				if (key.bKeyDown) // Only key down events
				{
					pressedKeysList.Add((KeyCode)key.wVirtualScanCode);
					hasInput = true;
				}
			}
		}

		int x = lastMousePos.X;
		int y = lastMousePos.Y;

		if (hasInput || pressedKeysList.Count > 0 || pressedButtons.Any(x => x))
			return (x, y, pressedKeysList.ToArray(), pressedButtons);

		return (x, y, [], new bool[3]);
	}

	public static void Setup()
	{
		System.Console.SetCursorPosition(0, 0);
		System.Console.BufferWidth = System.Console.WindowWidth;
		System.Console.BufferHeight = System.Console.WindowHeight;

		System.Console.OutputEncoding = Encoding.UTF8;

		// Enable ANSI/VT processing
		{
			IntPtr handle = GetStdHandle(STD_OUTPUT_HANDLE);
			if (handle != IntPtr.Zero)
			{
				if (GetConsoleMode(handle, out uint mode))
				{
					mode |= ENABLE_VIRTUAL_TERMINAL_PROCESSING;
					SetConsoleMode(handle, mode);
				}
			}
		}
	}

	public static void Write(string fmt, params object[] args)
	{
		m_SB.Append(string.Format(fmt, args));
		if (AutoFlush)
			Flush();
	}
	public static void WriteLine(string fmt, params object[] args)
	{
		m_SB.Append(string.Format(fmt + '\n', args));
		if (AutoFlush)
			Flush();
	}

	public static void Flush()
	{
		System.Console.Write(m_SB.ToString());
		m_SB.Clear();
	}
	public static void Clear()
	{
		System.Console.Write("\e[H\e[2J");
		m_SB.Clear();
	}
}
