using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminSystemPage : ContentPage
{
	public AdminSystemPage()
	{
		InitializeComponent();
        BindingContext = new HeThongViewModel();
    }
}