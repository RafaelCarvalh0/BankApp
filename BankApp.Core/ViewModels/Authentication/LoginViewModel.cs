using BankApp.Constants;
using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Models.Autbank;
using BankApp.Core.Services.Configuration;
using BankApp.Core.Utils;
using BankApp.Core.Utils.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;

namespace BankApp.Core.ViewModels
{
    public partial class LoginViewModel : BaseCore
    {
        [ObservableProperty]
        private string cpf = "03093584698";

        [ObservableProperty]
        private decimal valor;

        [ObservableProperty]
        private string conta = "0010005000";

        [ObservableProperty]
        private string senha = "141414";

        [ObservableProperty]
        private bool isEnabledToAcess;

        private readonly IAppResourcesService _mauiResources;
        private readonly IHttpClientService _client;
        private readonly IOptions<Models.Settings.Addresses> _config;

        public LoginViewModel(IAppResourcesService mauiResources, IHttpClientService client, IOptions<Models.Settings.Addresses> config) : base(mauiResources)
        {
            _mauiResources = mauiResources;
            _client = client;

            //InitializeAsync();
        }

        public async Task InitializeAsync()
        {
            await LoadPrimaryServiceAsync();
        }

        internal async Task LoadPrimaryServiceAsync()
        {
            try
            {
                Models.Gateway.ConsultaVersaoAppResponse consultaVersaoApp = await _client.CallPrimaryServices();
                //await _mauiResources.SetSecureStorageAsync("versao", Crypto.Encrypt(versao.VersionNumber));

                string localVersion = _mauiResources.GetVersion();
                //string localBuidNumber = _mauiResources.GetBuildNumber();

                if (!consultaVersaoApp.LiberarAcesso)
                    await _mauiResources.ShowAlertAsync("Atenção", "O aplicativo está temporariamente indisponível para manutenção. Por favor, tente novamente mais tarde.", "OK");

                // Verifica se a versão do app é a mesma da versão consultada
                else if (localVersion != consultaVersaoApp.Versao)
                {
                    bool ChooseUpdate = await _mauiResources.ShowConfirmationModalAsync(string.Empty, $"Foi disponibilizada nova versão do App para download.\nÉ imprescindível que seja realizada a atualização, evitando restrições em algumas funcionalidades.", "ATUALIZAR", "PROSSEGUIR");

                    if (ChooseUpdate)
                        IsEnabledToAcess = true;//await _mauiResources.PlatformUpdate();

                    else
                        IsEnabledToAcess = false;
                    //await _mauiResources.ShowAlertAsync("Atenção", "Você está utilizando uma versão desatualizada do aplicativo. Algumas funcionalidades podem não estar disponíveis.", "OK");

                }
            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync(string.Empty, ex.Message, "OK");
            }
        }

        //[ObservableProperty]
        //private string mensagem = "Olá, .NET MAUI!";

        [RelayCommand]
        private async Task Login()
        {
            try
            {
                IsBusy = true;
                IsVisible = true;

                if (!IsEnabledToAcess)
                {
                    await LoadPrimaryServiceAsync();
                    return;
                }

                // Verifica a conectividade de rede
                if (!_mauiResources.IsConnected)
                {
                    await _mauiResources.ShowAlertAsync("⚠️ Sem conexão", "Verifique sua conexão com a internet e tente novamente.", "OK");
                    return;
                }

                //string versao = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync("versao"));

                //await _mauiResources.ShowAlertAsync("⚠️ Versão: ", versao, "OK");

                //var cpfpuro = Cpf;
                //decimal valor = Valor;

                //await _mauiResources.ShowAlertAsync(valor.ToString(CultureInfo.InvariantCulture), valor.ToString(new CultureInfo("pt-BR")), "OK");

                //Debug.Wri
                //Debug.WriteLine(valor.ToString(CultureInfo.InvariantCulture));
                //// deve mostrar 233.32

                //Debug.WriteLine(valor.ToString(new CultureInfo("pt-BR")));
                // deve mostrar 233,32

                // MOCKS 
                if (string.IsNullOrWhiteSpace(Cpf))
                    Cpf = "03093584698";

                // TODO - Validar lógica de mudança de password
                var (mappedPassword, idMap) = PasswordMap.GetMappedPassword(Senha);

                var request = new Core.Models.Autbank.AutenticarAgContaRequest
                {
                    CodAgencia = "0001",
                    IdMapa = idMap,
                    NroConta = Conta,
                    Senha = mappedPassword,
                    TipoPessoaLogin = "PF",
                    Usuario = Converter.CleanValue(Cpf)
                };

                AutenticarAgContaResponse autenticarAgContaResponse = await _client.CallAuthenticationAutbankService(request);

                await Task.WhenAll
                (   // Criptografa e salva os dados necessarios no SecureStorage
                    _mauiResources.SetSecureStorageAsync(MemoryStates.NomeCliente, Crypto.Encrypt(autenticarAgContaResponse.NomeCliente)),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.Cpf, Crypto.Encrypt(autenticarAgContaResponse.Cpf)),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.Conta, Crypto.Encrypt(Conta)),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.Senha, Crypto.Encrypt(Senha)),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.CodigoColigada, Crypto.Encrypt("001")),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.CodigoAgencia, Crypto.Encrypt("00019")),
                    _mauiResources.SetSecureStorageAsync(MemoryStates.CodigoIspb, Crypto.Encrypt("00517645")),
                    _mauiResources.SetSecureStorageAsync(Steps.StepLogin, Crypto.Encrypt(StepControl.SetStepAsCompleted().ToString()))
                );

                await _mauiResources.NavigateToAsync(route: Routes.Token, animate: true, parameters: new Dictionary<string, object>
                {
                   { "Cpf", Converter.CleanValue(Cpf) },
                   { "Conta", Conta }
                });

            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync("⚠️ Erro", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                IsVisible = false;
            }
        }

        [RelayCommand]
        private async Task MudarMensagem()
        {
            await _mauiResources.ShowAlertAsync("Login", "Bem-vindo!", "OK");
        }
    }
}
