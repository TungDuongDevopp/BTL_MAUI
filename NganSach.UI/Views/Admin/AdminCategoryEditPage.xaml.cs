using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminCategoryEditPage : ContentPage
{
    private AdminCategoryEditViewModel _vm;
    public AdminCategoryEditPage()
	{
		InitializeComponent();
        _vm = new AdminCategoryEditViewModel();
        BindingContext = _vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Load();
    }
}