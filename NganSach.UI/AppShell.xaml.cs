using NganSach.UI.Views;
using NganSach.UI.Views.Admin;
using NganSach.UI.Views.User;

namespace NganSach.UI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("login", typeof(LoginPage));

        // ADMIN
        Routing.RegisterRoute("admin/dashboard", typeof(AdminDashboardPage));
        Routing.RegisterRoute("admin/categories", typeof(AdminCategoriesPage));
        Routing.RegisterRoute("admin/customers", typeof(AdminCustomerPage));
        Routing.RegisterRoute("admin/receipts", typeof(AdminReceiptsPage));
        Routing.RegisterRoute("admin/receipt-details", typeof(AdminReceiptDetailsPage));
        Routing.RegisterRoute("admin/roles", typeof(AdminRolesPage));
        Routing.RegisterRoute("admin/system", typeof(AdminSystemPage));
        Routing.RegisterRoute("admin/users", typeof(AdminUsersPage));
        Routing.RegisterRoute("admin/users/add", typeof(AdminUserAddPage));
        Routing.RegisterRoute("admin/users/edit", typeof(AdminUserEditPage));
        Routing.RegisterRoute("admin/customers/add", typeof(AdminCustomerAddPage));
        Routing.RegisterRoute("admin/customers/edit", typeof(AdminCustomerEditPage));
        Routing.RegisterRoute("admin/categories/add", typeof(AdminCategoryAddPage));
        Routing.RegisterRoute("admin/categories/edit", typeof(AdminCategoryEditPage));
        Routing.RegisterRoute("admin/receipts/add", typeof(AdminReceiptAddPage));
        Routing.RegisterRoute("admin/receipts/edit", typeof(AdminReceiptEditPage));

        // USER
        Routing.RegisterRoute("user/dashboard", typeof(UserDashboardPage));
        Routing.RegisterRoute("user/categories", typeof(UserCategoriesPage));
        Routing.RegisterRoute("user/receipts", typeof(UserReceiptsPage));
        Routing.RegisterRoute("user/receipt-details", typeof(UserReceiptDetailsPage));
      
    }
}
