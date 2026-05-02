using BankApp.Core.Interfaces;

namespace BankApp.Core.ViewModels.Pix
{
    public partial class PixExtractTabViewModel : BaseCore
    {
        private readonly IAppResourcesService _mauiResources;
        public PixExtractTabViewModel(IAppResourcesService mauiResources) : base(mauiResources)
        {
            _mauiResources = mauiResources ?? throw new ArgumentNullException(nameof(mauiResources));
        }


        //[RelayCommand]
        //private async Task GoToPixKeysScreen()
        //{
        //    await _mauiResources.NavigateToAsync(route: $"//{Routes.PixRegisterKeyMain}", animate: true/*, new Dictionary<string, object> { { "isAuthenticated", true } }*/);
        //}
    }
}
