using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ClientApp
{
    public class Client
    {
        private string serverIP = "127.0.0.1";
        private int serverPort = 5000;

        public async Task SendMessage(string message)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    client.ReceiveTimeout = 5000;
                    client.SendTimeout = 5000;

                    await client.ConnectAsync(serverIP, serverPort);
                    NetworkStream stream = client.GetStream();

                    var clientMessage = new ClientMessage
                    {
                        Action = "send_message",
                        Data = message
                    };
                    string jsonMessage = JsonConvert.SerializeObject(clientMessage);
                    byte[] data = Encoding.UTF8.GetBytes(jsonMessage);
                    await stream.WriteAsync(data, 0, data.Length);

                    byte[] buffer = new byte[1024];
                    CancellationTokenSource cts = new CancellationTokenSource(5000);
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cts.Token);
                    cts.Dispose();


                    string responseJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    var response = JsonConvert.DeserializeObject<ServerMessage>(responseJson);

                    if (response.Status == "success")
                        Console.WriteLine($"Ответ от сервера: {response.Message}");
                    else
                        Console.WriteLine($"Ошибка {response.ErrorCode}: {response.Message}");
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Ошибка 101: Сервер недоступен");
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Ошибка 100: Таймаут соединения");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }

        }
    }

    public class ClientMessage
    {
        public string Action { get; set; } = "send_message";
        public string Data { get; set; }
    }

    public class ServerMessage
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public int? ErrorCode { get; set; }
    }
}
