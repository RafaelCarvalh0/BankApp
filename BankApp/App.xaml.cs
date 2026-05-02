using BankApp.Core.ViewModels;
using BankApp.Views;

namespace BankApp
{
    public partial class App : Application
    {

        public App(AppShellViewModel vm)
        {
            InitializeComponent();
            MainPage = new AppShell(vm);
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new LoginShell());
        //}

        //public void GoToMainShell()
        //{
        //    MainPage = new MainShell(); // Aqui está seu Flyout menu
        //}

        protected override void OnSleep()
        {
            // Chamado quando o app vai para segundo plano
        }
    }
}