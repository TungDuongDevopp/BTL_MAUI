namespace NganSach.UI.Views.Admin;

public partial class AdminDashboardPage : ContentPage
{
    public AdminDashboardPage()
    {
        InitializeComponent();
    }

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        Preferences.Clear();
        await Shell.Current.GoToAsync("//login");
    }

    private async void CreateReceipt_Tapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("admin/receipts");
    }
}