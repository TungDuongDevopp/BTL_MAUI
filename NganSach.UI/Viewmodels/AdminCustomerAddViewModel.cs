using System.Windows.Input;
using NganSach.Core.DTOs.DoiTuong;
using NganSach.UI.Services;

namespace NganSach.UI.Viewmodels;

public class AdminCustomerAddViewModel : BaseViewModel
{
    private readonly DoiTuongApiService _service;

    private DoiTuongRequest _newCustomer = new();
    public DoiTuongRequest NewCustomer
    {
        get => _newCustomer;
        set => SetProperty(ref _newCustomer, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public AdminCustomerAddViewModel()
    {
        _service = new DoiTuongApiService();
        Title = "Thêm đối tượng";

        SaveCommand = new Command(async () => await OnSave());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync("admin/customers"));
    }

    private async Task OnSave()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            var result = await _service.CreateAsync(NewCustomer);

            if (!result.Success)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
                return;
            }

            await Application.Current.MainPage.DisplayAlert("Thành công", result.Message, "OK");
            await Shell.Current.GoToAsync("admin/customers");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
