using BankApp.Core.ViewModels;
using BankApp.Views.App;
using BankApp.Views.Base;
using Plugin.Maui.Biometric;

namespace BankApp.Views;

public partial class LoginPage : BasePage
{
    private readonly LoginViewModel _vm;

    public LoginPage(LoginViewModel vm) : base()
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(500);
        await LoadBiometricModal();

        await _vm.InitializeAsync();
    }

    private async void ClickedBiometricLogin(object sender, EventArgs e)
    {
        await LoadBiometricModal();
    }

    private async Task LoadBiometricModal()
    {
        var result = await BiometricAuthenticationService.Default.AuthenticateAsync(new AuthenticationRequest
        {
            AllowPasswordAuth = true,
            Title = "Bank",
            Subtitle = "Desbloqueie seu celular",
            NegativeText = " ",
        }, CancellationToken.None);

        if (result.Status is BiometricResponseStatus.Success)
        {
            await DisplayAlert("Sucesso", "Autenticação bem-sucedida!", "OK");
        }
        else
        {
            //await DisplayAlert("Falha", "Falha na autenticação!", "OK");
            //Application.Current.Quit();
        }
    }
}