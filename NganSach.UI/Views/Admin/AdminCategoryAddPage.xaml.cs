using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminCategoryAddPage : ContentPage
{
	public AdminCategoryAddPage()
	{
		InitializeComponent();
        BindingContext = new AdminCategoryAddViewModel();
    }
}