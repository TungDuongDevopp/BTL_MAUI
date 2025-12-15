using NganSach.Core.DTOs.NguoiDung;
using NganSach.UI.Services;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

public class AdminUserAddViewModel : BaseViewModel
{
    private readonly NguoiDungApiService _service;

    public NguoiDungRequest NewUser { get; set; } = new();

    public ICommand SaveCommand { get; }

    public AdminUserAddViewModel()
    {
        _service = new NguoiDungApiService();
        Title = "Thêm người dùng";

        SaveCommand = new Command(async () => await OnSave());
    }
    private async Task OnSave()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            var result = await _service.CreateAsync(NewUser);

            // result = (bool Success, string Message)
            if (!result.Success)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
                return;
            }

            await Application.Current.MainPage.DisplayAlert("Thành công", "Đã thêm người dùng!", "OK");

            await Shell.Current.GoToAsync("admin/users"); // quay lại danh sách
        }
        finally
        {
            IsBusy = false;
        }
    }

}
