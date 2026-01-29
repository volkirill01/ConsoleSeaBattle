using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace ConsoleSeaBattle.Networking;

public class Server
{
	public static int MaxPlayers { get; private set; }
	public static int Port { get; private set; }

	public static Dictionary<int, ServerClient> Clients { get; private set; } = new();
	public delegate void PacketHandler(int fromClient, Packet packet);
	public static Dictionary<int, PacketHandler> PacketHandlers = new();

	private static TcpListener? m_TcpListener;
	private static UdpClient? m_UdpListener;

	public static void Start(int maxPlayers, int port)
	{
		MaxPlayers = maxPlayers;
		Port = port;

		InitializeServerData();

		m_TcpListener = new TcpListener(IPAddress.Any, Port);
		m_TcpListener.Start();
		m_TcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);

		m_UdpListener = new UdpClient(Port);
		m_UdpListener.BeginReceive(UDPReceiveCallback, null);

#if NETWORK_LOGGING
		Console.WriteLine($"[Server] Server started on {Port}");
#endif
	}
	public static void Stop()
	{
		if (m_TcpListener == null && m_UdpListener == null && Clients.Count == 0)
			return;

#if NETWORK_LOGGING
		Console.WriteLine("[Server] Stopping...");
#endif

		m_TcpListener?.Stop();
		m_TcpListener = null;

		m_UdpListener?.Close();
		m_UdpListener = null;

		Clients.Clear();

		MaxPlayers = 0;
		Port = 0;
	}

	#region Packets
	public static void WelcomeReceived(int fromClient, Packet packet)
	{
		string username = packet.ReadString();
		Board board = packet.ReadBoard();
		board.Name = username;
		board.IsPlayer = fromClient == Client.Instance!.Id;

		// Store on client
		ServerClient client = Clients[fromClient];
		client.Username = username;
		client.Board = board;

#if NETWORK_LOGGING
		Console.WriteLine($"[Server] Received welcome from client {fromClient}: {username}");
#endif

		client.SendIntoGame();
	}

	public static void Player_Shot(int fromClient, Packet packet)
	{
		int targetId = packet.ReadInt();
		Coordinate coords = new(packet.ReadUInt(), packet.ReadUInt());

		Player_Shot_Send(targetId, coords);
	}
	#endregion

	private static void SendTCPData(int toClient, Packet packet)
	{
		packet.WriteLength();
		Clients[toClient].Tcp.SendData(packet);
	}
	private static void SendTCPDataToAll(Packet packet)
	{
		packet.WriteLength();
		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (!Clients.ContainsKey(i) || Clients[i].Tcp.Socket == null) continue;

			Clients[i].Tcp.SendData(packet);
		}
	}
	private static void SendTCPDataToAll(int exceptClient, Packet packet)
	{
		packet.WriteLength();
		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (i == exceptClient || !Clients.ContainsKey(i) || Clients[i].Tcp.Socket == null) continue;

			Clients[i].Tcp.SendData(packet);
		}
	}

	private static void SendUDPData(int toClient, Packet packet)
	{
		packet.WriteLength();
		Clients[toClient].Udp.SendData(packet);
	}
	private static void SendUDPDataToAll(Packet packet)
	{
		packet.WriteLength();
		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (!Clients.ContainsKey(i) || Clients[i].Tcp.Socket == null) continue;

			Clients[i].Udp.SendData(packet);
		}
	}
	private static void SendUDPDataToAll(int exceptClient, Packet packet)
	{
		packet.WriteLength();
		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (i == exceptClient || !Clients.ContainsKey(i) || Clients[i].Tcp.Socket == null) continue;

			Clients[i].Udp.SendData(packet);
		}
	}

	private static void TCPConnectCallback(IAsyncResult result)
	{
		if (m_TcpListener == null) return;

		TcpClient client = m_TcpListener.EndAcceptTcpClient(result);
		m_TcpListener.BeginAcceptTcpClient(new AsyncCallback(TCPConnectCallback), null);
#if NETWORK_LOGGING
		Console.WriteLine($"[Server] Incoming connection from {client.Client.RemoteEndPoint}...");
#endif

		for (int i = 1; i <= MaxPlayers; i++)
		{
			if (Clients[i].Tcp.Socket == null)
			{
				Clients[i].Tcp.Connect(client);
				return;
			}
		}

#if NETWORK_LOGGING
		Console.Error.WriteLine($"[Server] {client.Client.RemoteEndPoint} failed to connect: Server full!");
#endif
	}

	#region Packets
	public static void Welcome_Send(int toClient)
	{
		using (Packet packet = new((int)ServerPackets.welcome))
		{
			packet.Write(toClient);

			SendTCPData(toClient, packet);
		}
	}

	public static void SpawnPlayer_Send(int toClient, int playerId)
	{
		using (Packet packet = new((int)ServerPackets.spawnPlayer))
		{
			packet.Write(playerId);
			packet.Write(Clients[playerId].Username);
			packet.Write(Clients[playerId].Board!);

			SendTCPData(toClient, packet);
		}
	}
	public static void RemovePlayer_Send(int playerId)
	{
		using (Packet packet = new((int)ServerPackets.removePlayer))
		{
			packet.Write(playerId);

			SendTCPDataToAll(packet);
		}
	}

	public static void Player_Shot_Send(int targetId, Coordinate coords)
	{
		using (Packet packet = new((int)ServerPackets.player_Shot))
		{
			packet.Write(targetId);
			packet.Write(coords.X);
			packet.Write(coords.Y);

			SendTCPDataToAll(packet);
		}
	}
	#endregion

	private static void RouteAndSend(Packet originalPacket, int fromClient)
	{
		// Clone packet to avoid modifying original
		using (Packet packet = new(originalPacket.ToArray()))
		{
			int packetId = packet.ReadInt(); // Already read in handler, but for general
			SendType sendType = packet.ReadSendType();

			// Strip SendType (and ID if present) before forwarding
			int targetOrExceptId = -1;
			if (sendType == SendType.ToClient || sendType == SendType.BroadcastExcept)
			{
				targetOrExceptId = packet.ReadInt();
			}

			// Recreate forward packet without SendType/ID
			using (Packet forwardPacket = new(packetId))
			{
				forwardPacket.Write(packet.ReadBytes(packet.UnreadLength()));

				switch (sendType)
				{
					case SendType.ToServer:
					{
						// Already handled, no forward
						break;
					}
					case SendType.ToClient:
					{
						if (targetOrExceptId > 0 && Clients.ContainsKey(targetOrExceptId))
							SendTCPData(targetOrExceptId, forwardPacket);

						break;
					}
					case SendType.Broadcast:
					{
						SendTCPDataToAll(forwardPacket);
						break;
					}
					case SendType.BroadcastExcept:
					{
						SendTCPDataToAll(targetOrExceptId, forwardPacket);
						break;
					}
				}
			}
		}
	}

	private static void UDPReceiveCallback(IAsyncResult result)
	{
		if (m_UdpListener == null) return;

		try
		{
			IPEndPoint clientEndPoint = new(IPAddress.Any, 0);
			byte[] data = m_UdpListener.EndReceive(result, ref clientEndPoint!);
			m_UdpListener.BeginReceive(UDPReceiveCallback, null);

			if (data.Length < 4)
			{
				// TODO: Handle error
				return;
			}

			using (Packet packet = new(data))
			{
				int clientId = packet.ReadInt();

				if (clientId == 0)
				{
					// TODO: Handle error
					return;
				}

				if (Clients[clientId].Udp.EndPoint == null)
				{
					Clients[clientId].Udp.Connect(clientEndPoint);
					return;
				}

				if (Clients[clientId].Udp.EndPoint!.ToString() != clientEndPoint.ToString())
				{
					// TODO: Handle error
					return;
				}

				Clients[clientId].Udp.HandleData(packet);
			}
		}
#if NETWORK_LOGGING
		catch (Exception ex)
		{
			Console.Error.WriteLine($"[Server] Error receiving UDP data: {ex}");
#else
		catch (Exception)
		{
#endif
		}
	}

	public static void SendUDPData(IPEndPoint clientEndPoint, Packet packet)
	{
		try
		{
			if (clientEndPoint != null)
			{
				Debug.Assert(m_UdpListener != null);
				m_UdpListener.BeginSend(packet.ToArray(), packet.Length(), clientEndPoint, null, null);
			}
		}
#if NETWORK_LOGGING
		catch (Exception ex)
		{
			Console.Error.WriteLine($"[Server] Error sending data to {clientEndPoint} via UDP: {ex}");
#else
		catch (Exception)
		{
#endif
		}
	}

	private static void InitializeServerData()
	{
		for (int i = 1; i <= MaxPlayers; i++)
		{
			Clients.Add(i, new ServerClient(i));
		}

		PacketHandlers = new()
		{
			{ (int)ClientPackets.welcomeReceived, WelcomeReceived },
			{ (int)ClientPackets.player_Shot, Player_Shot },
		};
	}
}
