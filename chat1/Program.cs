using System.Net;
using System.Net.Sockets;
using System.Text;


class Program
{
    static void Main(string[] args)
    {
        
        int port = 8888;
        TcpListener server = null;

        try
        {
            IPAddress localAddr = IPAddress.Parse("127.0.0.1");
            server = new TcpListener(localAddr, port);

            server.Start();
            Console.WriteLine($"Chat Server Started. Listening on {localAddr}:{port}");

            Console.WriteLine("Waiting for a client connection...");

            using TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");

            using NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[256];
            int bytes;

            while ((bytes = stream.Read(buffer, 0, buffer.Length)) != 0)
            {
                string data = Encoding.ASCII.GetString(buffer, 0, bytes);
                Console.WriteLine($"Client: {data}");

                
                string response = "Message Received!";
                byte[] msg = Encoding.ASCII.GetBytes(response);
                stream.Write(msg, 0, msg.Length);
            }
        }
        catch (SocketException e)
        {
            Console.WriteLine($"SocketException: {e.Message}");
        }
        finally
        {
            server?.Stop();
        }
        Console.WriteLine("\nPress ENTER to exit...");
        Console.ReadLine();
    }
}