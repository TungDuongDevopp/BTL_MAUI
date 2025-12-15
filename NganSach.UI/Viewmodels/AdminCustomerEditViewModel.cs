using System.Windows.Input;
using NganSach.Core.DTOs.DoiTuong;
using NganSach.UI.Services;

namespace NganSach.UI.Viewmodels;

[QueryProperty(nameof(Id), "id")]
public class AdminCustomerEditViewModel : BaseViewModel
{
    private readonly DoiTuongApiService _service;
    public int Id { get; set; }

    private DoiTuongRequest _customer = new();
    public DoiTuongRequest Customer
    {
        get => _customer;
        set => SetProperty(ref _customer, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AdminCustomerEditViewModel()
    {
        _service = new DoiTuongApiService();
        SaveCommand = new Command(async () => await OnSave());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync("admin/customers"));
    }
   
    

    public async Task LoadCustomer()
    {
        if (Id <= 0) return;

        var data = await _service.GetByIdAsync(Id);
        if (data != null)
        {
            Customer = new DoiTuongRequest
            {
                TenDT = data.TenDT,
                LoaiDT = data.LoaiDT,
                SoDienThoai = data.SoDienThoai,
                DiaChi = data.DiaChi
            };
        }
    }

    private async Task OnSave()
    {
        var result = await _service.UpdateAsync(Id, Customer);
        if (result.Success)
        {
            await Application.Current.MainPage.DisplayAlert("Thành công", result.Message, "OK");
            await Shell.Current.GoToAsync("admin/customers");
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
        }
    }

    // === GỌI LOAD DATA KHI PAGE HIỆN ===
    public async void OnAppearing()
    {
        await LoadCustomer();
    }
}
