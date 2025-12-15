using NganSach.Core.DTOs.ChiTietThuChi;
using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.UI.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

[QueryProperty(nameof(Receipt), "ReceiptData")]
public class ReceiptAddViewModel : BaseViewModel
{
    private readonly ReceiptApiService _api;

    public PhieuThuChiRequest Receipt { get; set; }
    public ObservableCollection<ChiTietThuChiRequest> Details { get; set; }

    public ICommand SaveCommand { get; }
    public ICommand AddDetailCommand { get; }
    public ICommand RemoveDetailCommand { get; }

    public ReceiptAddViewModel()
    {
        Title = "Thêm phiếu thu / chi";

        _api = new ReceiptApiService();

        Receipt = new PhieuThuChiRequest();
        Details = new ObservableCollection<ChiTietThuChiRequest>();

        SaveCommand = new Command(async () => await Save());
        AddDetailCommand = new Command(AddDetail);
        RemoveDetailCommand = new Command<ChiTietThuChiRequest>(RemoveDetail);
    }

    private void AddDetail()
    {
        Details.Add(new ChiTietThuChiRequest
        {
            MaDM = 0,
            SoTien = 0,
            NoiDung = string.Empty
        });
    }

    private void RemoveDetail(ChiTietThuChiRequest item)
    {
        if (item != null)
            Details.Remove(item);
    }

    private async Task Save()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            // VALIDATION
            if (Details.Count == 0)
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Phiếu phải có ít nhất 1 chi tiết.", "OK");
                return;
            }

            if (Receipt.LoaiPhieu != "THU" && Receipt.LoaiPhieu != "CHI")
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", "Loại phiếu phải là THU hoặc CHI.", "OK");
                return;
            }

            // Gán chi tiết vào request
            Receipt.ChiTiet = Details.ToList();

            var result = await _api.CreateAsync(Receipt);

            if (result.Success)
            {
                await Shell.Current.GoToAsync("admin/receipts");
            }
            else
            {
                await App.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
            }
        }
        catch (Exception ex)
        {
            await App.Current.MainPage.DisplayAlert("Lỗi", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
