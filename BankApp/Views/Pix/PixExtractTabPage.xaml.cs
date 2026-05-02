using BankApp.Core.ViewModels.Pix;
using BankApp.Views.App;
using BankApp.Views.Base;

namespace BankApp.Views.Pix;

public partial class PixExtractTabPage : BasePage
{
	public PixExtractTabPage(PixExtractTabViewModel vm) : base()
	{
        InitializeComponent();
        BindingContext = vm;
        Shell.SetTabBarIsVisible(this, false);
    }
}