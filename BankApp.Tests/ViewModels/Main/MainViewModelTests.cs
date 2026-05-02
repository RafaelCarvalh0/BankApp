using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Services.Configuration;
using BankApp.Core.ViewModels;
using BankApp.Tests.ViewModels.Main.Mocks;
using Microsoft.Extensions.Options;
using Moq;
using Newtonsoft.Json;
using Xunit.Abstractions;

namespace BankApp.Tests.ViewModels.Main
{
    public class MainViewModelTests
    {
        private readonly ITestOutputHelper _output;

        public MainViewModelTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Theory(DisplayName = "[Autbank] 'DispositivoListar'")]
        [MemberData(nameof(MainData.DispositivoListar), MemberType = typeof(MainData))]
        public async Task ShouldCheckDeviceList(List<Core.Models.Autbank.DispositivoListarResponse> expectedDevices)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallAutbankService(Endpoints.Autbank.DispositivoListar, RequestType.POST, It.IsAny<Core.Models.Autbank.DispositivoListarRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedDevices));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadDeviceRegistrationAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            //await vm.CheckDeviceRegistrationAsync();
            mockClient.Verify(x => x.CallAutbankService(Endpoints.Autbank.DispositivoListar, RequestType.POST, It.IsAny<Core.Models.Autbank.DispositivoListarRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadDeviceRegistrationAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedDevices, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Gateway] 'ConsultaExtratoConta24x7_v3'")]
        [MemberData(nameof(MainData.ConsultaExtratoConta24x7_v3), MemberType = typeof(MainData))]
        public async Task ShouldLoadTransactionHistory(List<Core.Models.Gateway.ConsultaExtratoConta24x7_v3Response> expectedTransactions)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ConsultaExtratoConta24x7_v3, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaExtratoConta24x7_v3Request>())).ReturnsAsync(JsonConvert.SerializeObject(expectedTransactions));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadTransactionHistoryAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            //await vm.GetTransactionHistoryAsync();
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ConsultaExtratoConta24x7_v3, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaExtratoConta24x7_v3Request>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadTransactionHistoryAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedTransactions, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Gateway] 'ConsultaAgendamentosConta'")]
        [MemberData(nameof(MainData.ConsultaAgendamentosConta), MemberType = typeof(MainData))]
        public async Task ShouldLoadScheduledTransactionHistory(List<Core.Models.Gateway.ConsultaAgendamentosContaResponse> expectedSchedules)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ConsultaAgendamentosConta1, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaAgendamentosContaRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedSchedules));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadScheduledTransactionHistoryAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ConsultaAgendamentosConta1, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaAgendamentosContaRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadScheduledTransactionHistoryAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedSchedules, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Autbank] 'PagamentoPixAgendados'")]
        [MemberData(nameof(MainData.PagamentoPixAgendados), MemberType = typeof(MainData))]
        public async Task ShouldLoadScheduledTransactionPixHistory(List<Core.Models.Autbank.PagamentoPixAgendadosResponse> expectedPixSchedules)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallAutbankService(Endpoints.Autbank.PagamentoPixAgendados, RequestType.POST, It.IsAny<Core.Models.Autbank.PagamentoPixAgendadosRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedPixSchedules));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadScheduledTransactionPixHistoryAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            mockClient.Verify(x => x.CallAutbankService(Endpoints.Autbank.PagamentoPixAgendados, RequestType.POST, It.IsAny<Core.Models.Autbank.PagamentoPixAgendadosRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadScheduledTransactionPixHistoryAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedPixSchedules, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        //[Theory(DisplayName = "[Gateway] 'ConsultaSaldoConta24X7'")]
        //[MemberData(nameof(MainData.ConsultaSaldoConta24X7), MemberType = typeof(MainData))]
        //public async Task ShouldLoadUserBalance(Core.Models.Gateway.ConsultaSaldoConta24X7Response expectedUserBalance)
        //{
        //    // Arrange
        //    var mockComponents = new Mock<IAppResourcesService>();
        //    var mockClient = new Mock<IHttpClientService>();
        //    var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

        //    mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ConsultaSaldoConta24X7, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaSaldoConta24X7Request>())).ReturnsAsync(JsonConvert.SerializeObject(expectedUserBalance));
        //    var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

        //    // Chama o método internal e verifica se nenhuma exceção foi lançada
        //    var exception = await Record.ExceptionAsync(() => vm.LoadUserBalanceAsync());
        //    Assert.Null(exception); // Lança a exceção caso tenha algum erro

        //    // Act
        //    mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ConsultaSaldoConta24X7, RequestType.POST, It.IsAny<Core.Models.Gateway.ConsultaSaldoConta24X7Request>()), Times.Once());
        //    Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

        //    _output.WriteLine("");
        //    _output.WriteLine("Passou Pelo método [LoadUserBalanceAsync] com esse retorno:");
        //    _output.WriteLine($"{JsonConvert.SerializeObject(expectedUserBalance, Formatting.Indented)}");
        //    _output.WriteLine("");
        //    _output.WriteLine("[OK] Código sem erros!");
        //}


        [Theory(DisplayName = "[Gateway] 'ListarValoresAgrupadosPorProduto'")]
        [MemberData(nameof(MainData.ListarValoresAgrupadosPorProduto), MemberType = typeof(MainData))]
        public async Task ShouldLoadUserInvestments(List<Core.Models.Gateway.ListarValoresAgrupadosPorProdutoResponse> expectedUserInvestments)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ListarValoresAgrupadosPorProduto, RequestType.POST, It.IsAny<Core.Models.Gateway.ListarValoresAgrupadosPorProdutoRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedUserInvestments));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadUserInvestmentsAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ListarValoresAgrupadosPorProduto, RequestType.POST, It.IsAny<Core.Models.Gateway.ListarValoresAgrupadosPorProdutoRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadUserInvestmentsAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedUserInvestments, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Gateway] 'ReivindicacaoLista'")]
        [MemberData(nameof(MainData.ReivindicacaoLista), MemberType = typeof(MainData))]
        public async Task ShouldLoadUserClaims(List<Core.Models.Gateway.ReivindicacaoListaResponse> expectedClaims)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ReivindicacaoLista, RequestType.POST, It.IsAny<Core.Models.Gateway.ReivindicacaoListaRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedClaims));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.LoadUserClaimsAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ReivindicacaoLista, RequestType.POST, It.IsAny<Core.Models.Gateway.ReivindicacaoListaRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [LoadUserClaimsAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedClaims, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }


        [Theory(DisplayName = "[Gateway] 'ReivindicacaoConcluir'")]
        [MemberData(nameof(MainData.ReivindicacaoConcluir), MemberType = typeof(MainData))]
        public async Task ShouldSetUserClaimAsFinished(Core.Models.Gateway.ReivindicacaoConcluirResponse expectedFinishedClaim)
        {
            // Arrange
            var mockComponents = new Mock<IAppResourcesService>();
            var mockClient = new Mock<IHttpClientService>();
            var mockConfig = new Mock<IOptions<Core.Models.Settings.Addresses>>();

            mockClient.Setup(x => x.CallGatewayService(Endpoints.Gateway.ReivindicacaoConcluir, RequestType.POST, It.IsAny<Core.Models.Gateway.ReivindicacaoConcluirRequest>())).ReturnsAsync(JsonConvert.SerializeObject(expectedFinishedClaim));
            var vm = new MainViewModel(mockComponents.Object, mockClient.Object);

            // Chama o método internal e verifica se nenhuma exceção foi lançada
            var exception = await Record.ExceptionAsync(() => vm.MarkUserClaimAsFinishedAsync());
            Assert.Null(exception); // Lança a exceção caso tenha algum erro

            // Act
            mockClient.Verify(x => x.CallGatewayService(Endpoints.Gateway.ReivindicacaoConcluir, RequestType.POST, It.IsAny<Core.Models.Gateway.ReivindicacaoConcluirRequest>()), Times.Once());
            Assert.True(true); // Se chegou até aqui, passou pelo método sem erros

            _output.WriteLine("");
            _output.WriteLine("Passou Pelo método [MarkUserClaimAsFinishedAsync] com esse retorno:");
            _output.WriteLine($"{JsonConvert.SerializeObject(expectedFinishedClaim, Formatting.Indented)}");
            _output.WriteLine("");
            _output.WriteLine("[OK] Código sem erros!");
        }
    }
}
