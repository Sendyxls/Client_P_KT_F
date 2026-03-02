using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ServerApp
{
    public class Server
    {
        private TcpListener listener;
        private int port = 5000;

        public Server()
        {
            listener = new TcpListener(IPAddress.Any, port);
        }

        public async Task Start()
        {
            listener.Start();
            Console.WriteLine($"Сервер запущен на порту {port}");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string jsonMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                ServerMessage response;

                try
                {
                    var clientMessage = JsonConvert.DeserializeObject<ClientMessage>(jsonMessage);

                    if (clientMessage == null || string.IsNullOrEmpty(clientMessage.Data))
                    {
                        response = new ServerMessage
                        {
                            Status = "error",
                            Message = "Некорректные данные",
                            ErrorCode = 102
                        };
                    }
                    else
                    {
                        response = new ServerMessage
                        {
                            Status = "success",
                            Message = $"Сервер получил: {clientMessage.Data}"
                        };
                    }
                }
                catch
                {
                    response = new ServerMessage
                    {
                        Status = "error",
                        Message = "Некорректный JSON",
                        ErrorCode = 102
                    };
                }

                string responseJson = JsonConvert.SerializeObject(response);
                byte[] responseBytes = Encoding.UTF8.GetBytes(responseJson);
                await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обработке клиента: {ex.Message}");
            }
            finally
            {
                client.Close();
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
