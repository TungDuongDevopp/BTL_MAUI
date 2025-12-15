using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminReceiptsPage : ContentPage
{
	public AdminReceiptsPage()
	{
		InitializeComponent();
        BindingContext = new ReceiptViewModel();
    }
}