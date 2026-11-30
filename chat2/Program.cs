using System.Net.Sockets;
using System.Text;


class Program
{
    static void Main(string[] args)
    {
        string serverIp = "127.0.0.1"; 
        int port = 8888; 

        try
        {
            using TcpClient client = new TcpClient(serverIp, port);
            Console.WriteLine("Connected to the Chat Server!");

            using NetworkStream stream = client.GetStream();

            while (true)
            {
                Console.Write("Enter message to send (or 'exit'): ");
                string message = Console.ReadLine();

                if (message?.ToLower() == "exit")
                    break;

                byte[] data = Encoding.ASCII.GetBytes(message);
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[256];
                int bytes = stream.Read(buffer, 0, buffer.Length);
                string response = Encoding.ASCII.GetString(buffer, 0, bytes);
                Console.WriteLine($"Server Response: {response}");
            }
        }
        catch (ArgumentNullException e)
        {
            Console.WriteLine($"ArgumentNullException: {e.Message}");
        }
        catch (SocketException e)
        {
            Console.WriteLine($"SocketException: Could not connect to the server. Is the server running? {e.Message}");
        }

        Console.WriteLine("\nClient disconnected. Press ENTER to exit...");
        Console.ReadLine();
    }
}﻿
