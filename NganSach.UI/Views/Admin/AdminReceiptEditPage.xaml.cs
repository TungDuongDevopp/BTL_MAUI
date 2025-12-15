using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.UI.Viewmodels;

namespace NganSach.UI.Views.Admin;


public partial class AdminReceiptEditPage : ContentPage
{
    public AdminReceiptEditPage()
    {
        InitializeComponent();
        BindingContext = new ReceiptEditViewModel();
    }
}

