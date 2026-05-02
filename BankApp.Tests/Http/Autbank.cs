using Xunit.Abstractions;

namespace BankApp.Tests.Http
{
    public class Autbank
    {
        private readonly HttpClient _client;
        private readonly ITestOutputHelper _output;

        public Autbank(ITestOutputHelper output)
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("https://url_here.com.br:8443")
            };

            _output = output;
        }

        [Fact]
        public async Task GetVersion_ReturnsOk()
        {
            var response = await _client.GetAsync("/versao");
            response.EnsureSuccessStatusCode();

            var version = await response.Content.ReadAsStringAsync();

            Assert.False(string.IsNullOrWhiteSpace(version));

            // Output the expected version
            _output.WriteLine("");
            _output.WriteLine("Retorno Endpoint : [Autbank]/versao");
            _output.WriteLine($"{version}");
            _output.WriteLine("");
            _output.WriteLine("200 [OK]!");
        }
    }

}
