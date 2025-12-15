using NganSach.Core.DTOs.NguoiDung;
using NganSach.UI.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

public class AdminUsersViewModel : BaseViewModel
{
    private readonly NguoiDungApiService _service;

    public ObservableCollection<NguoiDungResponse> Users { get; }
        = new ObservableCollection<NguoiDungResponse>();

    public ICommand LoadUsersCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    public AdminUsersViewModel() : this(new NguoiDungApiService()) { }

    public AdminUsersViewModel(NguoiDungApiService service)
    {
        _service = service;
        Title = "Quản lý người dùng";

        LoadUsersCommand = new Command(async () => await ExecuteLoadUsersCommand());
        EditCommand = new Command<NguoiDungResponse>(async (u) => await OnEditUser(u));
        DeleteCommand = new Command<NguoiDungResponse>(async (u) => await OnDeleteUser(u));
    }

    private async Task ExecuteLoadUsersCommand()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            var list = await _service.GetAllAsync();

            Users.Clear();
            foreach (var u in list)
                Users.Add(u);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OnEditUser(NguoiDungResponse user)
    {
        if (user == null) return;

        await Shell.Current.GoToAsync($"admin/users/edit?id={user.MaND}");

    }

    private async Task OnDeleteUser(NguoiDungResponse user)
    {
        if (user == null) return;

        var confirm = await Application.Current.MainPage.DisplayAlert(
            "Xác nhận",
            $"Bạn có chắc muốn xóa '{user.HoTen}'?",
            "Xóa", "Hủy");

        if (!confirm) return;

        // TODO: Gọi API xóa thật
        await _service.DeleteAsync(user.MaND);

        Users.Remove(user);

        await Application.Current.MainPage.DisplayAlert("Thành công", "Đã xóa!", "OK");
    }
}
