using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            /*var port = 0; // какой-нибудь порт текущей машины
            var host = ""; // local host скорее всего

            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                await socket.ConnectAsync(host, port);
                var message = Console.ReadLine();
                var messageBytes = Encoding.UTF8.GetBytes(message);
                await socket.SendAsync(messageBytes);

                socket.Shutdown(SocketShutdown.Send); // для того, чтобы в конце ReceiveAsync возвратил данные, а не продолжал ждать

                var responseBytes = new byte[512];
                int bytesCount = await socket.ReceiveAsync(responseBytes);
                string response = Encoding.UTF8.GetString(responseBytes, 0, bytesCount);
                Console.WriteLine(response);
            }
            catch (SocketException ex)
            {
                Console.WriteLine(ex.Message);
            }*/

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
