using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Models.Autbank;
using BankApp.Core.Models.Gateway;
using BankApp.Core.Services.Configuration;
using BankApp.Core.Utils.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace BankApp.Core.ViewModels
{
    public partial class MainViewModel : BaseCore
    {
        private readonly IAppResourcesService _mauiResources;
        private readonly IHttpClientService _client;

        [ObservableProperty]
        bool isRefreshing;

        //[ObservableProperty]
        //private string userBalance;

        [ObservableProperty]
        private ObservableCollection<DispositivoListarResponse> deviceList;

        [ObservableProperty]
        private ObservableCollection<ConsultaExtratoConta24x7_v3Response> extractList;

        [ObservableProperty]
        private ObservableCollection<ConsultaAgendamentosContaResponse> scheduledList;

        [ObservableProperty]
        private ObservableCollection<PagamentoPixAgendadosResponse> pixscheduledList;

        [ObservableProperty]
        private ObservableCollection<ListarValoresAgrupadosPorProdutoResponse> investimentsList;

        [ObservableProperty]
        private ObservableCollection<ReivindicacaoListaResponse> claimsList;

        public MainViewModel(IAppResourcesService mauiResources, IHttpClientService client) : base(mauiResources)
        {
            _mauiResources = mauiResources;
            _client = client;

            //LoadMainResources();
        }

        public async Task InitializeAsync()
        {
            await LoadMainResources();
        }

        private async Task LoadMainResources()
        {
            try
            {
                IsBusy = true;
                IsVisible = true;
                //await Task.WhenAll
                //(
                //    CheckDeviceRegistrationAsync(), //Devices
                //    GetTransactionHistoryAsync(), // Extracts
                //    GetScheduledTransactionHistoryAsync(), // Scheduled Extracts
                //    GetScheduledTransactionPixHistoryAsync(), // Scheduled Pix Extracts
                //    GetUserBalanceAsync(), // Balance                                        
                //    GetUserInvestmentsAsync(), // Investments
                //    GetUserClaimsAsync(), // Claims
                //    SetUserClaimAsFinishedAsync() // Set Claim as Finished
                //);

                await LoadDeviceRegistrationAsync();
                await LoadTransactionHistoryAsync();
                await LoadScheduledTransactionHistoryAsync();
                await LoadScheduledTransactionPixHistoryAsync();
                //await LoadUserBalanceAsync();
                await LoadUserInvestmentsAsync();
                await LoadUserClaimsAsync();
                await MarkUserClaimAsFinishedAsync();
            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                IsVisible = false;
            }
        }

        internal async Task LoadDeviceRegistrationAsync()
        {
            try
            {
                var request = new DispositivoListarRequest { Tipo = "APP" };
                string response = await _client.CallAutbankService(Endpoints.Autbank.DispositivoListar, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ObservableCollection<DispositivoListarResponse>>(response);
                    DeviceList = model;
                }
            }
            //catch (ObjectNotFoundException ex)
            //{
            //    Debug.WriteLine($"[DEBUG-ERROR] METHOD: CheckDeviceRegistrationAsync() \n Empty Object Error: {ex.Message}");
            //    //if (!string.IsNullOrWhiteSpace(ex.JsonResponse))
            //    //{
            //    //    //ReivindicacaoListaResponseError error = JsonConvert.DeserializeObject<ReivindicacaoListaResponseError>(ex.JsonResponse);
            //    //    //await _mauiResources.ShowAlertAsync("Objeto Retornado: \n", error.Description, "OK");
            //    //}

            //    //else
            //    //await _mauiResources.ShowAlertAsync("[CheckDeviceRegistrationAsync] Exception", ex.Message, "OK");
            //}
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: CheckDeviceRegistrationAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw; // [STACKTRACE (TESTS)] Para verificar a linha do tempo do erro.   
            }
        }

        internal async Task LoadTransactionHistoryAsync()
        {
            try
            {
                var request = new ConsultaExtratoConta24x7_v3Request
                {
                    CodColigada = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoColigada)),
                    CodAgencia = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoAgencia)),
                    NroConta = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta)),
                    DataInicio = DateTime.Now.AddMonths(-1).ToString("dd/MM/yyyy"),
                    DataFinal = DateTime.Now.ToString("dd/MM/yyyy"),
                    QtdDias = 30,
                    TipoOrdenacao = "M"
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ConsultaExtratoConta24x7_v3, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ObservableCollection<ConsultaExtratoConta24x7_v3Response>>(response);
                    ExtractList = new ObservableCollection<ConsultaExtratoConta24x7_v3Response>(model.Take(5));
                }

                //[OK - PASSOU]
                //await _mauiResources.ShowAlertAsync("", response, "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetTransactionHistoryAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        internal async Task LoadScheduledTransactionHistoryAsync()
        {
            try
            {
                var request = new ConsultaAgendamentosContaRequest
                {
                    CodColigada = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoColigada)),
                    CodAgencia = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoAgencia)),
                    NroConta = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta)),
                    DataLctoIni = DateTime.Now.ToString("yyyy-MM-dd"),
                    DataLctoFim = DateTime.Now.AddMonths(6).AddDays(-1).ToString("yyyy-MM-dd"),
                    TipoLcto = string.Empty
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ConsultaAgendamentosConta1, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ObservableCollection<ConsultaAgendamentosContaResponse>>(response);
                    ScheduledList = model;
                }

                //[OK - PASSOU]
                //await _mauiResources.ShowAlertAsync("", response, "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetScheduledTransactionHistoryAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        internal async Task LoadScheduledTransactionPixHistoryAsync()
        {
            try
            {
                var request = new PagamentoPixAgendadosRequest
                {
                    CodAgenciaPagador = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoAgencia)),
                    CpfCnpjRecebedor = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Cpf)), //00093584698
                    NroContaPagador = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta)),
                    DataInicial = DateTime.Now.ToString("yyyy-MM-dd"),
                    DataFinal = DateTime.Now.AddMonths(6).AddDays(-1).ToString("yyyy-MM-dd")
                };

                string response = await _client.CallAutbankService(Endpoints.Autbank.PagamentoPixAgendados, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ObservableCollection<PagamentoPixAgendadosResponse>>(response);
                    PixscheduledList = new ObservableCollection<PagamentoPixAgendadosResponse>(model.Take(5));
                }

                //[OK - PASSOU]
                //await _mauiResources.ShowAlertAsync("", response, "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetScheduledTransactionPixHistoryAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("ERRO", ex.Message, "OK");
                throw;
            }
        }

        //internal async Task LoadUserBalanceAsync()
        //{
        //    try
        //    {
        //        var request = new ConsultaSaldoConta24X7Request
        //        {
        //            CodColigada = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoColigada)),
        //            CodAgencia = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoAgencia)),
        //            NroConta = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta)),
        //        };

        //        string response = await _client.CallGatewayService(Endpoints.Gateway.ConsultaSaldoConta24X7, RequestType.POST, request);

        //        if (!string.IsNullOrWhiteSpace(response))
        //        {
        //            var model = JsonConvert.DeserializeObject<ConsultaSaldoConta24X7Response>(response);
        //            UserBalance = model.GetSaldoDisp.ToString("N2");
        //        }

        //        //[OK - PASSOU]
        //        //await _mauiResources.ShowAlertAsync("Saldo Atual", $"R$ {model.GetSaldoDisp.ToString("N2")}", "OK");
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetUserBalanceAsync() \n {ex.Message}");
        //        await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
        //        throw;
        //    }
        //}

        internal async Task LoadUserInvestmentsAsync()
        {
            try
            {
                var request = new ListarValoresAgrupadosPorProdutoRequest
                {
                    DataPosicao = DateTime.Now.ToString("dd/MM/yyyy"),
                    NumConta = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta))
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ListarValoresAgrupadosPorProduto, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ObservableCollection<ListarValoresAgrupadosPorProdutoResponse>>(response);
                    InvestimentsList = new ObservableCollection<ListarValoresAgrupadosPorProdutoResponse>(model.Take(5));
                }

                //await _mauiResources.ShowAlertAsync("", response, "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetUserInvestmentsAsync() \n {ex.Message}");
                //await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        internal async Task LoadUserClaimsAsync()
        {
            try
            {
                var request = new ReivindicacaoListaRequest
                {
                    ClaimStatus = ["CONFIRMED"],
                    ClaimType = "OWNERSHIP",
                    Limit = 15,
                    ModifiedAfter = Convert.ToDateTime("2022-01-01T00:00:00Z"),
                    CodIspb = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoIspb))
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ReivindicacaoLista, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    ClaimsList = new ObservableCollection<ReivindicacaoListaResponse>(JsonConvert.DeserializeObject<List<ReivindicacaoListaResponse>>(response));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetUserClaimsAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        internal async Task MarkUserClaimAsFinishedAsync()
        {
            try
            {
                var request = new ReivindicacaoConcluirRequest
                {
                    ClaimId = "5d077b8e-f21e-4ce0-bd4a-8c8ec903d738",
                    CodIspb = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoIspb)),
                    CodUsuario = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Cpf)) //CPF DO USUÁRIO LOGADO ?
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ReivindicacaoConcluir, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ReivindicacaoConcluirResponse>(response);
                }

                //await _mauiResources.ShowAlertAsync("", response, "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: SetUserClaimAsFinishedAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;

            //await Task.Delay(2000); // Simula chamada API

            await LoadMainResources();

            IsRefreshing = false;
        }

        [RelayCommand]
        private async Task OnGoToDevicesPage(DispositivoListarResponse device)
        {
            await _mauiResources.ShowAlertAsync("Device", device.NomeDispositivo, "OK");
        }

        [RelayCommand]
        private async Task OnGoToExtractsPage(ConsultaExtratoConta24x7_v3Response extract)
        {
            await _mauiResources.ShowAlertAsync($"{extract.GetDescHistorico} de :", $"{extract.GetNomeContraparte}, R$ {extract.GetValorLcto.ToString("N2")}", "OK");
        }

        [RelayCommand]
        private async Task OnGoToSchedulePage(ConsultaAgendamentosContaResponse schedule)
        {
            await _mauiResources.ShowAlertAsync($"{schedule.GetDescricao} - :", $"{schedule.GetDataReg}, R$ {schedule.GetValor.ToString("N2")}", "OK");
        }

        [RelayCommand]
        private async Task OnGoToPixSchedulePage(PagamentoPixAgendadosResponse schedulePix)
        {
            await _mauiResources.ShowAlertAsync($"{schedulePix.NomeBeneficiario} - :", $"R$ {schedulePix.ValorOperacao?.ToString("N2")}", "OK");
        }

        [RelayCommand]
        private async Task OnGoToInvestimentsPage(ListarValoresAgrupadosPorProdutoResponse investiments)
        {
            await _mauiResources.ShowAlertAsync($"{investiments.GetProduto} - :", $"R$ {investiments.GetValorAtualAgrupado?.ToString("N2")}", "OK");
        }
    }
}
