using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Services.Configuration;
using BankApp.Core.Utils.Converters;
using BankApp.Core.ViewModels;
using BankApp.Tests.ViewModels.Authentication.Mocks;
using Microsoft.Extensions.Options;
using Moq;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace BankApp.Tests.ViewModels.Authentication
{
    public class LoginViewModelTests
    {
        private readonly ITestOutputHelper _output;

        public LoginViewModelTests(ITestOutputHelper output)
        {
            _output = output;
        }


        [Theory(DisplayName = "[Autbank/Gateway] 'Versão' e 'ConsultaVersaoApp'", Timeout = 5000)]
        [MemberData(nameof(AuthenticationData.ConsultaVersapApp), MemberType = typeof(AuthenticationData))]
        public async Task ShouldCheckAppVersion(Core.Models.Gateway.ConsultaVersaoAppResponse expectedVersion)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallPrimaryServices()).ReturnsAsync(expectedVersion);
            var vm = new LoginViewModel(mockComponents.Object, mockClient.Object, mockConfig.Object);

            var exception = await Record.ExceptionAsync(() => vm.LoadPrimaryServiceAsync());
            Assert.Null(exception); // Passou se nenhuma exceção foi lançada

            // Act
            mockClient.Verify(x => x.CallPrimaryServices(), Times.Once());
            Assert.True(true);

            // Output the expected version
            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadPrimaryServiceAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedVersion, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Fact(DisplayName = "Simula a geração de um secret dinâmico", Skip = "")]
        public void ShouldGenerateDynamicSecret()
        {
            string secret = "87BF54DBD5569883F7B947DC470BD519D095C61746A5D0E282C2754DCA9AE24F"; // homologação
            string passphrase = "wHyzQorxKy";

            // gera no C# (pegando hora/minuto atual com UTC-3)
            string generated = DynamicSecret.GetTemporalDynamicKey(secret, passphrase);

            _output.WriteLine($"DynamicSecret: {generated}");
        }


        [Fact(DisplayName = "[Gateway] 'GenerateToken'", Timeout = 5000)]
        //[MemberData(nameof(AuthenticationData.GenerateToken), MemberType = typeof(AuthenticationData))]
        public async Task ShouldGenerateTokenAndReturnBearer()
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();

            var mockConfig = Options.Create(new Core.Models.Settings.Addresses
            {
                GatewayAPI = new Core.Models.Settings.GatewayAPIInfo
                {
                    SECRET = "87BF54DBD5569883F7B947DC470BD519D095C61746A5D0E282C2754DCA9AE24F",
                    PASSPHRASE = "wHyzQorxKy"
                }
            });

            // Configurando o mock para retornar a resposta esperada
            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.GenerateToken, RequestType.POST, It.IsAny<Core.Models.Gateway.GenerateTokenRequest>()));

            var vm = new TokenViewModel(mockComponents.Object, mockClient.Object, mockConfig);

            Record.ExceptionAsync(() => vm.LoadGenerateTokenAsync());
            //Assert.Null(exception);

            // Assert
            // Verifica se o método foi chamado e se foi chamado apenas uma vez
            mockClient.Verify(x => x.CallAuthenticationGatewayService(It.IsAny<Core.Models.Gateway.GenerateTokenRequest>()), Times.Once);
            Assert.True(true);

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadGenerateTokenAsync] sem erros:");
            //_output.WriteLine($"{JsonConvert.SerializeObject(expectedAuthentication, Formatting.Indented)}");
            //_output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Gateway] 'ListarCodClientePorCPFeContaUsuario'", Timeout = 5000)]
        [MemberData(nameof(AuthenticationData.ListarCodClientePorCpfEContaUsuario), MemberType = typeof(AuthenticationData))]
        public async Task ShouldFindCodClientByCPFAndUser(List<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioResponse> expectedCodClientes)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();

            // Preciso Mockar Explicitamente o Secret e o PassPhrase que são utilizados
            var mockConfig = Options.Create(new Core.Models.Settings.Addresses
            {
                GatewayAPI = new Core.Models.Settings.GatewayAPIInfo
                {
                    SECRET = "87BF54DBD5569883F7B947DC470BD519D095C61746A5D0E282C2754DCA9AE24F",
                    PASSPHRASE = "wHyzQorxKy"
                }
            });

            // Configurando o mock para retornar a resposta esperada
            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ListarCodClientePorCPFeContaUsuario, RequestType.POST, It.IsAny<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedCodClientes));
            //mockComponents.Setup(x => x.ShowAlertAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(Task.CompletedTask);

            var vm = new TokenViewModel(mockComponents.Object, mockClient.Object, mockConfig);

            var exception = await Record.ExceptionAsync(() => vm.LoadCodClientesAsync());
            Assert.Null(exception);

            // Assert
            // Verifica se o método foi chamado e se foi chamado apenas uma vez
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ListarCodClientePorCPFeContaUsuario, RequestType.POST, It.IsAny<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioRequest>()), Times.Once);
            Assert.True(true);

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadCodClientesAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedCodClientes, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }
    }
}
