using BankApp.Core.ViewModels.Pix.Key;
using BankApp.Views.Base;

namespace BankApp.Views.Pix.Key;

public partial class PixKeyDetailPage : BasePage
{
	public PixKeyDetailPage(PixKeyDetailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}