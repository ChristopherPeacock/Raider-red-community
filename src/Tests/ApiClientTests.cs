using engine.ApiClients;
using Xunit;

namespace engine.Tests
{
    public class ApiClientTests
    {
        [Fact]
        public async Task Test_Ping_Should_Return_True()
        {
            string result = await PingServer.Ping();
            Assert.Equal("true", result);
        }

        [Fact]
        public async Task Test_Post_To_Subdomain_API_Post_Route_Should_ReturnA201()
        {
            string url = "http://raiderredapi.test/api/subdomains";
            string payload = "example.com , app.example.com" ;
            var APIClient = new APIClient();
            string response = await APIClient.PostAsync(url, payload);
        }
    }
}

