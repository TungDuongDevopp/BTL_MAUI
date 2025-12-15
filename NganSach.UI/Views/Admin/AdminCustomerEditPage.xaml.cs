
using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;


public partial class AdminCustomerEditPage : ContentPage
{

    private AdminCustomerEditViewModel _vm;

    public AdminCustomerEditPage()
    {
        InitializeComponent();
        _vm = new AdminCustomerEditViewModel();
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.OnAppearing();  // load customer
    }

}
