using NUnit.Framework;
using ClientApp;
using Newtonsoft.Json;

namespace ClientApp.Tests
{
    public class ClientTests
    {
        [Test]
        public void SerializeMessage_ShouldContainCorrectData()
        {
            var message = new ClientMessage
            {
                Action = "send_message",
                Data = "Тест"
            };

            string json = JsonConvert.SerializeObject(message);

            Assert.IsTrue(json.Contains("Тест"));
        }

        [Test]
        public void DeserializeResponse_ShouldDetectError()
        {
            string errorJson = @"{
                ""status"": ""error"",
                ""message"": ""Некорректные данные"",
                ""errorCode"": 102
            }";

            var response = JsonConvert.DeserializeObject<ServerMessage>(errorJson);

            Assert.AreEqual("error", response.Status);
            Assert.AreEqual(102, response.ErrorCode);
        }
    }
}
