using BankApp.Constants;
using BankApp.Core.Interfaces;
using CommunityToolkit.Mvvm.Input;

namespace BankApp.Core.ViewModels.Pix
{
    public partial class PixKeyTabViewModel : BaseCore
    {
        private readonly IAppResourcesService _mauiResources;
        public PixKeyTabViewModel(IAppResourcesService mauiResources) : base(mauiResources)
        {
            _mauiResources = mauiResources ?? throw new ArgumentNullException(nameof(mauiResources));
        }

        [RelayCommand]
        private async Task GoToPixKeyScreen()
        {
            await _mauiResources.NavigateToAsync(route: $"{Routes.PixKeyDetail}", animate: true/*, new Dictionary<string, object> { { "isAuthenticated", true } }*/);
        }
    }
}
