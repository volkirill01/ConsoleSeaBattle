using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace ConsoleSeaBattle.Networking;

public class Client
{
	public static Client? Instance;

	public static int DataBufferSize = 1024 * 4; // 4MB

	public string Ip = "127.0.0.1";
	public int Port = 26950;
	public int Id = 0;
	public string Name = "";
	public TCP Tcp;
	public UDP Udp;

	private bool m_IsTcpConnected = false;
	private bool m_IsUdpConnected = false;
	public bool IsConnected => m_IsTcpConnected && m_IsUdpConnected;

	private delegate void PacketHandler(Packet packet);
	private static Dictionary<int, PacketHandler> m_PacketHandlers = new();

	public Board? Board;

	public Client()
	{
		Instance = this;
		Name = $"Player {new Random().Next() / 1000}";

		this.Tcp = new();
		this.Udp = new();
		InitializePacketHandlers();
	}

	public void ConnectToServer(string ip, Board board)
	{
		Ip = ip;
		Board = board;
		Tcp.Connect(this);
	}

	#region Packets
	private static void Welcome(Packet packet)
	{
		int id = packet.ReadInt();
		Instance!.Id = id;
		Instance.Udp.Connect(((IPEndPoint)Instance.Tcp.Socket!.Client.LocalEndPoint!).Port);

		using (Packet welcomeReceivedPacket = new((int)ClientPackets.welcomeReceived))
		{
			WritePacketMetaData(welcomeReceivedPacket, SendType.ToServer);

			welcomeReceivedPacket.Write(Instance.Name);
			welcomeReceivedPacket.Write(Instance.Board!);
			Instance.SendTCPData(welcomeReceivedPacket);
		}
	}

	private static void SpawnPlayer(Packet packet)
	{
		int id = packet.ReadInt();
		string username = packet.ReadString();

		Board board = packet.ReadBoard();
		board.Name = username;
		board.IsPlayer = id == Client.Instance!.Id;
		GameManager.Instance!.SpawnPlayer(id, username, board);
	}
	private static void RemovePlayer(Packet packet)
	{
		int id = packet.ReadInt();

		GameManager.Instance!.RemovePlayer(id);
	}

	private static void Player_Shot(Packet packet)
	{
		int targetId = packet.ReadInt();
		Coordinate coords = new(packet.ReadUInt(), packet.ReadUInt());

		GameManager.Instance!.Players[targetId].Shot(coords);
	}
	#endregion

	private void SendTCPData(Packet packet)
	{
		packet.WriteLength();
		Tcp.SendData(packet);
	}

	public static void WritePacketMetaData(Packet packet, SendType sendType, int targetId = -1)
	{
		packet.Write(sendType);

		if (sendType == SendType.ToClient || sendType == SendType.BroadcastExcept)
		{
			if (targetId < 0) throw new Exception("Target/Except ID required");
			packet.Write(targetId);
		}
	}

	public void PlayerShot_Send(GamePlayer target, Coordinate coords)
	{
		using (Packet packet = new((int)ClientPackets.player_Shot))
		{
			WritePacketMetaData(packet, SendType.ToServer);

			packet.Write(target.Id);
			packet.Write(coords.X);
			packet.Write(coords.Y);

			SendTCPData(packet);
		}
	}

	private void InitializePacketHandlers()
	{
		m_PacketHandlers = new()
		{
			{ (int)ServerPackets.welcome, Welcome },
			{ (int)ServerPackets.spawnPlayer, SpawnPlayer },
			{ (int)ServerPackets.removePlayer, RemovePlayer },
			{ (int)ServerPackets.player_Shot, Player_Shot }
		};
	}

	public class TCP
	{
		public TcpClient? Socket;

		private NetworkStream? m_Stream;
		private Packet? m_ReceivedData;
		private byte[]? m_ReceiveBuffer;

		public void Connect(Client client)
		{
			Socket = new TcpClient
			{
				ReceiveBufferSize = DataBufferSize,
				SendBufferSize = DataBufferSize,
			};

			m_ReceiveBuffer = new byte[DataBufferSize];
			Socket.BeginConnect(client.Ip, client.Port, ConnectCallback, Socket);
		}

		private void ConnectCallback(IAsyncResult result)
		{
			Debug.Assert(Socket != null && m_ReceiveBuffer != null);

			try
			{
				Socket.EndConnect(result);

				if (!Socket.Connected)
					return;

				m_Stream = Socket.GetStream();

				m_ReceivedData = new();

				m_Stream.BeginRead(m_ReceiveBuffer, 0, DataBufferSize, ReceiveCallback, null);

				Instance!.m_IsTcpConnected = true;
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.Error.WriteLine($"[Client] Error connecting TCP: {ex}");
#else
			catch (Exception)
			{
#endif
				Instance!.m_IsTcpConnected = false;
				Disconnect();
			}
		}

		public void SendData(Packet packet)
		{
			try
			{
				if (Socket != null)
				{
					Debug.Assert(m_Stream != null);
					m_Stream.BeginWrite(packet.ToArray(), 0, packet.Length(), null, null);
				}
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.WriteLine($"[Client] Error sending data to server via TCP: {ex}");
#else
			catch (Exception)
			{
#endif
			}
		}

		private void ReceiveCallback(IAsyncResult result)
		{
			try
			{
				Debug.Assert(m_Stream != null && m_ReceiveBuffer != null && m_ReceivedData != null);

				int byteLength = m_Stream.EndRead(result);
				if (byteLength <= 0)
				{
					Instance!.Disconnect();
					return;
				}

				byte[] data = new byte[byteLength];
				Array.Copy(m_ReceiveBuffer, data, byteLength);

				m_ReceivedData.Reset(HandleData(data));
				m_Stream.BeginRead(m_ReceiveBuffer, 0, DataBufferSize, ReceiveCallback, null);
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.Error.WriteLine($"[Client] Error receiving TCP data: {ex}");
#else
			catch (Exception)
			{
#endif
				Disconnect();
			}
		}

		private bool HandleData(byte[] data)
		{
			Debug.Assert(m_ReceivedData != null);

			int packetLength = 0;

			m_ReceivedData.SetBytes(data);

			if (m_ReceivedData.UnreadLength() >= 4)
			{
				packetLength = m_ReceivedData.ReadInt();
				if (packetLength <= 0)
					return true;
			}

			while (packetLength > 0 && packetLength <= m_ReceivedData.UnreadLength())
			{
				byte[] packetBytes = m_ReceivedData.ReadBytes(packetLength);
				ThreadManager.ExecuteOnMainThread(() =>
				{
					using (Packet packet = new(packetBytes))
					{
						int packetId = packet.ReadInt();

						m_PacketHandlers[packetId](packet);
					}
				});

				packetLength = 0;
				if (m_ReceivedData.UnreadLength() >= 4)
				{
					packetLength = m_ReceivedData.ReadInt();
					if (packetLength <= 0)
						return true;
				}
			}
			if (packetLength <= 1)
				return true;

			return false;
		}

		private void Disconnect()
		{
			Debug.Assert(Instance != null);
			Instance.m_IsTcpConnected = false;
			Instance.Disconnect();

			m_Stream = null;
			m_ReceivedData = null;
			m_ReceiveBuffer = null;
			Socket = null;
		}
	}

	public class UDP
	{
		public UdpClient? Socket;
		public IPEndPoint? EndPoint;

		public UDP()
		{
			Debug.Assert(Instance != null);

			EndPoint = new(IPAddress.Parse(Instance.Ip), Instance.Port);
		}

		public void Connect(int localPort)
		{
			Debug.Assert(EndPoint != null);

			try
			{
				Socket = new(localPort);

				Socket.Connect(EndPoint);
				Socket.BeginReceive(ReceiveCallback, null);

				using (Packet packet = new())
				{
					SendData(packet);
				}

				Instance!.m_IsUdpConnected = true;
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.Error.WriteLine($"[Client] Error connecting UDP: {ex}");
#else
			catch (Exception)
			{
#endif
				Instance!.m_IsUdpConnected = false;
				Disconnect();
			}
		}

		public void SendData(Packet packet)
		{
			try
			{
				Debug.Assert(Instance != null);

				packet.InsertInt(Instance.Id);
				if (Socket != null)
				{
					Socket.BeginSend(packet.ToArray(), packet.Length(), null, null);
				}
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.Error.WriteLine($"[Client] Error sending data to server via UDP: {ex}");
#else
			catch (Exception)
			{
#endif
			}
		}

		private void ReceiveCallback(IAsyncResult result)
		{
			try
			{
				Debug.Assert(Socket != null);

				byte[] data = Socket.EndReceive(result, ref EndPoint!);
				Socket.BeginReceive(ReceiveCallback, null);

				if (data.Length < 4)
				{
					Debug.Assert(Instance != null);
					Instance.Disconnect();
					return;
				}

				HandleData(data);
			}
#if NETWORK_LOGGING
			catch (Exception ex)
			{
				Console.Error.WriteLine($"[Client] Error receiving data via UDP: {ex}");
#else
			catch (Exception)
			{
#endif
				Disconnect();
			}
		}

		private void HandleData(byte[] data)
		{
			using (Packet packet = new(data))
			{
				int packetLength = packet.ReadInt();
				data = packet.ReadBytes(packetLength);
			}

			ThreadManager.ExecuteOnMainThread(() =>
			{
				using (Packet packet = new(data))
				{
					int packetId = packet.ReadInt();
					m_PacketHandlers[packetId](packet);
				}
			});
		}

		private void Disconnect()
		{
			Debug.Assert(Instance != null);
			Instance.m_IsUdpConnected = false;
			Instance.Disconnect();

			EndPoint = null;
			Socket = null;
		}
	}

	public void Disconnect()
	{
		if (IsConnected)
		{
			m_IsTcpConnected = false;
			m_IsUdpConnected = false;

			Debug.Assert(Tcp.Socket != null);
			Debug.Assert(Udp.Socket != null);
			Tcp.Socket.Close();
			Udp.Socket.Close();

#if NETWORK_LOGGING
			Console.WriteLine("[Client] Disconnected from server");
#endif
		}
	}
}
