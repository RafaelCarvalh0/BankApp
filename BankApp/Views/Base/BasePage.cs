using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Utils.Converters;
using BankApp.PlatformServices;
using BankApp.Constants;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Views.Base
{
    public class BasePage : ContentPage, IQueryAttributable
    {
        public BasePage()
        {
            //Shell.Current.Navigated += async (s, e) =>
            //{
            //    var currentPage = Shell.Current.CurrentPage;
            //    var currentRoute = e.Current.Location.ToString();
            //    var pageName = currentPage?.GetType().Name;

            //    // ✅ só executa para a página visível
            //    if (pageName != nameof(LoginPage) && pageName != nameof(TokenPage))
            //    {
            //        await HandleSecurityAuthentication(pageName, currentRoute);
            //    }
            //};

            //ActivityIndicatorAsync();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            //var pageName = GetType().Name;
            //var currentRoute = Shell.Current.CurrentState?.Location.ToString();

            #region OLD - NAVEGA CORRETAMENTE, MAS SÓ ENTREGA A ROTA ATUAL (NÃO TRAZ A HIERARQUIA)

            //var currentPage = Shell.Current.CurrentPage;
            //var pageName = currentPage?.GetType().Name;

            //// Se quiser pegar a rota registrada no Shell:
            //var shellItem = Shell.Current.CurrentItem?.CurrentItem as ShellSection;
            //var shellContent = shellItem?.CurrentItem as ShellContent;
            //var currentRoute = shellContent?.Route ?? pageName;

            //Debug.WriteLine("");
            //Debug.WriteLine($"CURRENT REAL ROUTE: {currentRoute}");
            //Debug.WriteLine($" ================== [Appearing] Page: {pageName} - Route: {currentRoute} ================== ");
            //Debug.WriteLine("");

            #endregion

            await ActivityIndicatorAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        private async Task ActivityIndicatorAsync()
        {
            try
            {
                // Guarda o conteúdo original da página
                var originalContent = Content;

                // Cria um grid "wrapper"
                var grid = new Grid();

                // Adiciona o conteúdo original como primeira camada
                if (originalContent != null)
                    grid.Add(originalContent);

                // Cria o ActivityIndicator global
                var activityIndicator = new ActivityIndicator
                {
                    Color = Color.FromArgb("#003C71"),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    WidthRequest = 200,
                    HeightRequest = 200
                };

                // Faz o binding do IsRunning e IsVisible do ViewModel
                activityIndicator.SetBinding(ActivityIndicator.IsRunningProperty, "IsBusy");
                activityIndicator.SetBinding(ActivityIndicator.IsVisibleProperty, "IsVisible");

                // Adiciona como última camada (fica "sobre" os outros elementos)
                grid.Add(activityIndicator);

                // Substitui o conteúdo da página
                Content = grid;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[BasePage] Erro ao carregar ActivityIndicator: {ex.Message}");
            }
        }


        // Interceptor of params by navigation
        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (BindingContext is IQueryParameterReceiver acceptQueryParameters && query is not null)
            {
                var queryParameters = query.ToDictionary(kv => kv.Key, kv => kv.Value);
                acceptQueryParameters.ApplyQueryAttributes(queryParameters);
            }
        }

    }
}
