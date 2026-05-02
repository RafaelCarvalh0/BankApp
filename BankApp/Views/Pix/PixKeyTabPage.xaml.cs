using BankApp.Core.ViewModels.Pix;
using BankApp.Views.Base;

namespace BankApp.Views.Pix;

public partial class PixKeyTabPage : BasePage
{
	public PixKeyTabPage(PixKeyTabViewModel vm)
	{
        InitializeComponent();
        BindingContext = vm;
    }
}