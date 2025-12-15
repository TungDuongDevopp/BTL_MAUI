using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminUserEditPage : ContentPage
{
	public AdminUserEditPage()
	{
		InitializeComponent();
        BindingContext = new AdminUserEditViewModel();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is AdminUserEditViewModel vm)
        {
            await vm.LoadUser();    
        }
    }
}