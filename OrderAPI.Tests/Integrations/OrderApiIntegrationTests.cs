using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace OrderAPI.Tests.Integrations
{
    public class OrderApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public OrderApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }


        private HttpClient CreateClient()
        {
            return _factory.CreateClient();
        }

        private async Task<string> LoginAndGetToken(HttpClient client)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new
            {
                username = "admin",
                password = "admin"
            });

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();

            return result["token"];

        }

        private async Task<HttpClient> CreateAuthenticatedClient()
        {
            var client = CreateClient();

            var token = await LoginAndGetToken(client);

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        [Fact]
        public async Task GetOrders_ShouldReturn200()
        {
            var client = await CreateAuthenticatedClient();
            var response = await client.GetAsync("/api/v2/orders");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CreateOrder_ShouldReturn200()
        {
            var client = await CreateAuthenticatedClient();
            var response = await client.PostAsJsonAsync("/api/v1/orders", new
            {
                Items = new[]
                 {
                    new
                    {
                        productId = 1,
                        quantity = 2
                    }
                }
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

    }
}
