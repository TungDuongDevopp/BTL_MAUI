using NganSach.Core.DTOs.Auth;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;
namespace NganSach.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly INguoiDungRepository _repo;

        public AuthService(INguoiDungRepository repo)
        {
            _repo = repo;
        }

        public async Task<AuthResponse?> LoginAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);

            if (user == null ||
            string.IsNullOrWhiteSpace(user.MatKhau.Value) ||
            user.MatKhau.Value != password ||
            !user.TrangThai)
                    {
                        return null;
                    }

            return new AuthResponse
            {
                UserId = user.MaND,
                Username = user.TenDangNhap,
                HoTen = user.HoTen.Value??"",
                Email = user.Email.Value??"",
                RoleId = user.MaQuyen
            };
        }
    }
}
