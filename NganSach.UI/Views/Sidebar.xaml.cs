using NganSach.UI.Viewmodels;
using System.ComponentModel;

namespace NganSach.UI.Views;

public partial class Sidebar : ContentView, INotifyPropertyChanged
{
    private string _activeRoute;

    public string ActiveRoute
    {
        get => _activeRoute;
        set
        {
            if (_activeRoute != value)
            {
                _activeRoute = value;
                Preferences.Set("ActiveRoute", value);
                OnPropertyChanged(nameof(ActiveRoute));
                // refresh lại ItemsSource để converter chạy lại
                OnPropertyChanged(nameof(AdminMenus));
                OnPropertyChanged(nameof(UserMenus));
            }
        }
    }

    public List<MenuItemModel> AdminMenus { get; set; }
    public List<MenuItemModel> UserMenus { get; set; }

    public Sidebar()
    {
        InitializeComponent();
    #if ANDROID
        HamburgerButton.IsVisible = true;
        SidebarPanel.TranslationX = -260;   // ẩn menu mặc định
    #else
            HamburgerButton.IsVisible = false;
            SidebarPanel.TranslationX = 0;      // hiện menu mặc định
    #endif
        InitMenus();
        InitRole();
        BindingContext = this;
    }
    private async void OpenSidebarTapped(object sender, EventArgs e)
    {
#if ANDROID
        await SidebarPanel.TranslateTo(0, 0, 220, Easing.CubicOut);
#endif
    }
    private async void CloseSidebar()
    {
#if ANDROID
        await SidebarPanel.TranslateTo(-260, 0, 220, Easing.CubicIn);
#endif
    }

    private void InitMenus()
    {
        AdminMenus = new()
        {
            new MenuItemModel { Icon="🏠", Title="Tổng Quan", Route="admin/dashboard" },
            new MenuItemModel { Icon="👤", Title="Người dùng", Route="admin/users" },
            new MenuItemModel { Icon="🗂️", Title="Danh mục thu chi", Route="admin/categories" },
            new MenuItemModel { Icon="📄", Title="Phiếu thu chi", Route="admin/receipts" },
            new MenuItemModel { Icon="📋", Title="Chi tiết thu chi", Route="admin/receipt-details" },
            new MenuItemModel { Icon="⚙️", Title="Hệ thống", Route="admin/system" },
            new MenuItemModel { Icon="👥", Title="Đối tượng", Route="admin/customers" },
            new MenuItemModel { Icon="🔑", Title="Phân quyền", Route="admin/roles"}
        };

        UserMenus = new()
        {
            new MenuItemModel { Icon="🏠", Title="Trang chủ", Route="user/dashboard" },
            new MenuItemModel { Icon="📄", Title="Phiếu thu chi", Route="user/receipts" },
            new MenuItemModel { Icon="📋", Title="Chi tiết thu chi", Route="user/receipt-details" },
            new MenuItemModel { Icon="🗂️", Title="Danh mục thu chi", Route="user/categories" }
        };
    }

    private void InitRole()
    {
        var role = Preferences.Get("UserRole", 0);
        var username = Preferences.Get("Username", "User");

        if (role == 1)
        {
            AdminSidebar.IsVisible = true;
            UserSidebar.IsVisible = false;
            LblAdminUserName.Text = username;
            ActiveRoute = Preferences.Get("ActiveRoute", "admin/dashboard");
        }
        else
        {
            AdminSidebar.IsVisible = false;
            UserSidebar.IsVisible = true;
            LblNormalUserName.Text = username;
            ActiveRoute = Preferences.Get("ActiveRoute", "user/dashboard");
        }
    }

    private void MenuTapped(object sender, TappedEventArgs e)
    {
        var route = e.Parameter?.ToString();

        Preferences.Set("ActiveRoute", route);
        ActiveRoute = route;
        // Navigate
        Shell.Current.GoToAsync(route);

        CloseSidebar();
    }

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        Preferences.Clear();
        await Shell.Current.GoToAsync("//login");
    }
}
