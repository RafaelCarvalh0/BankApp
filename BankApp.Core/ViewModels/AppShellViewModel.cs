using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Models.Gateway;
using BankApp.Core.Services.Configuration;
using BankApp.Core.Utils.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("BankApp")]
[assembly: InternalsVisibleTo("BankApp.Tests")]

namespace BankApp.Core.ViewModels
{
    public partial class AppShellViewModel : ObservableObject
    {
        private readonly IAppResourcesService _mauiResources;
        private readonly IHttpClientService _client;
        //private readonly IOptions<Models.Settings.Addresses> _config;

        [ObservableProperty]
        private string userName;

        [ObservableProperty]
        private string userBalance;

        public AppShellViewModel(IAppResourcesService mauiResources, IHttpClientService client, IOptions<Models.Settings.Addresses> config)
        {
            _mauiResources = mauiResources;
            _client = client;
        }

        internal async Task InitializeAsync()
        {
            UserName = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.NomeCliente));
            await GetUserBalanceAsync();
        }

        internal async Task GetUserBalanceAsync()
        {
            try
            {
                var request = new ConsultaSaldoConta24X7Request
                {
                    CodColigada = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoColigada)),
                    CodAgencia = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.CodigoAgencia)),
                    NroConta = Crypto.Decrypt(await _mauiResources.GetSecureStorageAsync(MemoryStates.Conta)),
                };

                string response = await _client.CallGatewayService(Endpoints.Gateway.ConsultaSaldoConta24X7, RequestType.POST, request);

                if (!string.IsNullOrWhiteSpace(response))
                {
                    var model = JsonConvert.DeserializeObject<ConsultaSaldoConta24X7Response>(response);
                    UserBalance = model.GetSaldoDisp.ToString("N2");
                }

                //[OK - PASSOU]
                //await _mauiResources.ShowAlertAsync("Saldo Atual", $"R$ {model.GetSaldoDisp.ToString("N2")}", "OK");
            }
            //catch (ObjectNotFoundException ex)
            //{
            //    Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetUserBalanceAsync() \n Empty Object Error: {ex.Message}");
            //    //if (!string.IsNullOrWhiteSpace(ex.JsonResponse))
            //    //{
            //    //    //ReivindicacaoListaResponseError error = JsonConvert.DeserializeObject<ReivindicacaoListaResponseError>(ex.JsonResponse);
            //    //    //await _mauiResources.ShowAlertAsync("Objeto Retornado: \n", error.Description, "OK");
            //    //}

            //    //else
            //    //    await _mauiResources.ShowAlertAsync("[GetUserBalanceAsync] Exception", ex.Message, "OK");
            //}
            catch (Exception ex)
            {
                Debug.WriteLine($"[DEBUG-ERROR] METHOD: GetUserBalanceAsync() \n {ex.Message}");
                await _mauiResources.ShowAlertAsync("Erro", ex.Message, "OK");
                throw;
            }
        }

        [RelayCommand]
        private async Task Logout()
        {
            try
            {
                await _client.CallAutbankService(Endpoints.Autbank.Sair, RequestType.GET);
                await _mauiResources.PopToRootAsync();
            }
            catch (Exception ex)
            {
                await _mauiResources.ShowAlertAsync("⚠️ Houve um erro: ", ex.Message, "OK");
            }
        }
    }
}
