namespace NganSach.UI.Views.User;

public partial class UserDashboardPage : ContentPage
{
    public UserDashboardPage()
    {
        InitializeComponent();
      
    }

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        Preferences.Clear();
        await Shell.Current.GoToAsync("//login");
    }
    private async void ReadReceipts_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("user/receipts");
    }
    private async void ReadCategories_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("user/categories");
    }

}