using System.Collections.ObjectModel;
using System.Windows.Input;
using NganSach.Core.DTOs.DoiTuong;
using NganSach.UI.Services;
using Microsoft.Maui.Controls;

namespace NganSach.UI.Viewmodels;

public class AdminCustomersViewModel : BaseViewModel
{
    private readonly DoiTuongApiService _service;

    public ObservableCollection<DoiTuongResponse> Customers { get; } = new ObservableCollection<DoiTuongResponse>();

    public ICommand LoadCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand AddCommand { get; }

    public AdminCustomersViewModel() : this(new DoiTuongApiService()) { }

    public AdminCustomersViewModel(DoiTuongApiService service)
    {
        _service = service;
        Title = "Đối tượng";

        LoadCommand = new Command(async () => await ExecuteLoad());
        EditCommand = new Command<DoiTuongResponse>(async (c) => await ExecuteEdit(c));
        DeleteCommand = new Command<DoiTuongResponse>(async (c) => await ExecuteDelete(c));
        AddCommand = new Command(async () => await Shell.Current.GoToAsync("admin/customers/add"));
    }

    private async Task ExecuteLoad()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var list = await _service.GetAllAsync();
            Customers.Clear();
            foreach (var item in list) Customers.Add(item);
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", ex.Message, "OK");
        }
        finally { IsBusy = false; }
    }

    private async Task ExecuteEdit(DoiTuongResponse item)
    {
        if (item == null) return;
        await Shell.Current.GoToAsync($"admin/customers/edit?id={item.MaDT}");
    }

    private async Task ExecuteDelete(DoiTuongResponse item)
    {
        if (item == null) return;

        var confirm = await Application.Current.MainPage.DisplayAlert("Xác nhận", $"Xoá '{item.TenDT}'?", "Xóa", "Hủy");
        if (!confirm) return;

        var ok = await _service.DeleteAsync(item.MaDT);
        if (!ok)
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", "Xoá thất bại", "OK");
            return;
        }

        Customers.Remove(item);
        await Application.Current.MainPage.DisplayAlert("Thành công", "Đã xóa", "OK");
    }
}

