using NganSach.Core.DTOs.DanhMucThuChi;
using System.ComponentModel;
using System.Windows.Input;

public class AdminCategoryAddViewModel : INotifyPropertyChanged
{
    private readonly DanhMucThuChiApiService _api;

    public string TenDanhMuc { get; set; }
    public string Loai { get; set; }
    public string MoTa { get; set; }

    public List<string> LoaiOptions { get; set; } = new() { "THU", "CHI" };

    public ICommand SaveCommand { get; }

    public AdminCategoryAddViewModel()
    {
        _api = new DanhMucThuChiApiService();
        SaveCommand = new Command(async () => await Save());
    }

    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(TenDanhMuc) || string.IsNullOrEmpty(Loai))
        {
            await Shell.Current.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin.", "OK");
            return;
        }

        var req = new DanhMucThuChiRequest
        {
            TenDanhMuc = TenDanhMuc,
            Loai = Loai,
            MoTa = MoTa
        };

        var ok = await _api.Create(req);

        if (ok)
        {
            await Shell.Current.DisplayAlert("Thành công", "Đã thêm danh mục!", "OK");
            await Shell.Current.GoToAsync("admin/categories");
        }
        else
        {
            await Shell.Current.DisplayAlert("Lỗi", "Không thể thêm danh mục.", "OK");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
}
