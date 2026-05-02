using BankApp.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("BankApp.Tests")]

namespace BankApp.Core.ViewModels
{
    public partial class BaseCore : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private bool isVisible;

        public BaseCore(IAppResourcesService mauiResources)
        {

        }
    }
}
