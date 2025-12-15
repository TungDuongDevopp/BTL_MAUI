using NganSach.Core.DTOs.HeThong;
using NganSach.Core.Services;
using NganSach.UI.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace NganSach.UI.Viewmodels;

public class HeThongViewModel : INotifyPropertyChanged
{
    private readonly HeThongApiService _service;

    public ObservableCollection<HeThongResponse> Logs { get; } = new();

    public HeThongViewModel()
    {
        _service = new HeThongApiService();
        _ = LoadData();
    }

    public async Task LoadData()
    {
        var list = await _service.GetAllAsync();

        Logs.Clear();
        foreach (var item in list)
            Logs.Add(item);
    }

    public event PropertyChangedEventHandler PropertyChanged;
}