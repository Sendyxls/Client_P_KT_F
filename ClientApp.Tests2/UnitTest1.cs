using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClientApp;
using Newtonsoft.Json;

namespace ClientApp.Tests
{
    [TestClass]
    public class ClientTests
    {
        [TestMethod]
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

        [TestMethod]
        public void DeserializeResponse_ShouldDetectError()
        {
            string errorJson = @"{
                ""Status"": ""error"",
                ""Message"": ""Некорректные данные"",
                ""ErrorCode"": 102
            }";

            var response = JsonConvert.DeserializeObject<ServerMessage>(errorJson);

            Assert.AreEqual("error", response.Status);
            Assert.AreEqual(102, response.ErrorCode);
        }
    }
}
