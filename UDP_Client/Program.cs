using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
       

        IPEndPoint serverEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 2008);
        Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        string text = "Chào Server";
        byte[] data = Encoding.ASCII.GetBytes(text);
        client.SendTo(data, serverEP);

        EndPoint remote = (EndPoint)serverEP;
        data = new byte[1024];
        int recv = client.ReceiveFrom(data, ref remote);
        text = Encoding.ASCII.GetString(data, 0, recv);
        Console.WriteLine($"Server: {text}");

        while (true)
        {
            Console.Write("Client gửi: ");
            text = Console.ReadLine();
            data = Encoding.ASCII.GetBytes(text);
            client.SendTo(data, serverEP);
            if (text.ToUpper() == "QUIT") break;

            data = new byte[1024];
            recv = client.ReceiveFrom(data, ref remote);
            text = Encoding.ASCII.GetString(data, 0, recv);
            Console.WriteLine($"Server: {text}");
        }

        client.Close();
    }
}
