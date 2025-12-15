using NganSach.Core.DTOs.ChiTietThuChi;
using NganSach.Core.DTOs.PhieuThuChi;
using NganSach.UI.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

[QueryProperty(nameof(Receipt), "ReceiptData")]
public class ReceiptEditViewModel : BaseViewModel
{
    private readonly ReceiptApiService _api;

    private PhieuThuChiResponse _receipt;
    public PhieuThuChiResponse Receipt
    {
        get => _receipt;
        set
        {
            SetProperty(ref _receipt, value);
            LoadDetails();
        }
    }

    public ObservableCollection<ChiTietThuChiRequest> Details { get; set; }

    public ICommand SaveCommand { get; }
    public ICommand AddDetailCommand { get; }
    public ICommand RemoveDetailCommand { get; }

    public ReceiptEditViewModel()
    {
        Title = "Chỉnh sửa phiếu";

        _api = new ReceiptApiService();
        Details = new ObservableCollection<ChiTietThuChiRequest>();

        SaveCommand = new Command(async () => await Save());
        AddDetailCommand = new Command(AddDetail);
        RemoveDetailCommand = new Command<ChiTietThuChiRequest>(RemoveDetail);
    }

    private void LoadDetails()
    {
        Details.Clear();

        if (Receipt?.ChiTiet == null)
            return;

        foreach (var c in Receipt.ChiTiet)
        {
            Details.Add(new ChiTietThuChiRequest
            {
                MaDM = c.MaDM,
                SoTien = c.SoTien,
                NoiDung = c.NoiDung ?? ""
            });
        }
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
            if (Details.Count == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Phiếu phải có ít nhất 1 chi tiết.", "OK");
                return;
            }

            if (Receipt.LoaiPhieu != "THU" && Receipt.LoaiPhieu != "CHI")
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Loại phiếu phải là THU hoặc CHI.", "OK");
                return;
            }

            var req = new PhieuThuChiRequest
            {
                NgayLap = Receipt.NgayLap,
                LoaiPhieu = Receipt.LoaiPhieu,
                MaND = Receipt.MaND,
                MaDT = Receipt.MaDT,
                GhiChu = Receipt.GhiChu,
                ChiTiet = Details.ToList()
            };

            var result = await _api.UpdateAsync(Receipt.MaPhieu, req);

            if (result.Success)
            {
                await Shell.Current.GoToAsync("admin/receipts");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", result.Message, "OK");
            }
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
}
