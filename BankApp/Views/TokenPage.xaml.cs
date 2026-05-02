using BankApp.Core.ViewModels;
using BankApp.Views.App;
using BankApp.Views.Base;

namespace BankApp.Views;

public partial class TokenPage : BasePage
{
    private readonly TokenViewModel _vm;
    public TokenPage(TokenViewModel vm) : base()
	{
		InitializeComponent();
        BindingContext = vm;
        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        //Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
        //AuthFlowTracker.MarkStepAsCompleted(nameof(LoginPage));
    }
}