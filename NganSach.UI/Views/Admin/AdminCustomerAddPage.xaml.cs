using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminCustomerAddPage : ContentPage
{
	public AdminCustomerAddPage()
	{
		InitializeComponent();
        BindingContext = new AdminCustomerAddViewModel();
    }
}