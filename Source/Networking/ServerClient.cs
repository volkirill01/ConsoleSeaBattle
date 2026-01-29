using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace ConsoleSeaBattle.Networking;

public class ServerClient
{
	public static int DataBufferSize = 1024 * 4; // 4MB

	public int Id;
	public TCP Tcp;
	public UDP Udp;

	public string Username;
	public Board? Board;

	public ServerClient(int id)
	{
		this.Id = id;
		this.Tcp = new(this.Id);
		this.Udp = new(this.Id);

		this.Username = "<unknown>";
	}

	public class TCP
	{
		public TcpClient? Socket;

		private readonly int m_Id;
		private NetworkStream? m_Stream;
		private Packet? m_ReceivedData;
		private byte[]? m_ReceiveBuffer;

		public TCP(int id)
		{
			this.m_Id = id;
		}

		public void Connect(TcpClient socket)
		{
			Socket = socket;
			Socket.ReceiveBufferSize = DataBufferSize;
			Socket.SendBufferSize = DataBufferSize;

			m_Stream = Socket.GetStream();

			m_ReceivedData = new Packet();
			m_ReceiveBuffer = new byte[DataBufferSize];

			m_Stream.BeginRead(m_ReceiveBuffer, 0, DataBufferSize, ReceiveCallback, null);

			Server.Welcome_Send(m_Id);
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
				Console.Error.WriteLine($"[ServerClient] Error sending data to client {m_Id} via TCP: {ex}");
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
					Server.Clients[m_Id].Disconnect();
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
				Console.Error.WriteLine($"[ServerClient] Error receiving TCP data: {ex}");
#else
			catch (Exception)
			{
#endif
				Server.Clients[m_Id].Disconnect();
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

						SendType sendType = packet.ReadSendType();
						if (sendType != SendType.ToServer)
						{
#if NETWORK_LOGGING
							Console.WriteLine($"[Server] Ignoring packet with SendType {sendType} from client {m_Id} (only ToServer allowed)");
#endif
							return;
						}

						Server.PacketHandlers[packetId](m_Id, packet);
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

		public void Disconnect()
		{
			Debug.Assert(Socket != null);

			Socket.Close();
			m_Stream = null;
			m_ReceivedData = null;
			m_ReceiveBuffer = null;
			Socket = null;
		}
	}

	public class UDP
	{
		public IPEndPoint? EndPoint;

		private int m_Id;

		public UDP(int id)
		{
			this.m_Id = id;
		}

		public void Connect(IPEndPoint endPoint)
		{
			EndPoint = endPoint;
		}

		public void SendData(Packet packet)
		{
			Debug.Assert(EndPoint != null);

			Server.SendUDPData(EndPoint, packet);
		}

		public void HandleData(Packet packetData)
		{
			int packetLength = packetData.ReadInt();
			byte[] packetBytes = packetData.ReadBytes(packetLength);

			ThreadManager.ExecuteOnMainThread(() =>
			{
				using (Packet packet = new(packetBytes))
				{
					int packetId = packet.ReadInt();
					Server.PacketHandlers[packetId](m_Id, packet);
				}
			});
		}

		public void Disconnect()
		{
			EndPoint = null;
		}
	}

	public void SendIntoGame()
	{
		foreach (ServerClient client in Server.Clients.Values)
		{
			if (client.Board != null && client.Id != Id)
			{
				Server.SpawnPlayer_Send(Id, client.Id);
			}
		}

		foreach (ServerClient client in Server.Clients.Values)
		{
			if (client.Board != null)
			{
				Server.SpawnPlayer_Send(client.Id, Id);
			}
		}

#if NETWORK_LOGGING
		Console.WriteLine($"[Server] Sent player {Id} into game");
#endif
	}

	public void Disconnect()
	{
		Debug.Assert(Tcp.Socket != null);

#if NETWORK_LOGGING
		Console.WriteLine($"[ServerClient] {Tcp.Socket.Client.RemoteEndPoint} has disconnected");
#endif

		if (Id != 0)
		{
			Server.RemovePlayer_Send(Id);
			Id = 0;
		}

		Tcp.Disconnect();
		Udp.Disconnect();
	}
}
