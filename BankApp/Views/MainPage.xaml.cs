using BankApp.Core.ViewModels;
using BankApp.Views.App;
using BankApp.Views.Base;

namespace BankApp.Views;

public partial class MainPage : BasePage
{
    private readonly MainViewModel _vm;
    public MainPage(MainViewModel vm) : base()
    {
        InitializeComponent();
        BindingContext = vm;
        _vm = vm;

        //Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }

    //protected override void OnDisappearing()
    //{
    //    base.OnDisappearing();
    //    //BindingContext = null;
    //}
}