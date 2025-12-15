using NganSach.Core.DTOs.DanhMucThuChi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

[QueryProperty(nameof(MaDM), "MaDM")]
public class AdminCategoryEditViewModel : INotifyPropertyChanged
{
    private readonly DanhMucThuChiApiService _api;

    public int MaDM { get; set; }

    public string TenDanhMuc { get; set; }
    public string Loai { get; set; }
    public string MoTa { get; set; }

    public ICommand SaveCommand { get; }

    public AdminCategoryEditViewModel()
    {
        _api = new DanhMucThuChiApiService();
        SaveCommand = new Command(async () => await Save());
    }

    public async void Load()
    {
        var item = await _api.GetById(MaDM);
        if (item != null)
        {
            TenDanhMuc = item.TenDanhMuc;
            Loai = item.Loai;
            MoTa = item.MoTa;
            OnPropertyChanged(nameof(TenDanhMuc));
            OnPropertyChanged(nameof(Loai));
            OnPropertyChanged(nameof(MoTa));
        }
    }

    private async Task Save()
    {
        var req = new DanhMucThuChiRequest
        {
            TenDanhMuc = TenDanhMuc,
            Loai = Loai,
            MoTa = MoTa
        };

        var ok = await _api.Update(MaDM, req);
        if (ok)
        {
            await Shell.Current.GoToAsync("admin/categories");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged(string name)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

