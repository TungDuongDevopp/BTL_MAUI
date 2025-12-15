using NganSach.Core.DTOs.DanhMucThuChi;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace NganSach.UI.Viewmodels;

public class AdminCategoriesViewModel : INotifyPropertyChanged
{
    public ObservableCollection<DanhMucThuChiResponse> Categories { get; set; }
        = new ObservableCollection<DanhMucThuChiResponse>();

    private readonly DanhMucThuChiApiService _api;

    public ICommand LoadCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand AddCommand { get; }

    public AdminCategoriesViewModel()
    {
        _api = new DanhMucThuChiApiService();

        LoadCommand = new Command(async () => await LoadData());
        DeleteCommand = new Command<DanhMucThuChiResponse>(async (item) => await Delete(item));
        EditCommand = new Command<DanhMucThuChiResponse>(async (item) => await GoToEdit(item));
        AddCommand = new Command(async () => await GoToAdd());

        Task.Run(async () => await LoadData());
    }

    private async Task LoadData()
    {
        Categories.Clear();

        var list = await _api.GetAll();
        foreach (var item in list)
            Categories.Add(item);
    }

    private async Task Delete(DanhMucThuChiResponse item)
    {
        if (item == null) return;

        bool confirm = await App.Current.MainPage.DisplayAlert(
            "Xác nhận",
            $"Xóa danh mục '{item.TenDanhMuc}'?",
            "Có", "Không");

        if (!confirm) return;

        var ok = await _api.Delete(item.MaDM);
        if (ok)
        {
            Categories.Remove(item);
        }
    }

    private async Task GoToEdit(DanhMucThuChiResponse item)
    {
        await Shell.Current.GoToAsync($"admin/categories/edit?MaDM={item.MaDM}");
    }

    private async Task GoToAdd()
    {
        await Shell.Current.GoToAsync("admin/categories/add");
    }

    public event PropertyChangedEventHandler PropertyChanged;
}

