using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Threading;

public class Session_ME : ISession
{
	public class Sender
	{
		private List<Message> sendingMessage;

		public void AddMessage(Message message)
		{
		}

		public void run()
		{
		}
	}

	private class MessageCollector
	{
		public void run()
		{
		}

		private void getKey(Message message)
		{
		}

		private Message readMessage()
		{
			return null;
		}
	}

	protected static Session_ME instance;

	private static NetworkStream dataStream;

	private static BinaryReader dis;

	private static BinaryWriter dos;

	public static IMessageHandler messageHandler;

	private static TcpClient sc;

	public static bool connected;

	public static bool connecting;

	private static Sender sender;

	public static Thread initThread;

	public static Thread collectorThread;

	public static Thread sendThread;

	public static int sendByteCount;

	public static int recvByteCount;

	private static bool getKeyComplete;

	public static sbyte[] key;

	private static sbyte curR;

	private static sbyte curW;

	private static int timeConnected;

	public static string strRecvByteCount;

	public static bool isCancel;

	private string host;

	private int port;

	public static MyVector recieveMsg;

	public static Session_ME gI()
	{
		return null;
	}

	public bool isConnected()
	{
		return false;
	}

	public void setHandler(IMessageHandler msgHandler)
	{
	}

	public void connect(string host, int port)
	{
	}

	private void NetworkInit()
	{
	}

	public void doConnect(string host, int port)
	{
	}

	public void sendMessage(Message message)
	{
	}

	private static void doSendMessage(Message m)
	{
	}

	public static sbyte readKey(sbyte b)
	{
		return 0;
	}

	public static sbyte writeKey(sbyte b)
	{
		return 0;
	}

	public static void onRecieveMsg(Message msg)
	{
	}

	public static void update()
	{
	}

	public void close()
	{
	}

	private static void cleanNetwork()
	{
	}

	public static int currentTimeMillis()
	{
		return 0;
	}

	public static byte convertSbyteToByte(sbyte var)
	{
		return 0;
	}

	public static byte[] convertSbyteToByte(sbyte[] var)
	{
		return null;
	}
}
