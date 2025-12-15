using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminCustomerPage : ContentPage
{
    private readonly AdminCustomersViewModel _vm;
    public AdminCustomerPage()
    {
        InitializeComponent();
        _vm = new AdminCustomersViewModel();
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.LoadCommand.CanExecute(null))
            _vm.LoadCommand.Execute(null);
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("admin/customers/add");
    }
}
