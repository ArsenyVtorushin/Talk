using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program//54654s
    {
        static async Task Main(string[] args)
        {
            using Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Any, 8888));
            listener.Listen();
            Console.WriteLine("Сервер запущен. Ожидание подключений...");

            using Socket server = await listener.AcceptAsync();
            Console.WriteLine($"Адрес клиента: {server.RemoteEndPoint}\n");

            while (true)
            {
                var response = new List<byte>();
                var bytesRead = new byte[1];

                while (true)
                {
                    int count = server.Receive(bytesRead);
                    if (count == 0 || bytesRead[0] == '\n')
                        break;
                    response.Add(bytesRead[0]);
                }

                Console.WriteLine($"Сообщение клиента: { Encoding.UTF8.GetString(response.ToArray()) }\n");

                if (Encoding.UTF8.GetString(response.ToArray()) == "QUIT")
                {
                    Console.WriteLine($"Завершение работы с клиентом {server.RemoteEndPoint}");
                    await server.SendAsync(Encoding.UTF8.GetBytes("QUIT"));
                    server.Shutdown(SocketShutdown.Both);
                    break;
                }

                Console.Write("Ваше сообщение: ");
                var message = Console.ReadLine();
                var messageBytes = Encoding.UTF8.GetBytes(message + '\n');
                await server.SendAsync(messageBytes);
            }
        }
    }
}
