using BankApp.Core.Constants;
using BankApp.Core.Utils.Converters;
using BankApp.Core.ViewModels;
using BankApp.Views.Pix.Key;
using BankApp.Constants;
using System.Diagnostics;

namespace BankApp.Views
{
    public partial class AppShell : Shell
    {
        private readonly AppShellViewModel _vm;

        public AppShell(AppShellViewModel vm)
        {
            InitializeComponent();

            #if IOS
                var height = DeviceDisplay.MainDisplayInfo.Height / DeviceDisplay.MainDisplayInfo.Density;
                double bottomMargin = height * 0.15; // 15% da altura da tela como exemplo
                FlyoutHeaderStack.Margin = new Thickness(0, 0, 0, bottomMargin);
            #endif

            _vm = vm;
            BindingContext = vm ?? throw new ArgumentNullException(nameof(vm));

            // Registro de rotas não visuais [Shell Routing]
            Routing.RegisterRoute($"{Routes.Token}", typeof(TokenPage)); // Essa rota é chamada dentro do fluxo de login, filha da LoginPage (auth/login/token)

            Routing.RegisterRoute($"{Routes.PixKeyDetail}", typeof(PixKeyDetailPage));
            Routing.RegisterRoute($"{Routes.PixKeyRegister}", typeof(PixKeyRegisterPage));

            // escuta navegação global
            this.Navigated += OnShellNavigated;
        }

        public AppShell() : this(Application.Current?.Handler?.MauiContext?.Services.GetService<AppShellViewModel>() ?? throw new InvalidOperationException("AppShellViewModel não foi encontrado no provedor de serviços."))
        {

        }

        //protected override void OnHandlerChanged()
        //{
        //    base.OnHandlerChanged();

        //    if (BindingContext == null && Application.Current?.Handler?.MauiContext != null)
        //    {
        //        BindingContext = Application.Current?.Handler?.MauiContext?.Services.GetService<AppShellViewModel>() ?? throw new InvalidOperationException("LoginViewModel não foi encontrado no provedor de serviços.");
        //    }
        //}

        private readonly List<string> _navigationStack = new();

        protected override void OnAppearing()
        {
            base.OnAppearing();
        }

        private async void OnShellNavigated(object sender, ShellNavigatedEventArgs e)
        {
            // nome da rota
            var pageName = Shell.Current.CurrentPage?.GetType().Name;

            // rota atual em tempo real
            var currentRoute = e.Current?.Location?.ToString();

            Debug.WriteLine("");
            Debug.WriteLine($"{currentRoute}", "CURRENT ROUTE");
            Debug.WriteLine($" ================== [Appearing] Page: {pageName} - Route: {currentRoute} ================== ");
            Debug.WriteLine("");

            if (currentRoute is Routes.Main)
                await HandleSecurityAuthentication(pageName, currentRoute);
        }


        protected override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            //Shell.Current.FlyoutIsPresented = false;
        }

        private async Task HandleSecurityAuthentication(string pageName, string currentRoute)
        {
            try
            {
                //Debug.WriteLine($"");
                //Debug.WriteLine($"");
                //Debug.WriteLine($"Page: {pageName} - Route: {currentRoute}");
                //Debug.WriteLine($"");
                //Debug.WriteLine($"");

                bool ProccessValidator = false;
                ProccessValidator = Converter.BooleanTryParse(Crypto.Decrypt(await SecureStorage.GetAsync(Steps.StepLogin))) ?? false;
                ProccessValidator = Converter.BooleanTryParse(Crypto.Decrypt(await SecureStorage.GetAsync(Steps.StepToken))) ?? false;

                if (ProccessValidator is false)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    await DisplayAlert("Segurança", "Possível tentativa de ataque detectada. Fluxo de navegação inválido [Steps].", "OK");
                    await Shell.Current.GoToAsync($"{Routes.Login}");
                }

                // Atualiza o saldo do cliente toda vez que navegar para tela dashboard;
                await _vm.InitializeAsync();

                //await Shell.Current.GoToAsync($"{Routes.Main}");
                //Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Segurança", $"Houve um erro na validação de Steps.\n {ex.Message}", "OK");
            }
        }
    }
}