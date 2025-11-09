using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
       

        IPEndPoint ipep = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 2008);
        Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        server.Bind(ipep);

        Console.WriteLine("=== Server đang chạy trên 127.0.0.1:2008 ===");

        IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
        EndPoint remote = (EndPoint)remoteEP;

        byte[] data = new byte[1024];
        int recv = server.ReceiveFrom(data, ref remote);
        string text = Encoding.ASCII.GetString(data, 0, recv);
        Console.WriteLine($"Client: {text}");

        string reply = "Chào Client!";
        data = Encoding.ASCII.GetBytes(reply);
        server.SendTo(data, remote);

        while (true)
        {
            data = new byte[1024];
            recv = server.ReceiveFrom(data, ref remote);
            text = Encoding.ASCII.GetString(data, 0, recv);
            Console.WriteLine($"Client: {text}");
            if (text.ToUpper() == "QUIT") break;

            Console.Write("Server trả lời: ");
            string msg = Console.ReadLine();
            data = Encoding.ASCII.GetBytes(msg);
            server.SendTo(data, remote);
        }

        server.Close();
    }
}
