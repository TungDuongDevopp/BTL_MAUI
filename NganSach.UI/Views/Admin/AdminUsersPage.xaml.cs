using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;

public partial class AdminUsersPage : ContentPage
{
    private readonly AdminUsersViewModel _vm;

    public AdminUsersPage()
    {
        InitializeComponent();

        _vm = new AdminUsersViewModel();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.LoadUsersCommand.CanExecute(null))
            _vm.LoadUsersCommand.Execute(null);
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("admin/users/add");
    }


}