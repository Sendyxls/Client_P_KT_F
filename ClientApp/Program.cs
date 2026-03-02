using System;
using System.Threading.Tasks;

namespace ClientApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Client client = new Client();
            Console.WriteLine("Введите сообщение для сервера:");
            string msg = Console.ReadLine();
            await client.SendMessage(msg);
        }
    }
}
