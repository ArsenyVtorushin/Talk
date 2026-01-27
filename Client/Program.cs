using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                await socket.ConnectAsync("127.0.0.1", 8888);

                Console.WriteLine($"Подключение к {socket.RemoteEndPoint} установлено, начинайте беседу\n" +
                    $"Для прекращения соединения отправьте серверу \"QUIT\"\n");

                while (true)
                {
                    Console.Write("Ваше сообщение: ");
                    var message = Console.ReadLine();
                    var messageBytes = Encoding.UTF8.GetBytes(message + '\n');
                    await socket.SendAsync(messageBytes);

                    var response = new List<byte>();
                    var bytesRead = new byte[1];

                    while (true)
                    {
                        var count = socket.Receive(bytesRead);
                        if (count == 0 || bytesRead[0] == '\n')
                            break;
                        response.Add(bytesRead[0]);
                    }

                    if (Encoding.UTF8.GetString(response.ToArray()) == "QUIT")
                    {
                        Console.WriteLine($"Завершение работы с сервером {socket.RemoteEndPoint}");
                        break;
                    }

                    Console.WriteLine($"Сообщение сервера: {Encoding.UTF8.GetString(response.ToArray())}\n");
                }
            }
            catch (SocketException)
            {
                Console.WriteLine($"Не удалось установить подключение с {socket.RemoteEndPoint}");
            }
        }
    }
}
