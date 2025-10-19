
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace TicTacToeServer
{
    class Program
    {
        static TcpClient? player1;
        static TcpClient? player2;
        static NetworkStream? stream1;
        static NetworkStream? stream2;

        static void Main(string[] args)
        {

            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Server started on port 5000...");

            Console.WriteLine("Waiting for Player 1...");
            player1 = listener.AcceptTcpClient();
            stream1 = player1.GetStream();
            stream1.Write(Encoding.UTF8.GetBytes("ROLE:X\n"), 0, "ROLE:X\n".Length);
            Console.WriteLine("Player 1 connected.");

            Console.WriteLine("Waiting for Player 2...");
            player2 = listener.AcceptTcpClient();
            stream2 = player2.GetStream();
            stream2.Write(Encoding.UTF8.GetBytes("ROLE:O\n"), 0, "ROLE:O\n".Length);
            Console.WriteLine("Player 2 connected.");

            stream1.Write(Encoding.UTF8.GetBytes("TURN:YES\n"), 0, "TURN:YES\n".Length);
            stream2.Write(Encoding.UTF8.GetBytes("TURN:NO\n"), 0, "TURN:NO\n".Length);

            Thread t1 = new Thread(() => HandlePlayer(stream1!, stream2!));
            Thread t2 = new Thread(() => HandlePlayer(stream2!, stream1!));
            t1.Start();
            t2.Start();
        }

        static void HandlePlayer(NetworkStream me, NetworkStream opponent)
        {
            byte[] buffer = new byte[1024];
            while (true)
            {
                try
                {
                    int bytesRead = me.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("Received: " + msg);

                    if (msg.StartsWith("MOVE:"))
                    {
                        opponent.Write(Encoding.UTF8.GetBytes(msg + "\n"), 0, msg.Length + 1);
                        me.Write(Encoding.UTF8.GetBytes("TURN:NO\n"), 0, "TURN:NO\n".Length);
                        opponent.Write(Encoding.UTF8.GetBytes("TURN:YES\n"), 0, "TURN:YES\n".Length);
                    }
                }
                catch
                {
                    break;
                }
            }
        }
    }
}

