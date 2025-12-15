using NganSach.UI.Services;
using System.ComponentModel;

namespace NganSach.UI.Viewmodels;

public class LoginViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private readonly LoginService _loginService;
    private string _username;
    private string _password;
    private bool _isBusy;

    // ======= ẨN/HIỆN MẬT KHẨU =======
    private bool _isPasswordHidden = true;
    public bool IsPasswordHidden
    {
        get => _isPasswordHidden;
        set
        {
            _isPasswordHidden = value;
            OnPropertyChanged(nameof(IsPasswordHidden));
            OnPropertyChanged(nameof(PasswordEyeIcon));
        }
    }

    public string PasswordEyeIcon => IsPasswordHidden ? "eye_off.png" : "eye.png";

    public Command TogglePasswordCommand { get; }

    // ==================================

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(nameof(Username)); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(nameof(Password)); }
    }

    public bool IsBusy
    {
        get => _isBusy;
        set { _isBusy = value; OnPropertyChanged(nameof(IsBusy)); }
    }

    public Command LoginCommand { get; }

    public LoginViewModel()
    {
        _loginService = new LoginService();
        LoginCommand = new Command(async () => await Login());

        // KHỞI TẠO COMMAND ẨN/HIỆN MẬT KHẨU
        TogglePasswordCommand = new Command(() =>
        {
            IsPasswordHidden = !IsPasswordHidden;
        });
    }

    private async Task Login()
    {
        if (IsBusy) return;
        IsBusy = true;

        var result = await _loginService.LoginAsync(Username, Password);

        IsBusy = false;

        if (result == null)
        {
            await Application.Current!.MainPage.DisplayAlert("Lỗi", "Sai tài khoản hoặc mật khẩu", "OK");
            return;
        }

        Preferences.Set("UserRole", result.RoleId);
        Preferences.Set("Username", result.Username);

        if (result.RoleId == 1)
            await Shell.Current.GoToAsync("admin/dashboard");
        else
            await Shell.Current.GoToAsync("user/dashboard");
    }

    private void OnPropertyChanged(string name)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
