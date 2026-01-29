using System.Diagnostics;
using System.Text;

namespace ConsoleSeaBattle.Networking;

public enum ServerPackets
{
	welcome = 1,
	spawnPlayer, removePlayer,

	player_Shot,
}
public enum ClientPackets
{
	welcomeReceived = 1,
	player_Shot,
}

public class Packet : IDisposable
{
	private List<byte> m_Buffer;
	private byte[]? m_ReadableBuffer;
	private int m_ReadPos;

	public Packet()
	{
		m_Buffer = new List<byte>();
		m_ReadPos = 0;
	}

	public Packet(int _id)
	{
		m_Buffer = new List<byte>();
		m_ReadPos = 0;

		Write(_id);
	}

	public Packet(byte[] _data)
	{
		m_Buffer = new List<byte>();
		m_ReadPos = 0;

		SetBytes(_data);
	}

	public void SetBytes(byte[] _data)
	{
		Write(_data);
		m_ReadableBuffer = m_Buffer.ToArray();
	}

	public void WriteLength()
	{
		m_Buffer.InsertRange(0, BitConverter.GetBytes(m_Buffer.Count));
	}

	public void InsertInt(int _value)
	{
		m_Buffer.InsertRange(0, BitConverter.GetBytes(_value));
	}

	public byte[] ToArray()
	{
		m_ReadableBuffer = m_Buffer.ToArray();
		return m_ReadableBuffer;
	}

	public int Length()
	{
		return m_Buffer.Count;
	}

	public int UnreadLength()
	{
		return Length() - m_ReadPos;
	}

	public void Reset(bool _shouldReset = true)
	{
		if (_shouldReset)
		{
			m_Buffer.Clear();
			m_ReadableBuffer = null;
			m_ReadPos = 0;
		}
		else
		{
			m_ReadPos -= 4;
		}
	}

	public void Write(byte _value)
	{
		m_Buffer.Add(_value);
	}
	public void Write(byte[] _value)
	{
		m_Buffer.AddRange(_value);
	}
	public void Write(short _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(int _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(uint _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(long _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(float _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(bool _value)
	{
		m_Buffer.AddRange(BitConverter.GetBytes(_value));
	}
	public void Write(string _value)
	{
		Write(_value.Length);
		m_Buffer.AddRange(Encoding.ASCII.GetBytes(_value));
	}
	public void Write(SendType _value)
	{
		Write((int)_value);
	}

	public void Write(Board _value)
	{
		foreach (Cell cell in _value.Cells.Values)
		{
			Write(cell.ShipId ?? uint.MaxValue);
			Write((int)cell.State);
		}
	}

	public byte ReadByte(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			byte _value = m_ReadableBuffer[m_ReadPos];
			if (_moveReadPos)
			{
				m_ReadPos += 1;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'byte'!");
		}
	}

	public byte[] ReadBytes(int _length, bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			byte[] _value = m_Buffer.GetRange(m_ReadPos, _length).ToArray();
			if (_moveReadPos)
			{
				m_ReadPos += _length;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'byte[]'!");
		}
	}

	public short ReadShort(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			short _value = BitConverter.ToInt16(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 2;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'short'!");
		}
	}

	public int ReadInt(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			int _value = BitConverter.ToInt32(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 4;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'int'!");
		}
	}

	public uint ReadUInt(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			uint _value = BitConverter.ToUInt32(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 4;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'uint'!");
		}
	}

	public long ReadLong(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			long _value = BitConverter.ToInt64(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 8;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'long'!");
		}
	}

	public float ReadFloat(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			float _value = BitConverter.ToSingle(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 4;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'float'!");
		}
	}

	public bool ReadBool(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos)
		{
			Debug.Assert(m_ReadableBuffer != null);

			bool _value = BitConverter.ToBoolean(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 1;
			}
			return _value;
		}
		else
		{
			throw new Exception("Could not read value of type 'bool'!");
		}
	}

	public string ReadString(bool _moveReadPos = true)
	{
		try
		{
			Debug.Assert(m_ReadableBuffer != null);

			int _length = ReadInt();
			string _value = Encoding.ASCII.GetString(m_ReadableBuffer, m_ReadPos, _length);
			if (_moveReadPos && _value.Length > 0)
			{
				m_ReadPos += _length;
			}
			return _value;
		}
		catch
		{
			throw new Exception("Could not read value of type 'string'!");
		}
	}

	public SendType ReadSendType(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos + 3) // Need at least 4 bytes left
		{
			Debug.Assert(m_ReadableBuffer != null);

			int intValue = BitConverter.ToInt32(m_ReadableBuffer, m_ReadPos);
			if (_moveReadPos)
			{
				m_ReadPos += 4;
			}

			if (!Enum.IsDefined(typeof(SendType), intValue))
			{
				throw new Exception($"Invalid SendType value received: {intValue}");
			}
			return (SendType)intValue;
		}
		else
		{
			throw new Exception("Could not read SendType: not enough data in packet");
		}
	}

	public Board ReadBoard(bool _moveReadPos = true)
	{
		if (m_Buffer.Count > m_ReadPos + 3) // Need at least 4 bytes left
		{
			Debug.Assert(m_ReadableBuffer != null);

			Board board = new("", false);
			foreach (var (_, cell) in board.Cells)
			{
				uint shipId = ReadUInt();
				if (shipId != uint.MaxValue)
					cell.ShipId = shipId;

				cell.State = (CellState)ReadInt();
			}

			if (_moveReadPos)
			{
				m_ReadPos += Cell.SizeOf * (int)(Board.Width * Board.Height);
			}

			return board;
		}
		else
		{
			throw new Exception("Could not read Board: not enough data in packet");
		}
	}

	private bool disposed = false;

	protected virtual void Dispose(bool _disposing)
	{
		if (!disposed)
		{
			if (_disposing)
			{
				m_Buffer.Clear();
				m_ReadableBuffer = null;
				m_ReadPos = 0;
			}

			disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}
}