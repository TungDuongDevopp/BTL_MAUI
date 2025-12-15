using NganSach.Core.DTOs.NguoiDung;
using NganSach.UI.Services;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

[QueryProperty(nameof(UserId), "id")]
public class AdminUserEditViewModel : BaseViewModel
{
    private readonly NguoiDungApiService _service;

    public int UserId { get; set; }

    private NguoiDungUpdateRequest _user = new();
    public NguoiDungUpdateRequest User
    {
        get => _user;
        set => SetProperty(ref _user, value);
    }

    public ICommand SaveCommand { get; }

    public AdminUserEditViewModel()
    {
        _service = new NguoiDungApiService();
        SaveCommand = new Command(async () => await OnSave());
    }

    public async Task LoadUser()
    {
        var data = await _service.GetByIdAsync(UserId);

        if (data != null)
        {
            User = new NguoiDungUpdateRequest
            {
                HoTen = data.HoTen,
                Email = data.Email,
                MaQuyen = data.MaQuyen
            };
        }
    }

    private async Task OnSave()
    {
        var result = await _service.UpdateAsync(UserId, User);

        if (result.Success)
        {
            await Application.Current.MainPage.DisplayAlert("Thành công", "Đã cập nhật", "OK");
            await Shell.Current.GoToAsync("admin/users");   // quay lại danh sách
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
        }
    }
}
