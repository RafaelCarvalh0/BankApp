using BankApp.Constants;
using BankApp.Core.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace BankApp.Core.ViewModels.Pix.Key
{
    public partial class PixKeyDetailViewModel : BaseCore
    {
        private readonly IAppResourcesService _mauiResources;
        public PixKeyDetailViewModel(IAppResourcesService mauiResources) : base(mauiResources)
        {
            _mauiResources = mauiResources ?? throw new ArgumentNullException(nameof(mauiResources));
        }

        [RelayCommand]
        private async Task GoToPixKeyRegisterScreen()
        {
            await _mauiResources.NavigateToAsync(route: $"{Routes.PixKeyRegister}", animate: true/*, new Dictionary<string, object> { { "isAuthenticated", true } }*/);
        }
    }
}
