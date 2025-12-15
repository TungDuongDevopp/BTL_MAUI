using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.UI.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

public class ReceiptViewModel : BaseViewModel
{
    private readonly ReceiptApiService _api;

    public ObservableCollection<PhieuThuChiResponse> Receipt { get; set; }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    public ReceiptViewModel()
    {
        Title = "Quản lý phiếu thu / chi";

        _api = new ReceiptApiService();
        Receipt = new ObservableCollection<PhieuThuChiResponse>();

        LoadCommand = new Command(async () => await LoadData());
        AddCommand = new Command(async () => await GoToAdd());
        EditCommand = new Command<PhieuThuChiResponse>(async (item) => await GoToEdit(item));
        DeleteCommand = new Command<PhieuThuChiResponse>(async (item) => await Delete(item));

        Task.Run(async () => await LoadData());
    }

    // ============================
    // LOAD DATA
    // ============================
    private async Task LoadData()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            Receipt.Clear();
            var data = await _api.GetAllAsync();

            foreach (var item in data)
                Receipt.Add(item);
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

    // ============================
    // DELETE
    // ============================
    private async Task Delete(PhieuThuChiResponse item)
    {
        if (item == null) return;

        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Xác nhận",
            $"Bạn có chắc muốn xóa phiếu {item.MaPhieu}?",
            "Xóa", "Hủy"
        );

        if (!confirm) return;

        var result = await _api.DeleteAsync(item.MaPhieu);

        if (result.Success)
        {
            Receipt.Remove(item);
        }
        else
        {
            await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
        }
    }


    // ============================
    // NAVIGATE TO ADD PAGE
    // ============================
    private async Task GoToAdd()
    {
        await Shell.Current.GoToAsync("admin/receipts/add");
    }

    // ============================
    // NAVIGATE TO EDIT PAGE
    // ============================
    private async Task GoToEdit(PhieuThuChiResponse item)
    {
        if (item == null) return;

        await Shell.Current.GoToAsync(
            "admin/receipts/edit",
            new Dictionary<string, object>
            {
                { "ReceiptData", item }
            });
    }
}
