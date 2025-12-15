using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminCategoriesPage : ContentPage
{
	public AdminCategoriesPage()
	{
		InitializeComponent();
        BindingContext = new AdminCategoriesViewModel();  

    }
}