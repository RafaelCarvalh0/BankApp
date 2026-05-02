using BankApp.Constants;
using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Models.Gateway;
using BankApp.Core.Services.Configuration;
using BankApp.Core.Utils;
using BankApp.Core.Utils.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace BankApp.Core.ViewModels
{
    public partial class TokenViewModel : BaseCore, IQueryParameterReceiver
    {
        private readonly IAppResourcesService _mauiResources;
        private readonly IHttpClientService _client;
        private readonly IOptions<Models.Settings.Addresses> _config;

        public TokenViewModel(IAppResourcesService mauiResources, IHttpClientService client, IOptions<Models.Settings.Addresses> config) : base(mauiResources)
        {
            _mauiResources = mauiResources;
            _client = client;
            _config = config;// ?? throw new ArgumentNullException(nameof(config));
        }

        //internal async Task InitializeAsync()
        //{
        //    await LoadCodClientes();
        //}

        [ObservableProperty]
        private string cpf;

        [ObservableProperty]
        private string conta;

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            try
            {
                IsBusy = true;
                IsVisible = true;

                if (query.TryGetValue("Cpf", out var CpfParam) && query.TryGetValue("Conta", out var ContaParam))
                {
                    Cpf = CpfParam as string;
                    Conta = ContaParam as string;

                    await Task.WhenAll
                    (
                        LoadCodClientesAsync(),
                        LoadGenerateTokenAsync()
                    );
                }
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

        internal async Task LoadCodClientesAsync()
        {
            try
            {
                var listarCodClientePorCpfEContaUsuarioRequest = new Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioRequest
                {
                    Cpf = Cpf,//Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync("cpf")),
                    TipoPessoa = "F",
                    NroConta = Conta,//Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync("conta")),
                    ClientId = "IdAppMobile",
                    Secret = DynamicSecret.GetTemporalDynamicKey(_config.Value.GatewayAPI.SECRET, _config.Value.GatewayAPI.PASSPHRASE)
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ListarCodClientePorCPFeContaUsuario, RequestType.POST, listarCodClientePorCpfEContaUsuarioRequest);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    List<ListarCodClientePorCpfEContaUsuarioResponse> model = JsonConvert.DeserializeObject<List<ListarCodClientePorCpfEContaUsuarioResponse>>(response);
                }

                await _mauiResources.ShowAlertAsync("ListarCodClientePorCPFeContaUsuario", $"RESPONSE: {response}", "OK");

                //await Task.WhenAll
                //(   
                //    _mauiResources.SetSecureStorageAsync(Steps.StepToken, Crypto.Encrypt(StepControl.SetStepAsCompleted().ToString()))
                //);
                //var dynamicSecret = DynamicSecret.GetTemporalDynamicKey(_config.Value.GatewayAPI.SECRET, _config.Value.GatewayAPI.PASSPHRASE);
                // AO Chamar os Endpoints 
                /**
                 * ListarCodClientePorCpfEContaUsuario
                 *  GenerateToken
                 * GravaLogAcessoAPI
                 * 
                 */
            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync("⚠️ Erro", ex.Message, "OK");
                throw;
            }
        }

        internal async Task LoadGenerateTokenAsync()
        {
            try
            {
                var request = new Core.Models.Gateway.GenerateTokenRequest
                {
                    Grant_type = "password",
                    CodCliente = "000050000",
                    Cpf = Cpf,//Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync("cpf")),
                    Id = "01",
                    Imei = "928449472/10",
                    Ip = "93321",
                    RemotePort = 1,
                    Senha = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync("senha")),
                    TamanhoTokenSms = 4,
                    Client_Id = _config.Value.GatewayAPI.IDMOBILE,
                    Client_Secret = DynamicSecret.GetTemporalDynamicKey(_config.Value.GatewayAPI.SECRET, _config.Value.GatewayAPI.PASSPHRASE)
                };

                await _client.CallAuthenticationGatewayService(request);

                await _mauiResources.ShowAlertAsync("GenerateToken", $"RESPONSE: {"GEROU BEARER API GTW"}", "OK");

                //await Task.WhenAll
                //(   
                //    _mauiResources.SetSecureStorageAsync(Steps.StepToken, Crypto.Encrypt(StepControl.SetStepAsCompleted().ToString()))
                //);
                //var dynamicSecret = DynamicSecret.GetTemporalDynamicKey(_config.Value.GatewayAPI.SECRET, _config.Value.GatewayAPI.PASSPHRASE);
                // AO Chamar os Endpoints 
                /**
                 * ListarCodClientePorCpfEContaUsuario
                 *  GenerateToken
                 * GravaLogAcessoAPI
                 * 
                 */
            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync("⚠️ Erro", ex.Message, "OK");
                throw;
            }
        }


        //public async Task InitializeAsync()
        //{
        //    await LoadPrimaryService();
        //}

        //[ObservableProperty]
        //private string mensagem = "Olá, .NET MAUI!";

        [RelayCommand]
        private async Task GoToMainScreen()
        {
            //await _mauiResources.ShowCustomAlertAsync("Aviso", "Deseja continuar?", "Cancelar", "OK");
            await _mauiResources.ShowAlertAsync("Aviso", "Deseja continuar? O StepToken será concluído!", "OK");

            //Se fizer o login marca o estado como logado
            //AppState.IsTokenValidated = true;

            // Criptografa o token e salva no SecureStorage ???
            //await _mauiResources.SetSecureStorageAsync("access_token", "eyJhbGciOiJkaXIiLCJlbmMiOiJBMTI4Q0JDLUhTMjU2In0..26-ScVGbU5cf21R1DTtkUA.TCoEhMX9oFH8-bu0wG3C7iRDbZJnagGxFhw-eb8rYBxpAddjg45r9gsktdQMhybMYonq_dUpAPoh1VzdUKtB9SE_NYYm-Djcf1qymtcyBehU65oGCxY534SrK0W4DtxD-gmwsTG7x2WnWJB8Tt-fBl-Nhchom_WZ8x-ONniEQ-wlxtp6hteewm2S9nNQ6bu8a0XPYA5tGQAzpmvZcX1Qokcm_EwtGz6JS0gQ9KQtaM_eLSlKnJscvH9-KCawUzKr4Ib2kKCWpNbz_6yiY94YoGpTt0cg6EjS1863uAOU0YocLLAdnFup-OI27il6VvkW--DKinreSaH1pYDW2K5fiPWRgpr1cnfN6bIzy2OkJoM.-vw52HHZFanKitnRBglqUg");

            //string bearer = await _mauiResources.GetSecureStorageAsync("access_token");

            await _mauiResources.SetSecureStorageAsync(Steps.StepToken, Crypto.Encrypt(StepControl.SetStepAsCompleted().ToString()));
            //_mauiResources.SetSecureStorageAsync(Steps.StepLogin, Crypto.Encrypt(StepControl.SetStepAsCompleted().ToString()))

            await _mauiResources.NavigateToAsync(route: $"{Routes.Main}", animate: true/*, new Dictionary<string, object> { { "isAuthenticated", true } }*/);
        }
    }
}
