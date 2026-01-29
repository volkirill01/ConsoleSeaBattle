namespace ConsoleSeaBattle.Networking;

public enum SendType
{
	ToServer,          // Client -> Server only (processed on server, no forward)
	ToClient,          // Forward to specific client ID (write int targetId after SendType)
	Broadcast,         // Forward to all connected clients
	BroadcastExcept,   // Forward to all except a specific client ID (write int exceptId after SendType)
}