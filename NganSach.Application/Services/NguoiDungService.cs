using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Usecases;
using NganSach.Core.Interfaces.Repositories;

namespace NganSach.Core.Services;

public class NguoiDungService : INguoiDungService
{
    private readonly INguoiDungRepository _nguoiDungRepository;

    public NguoiDungService(INguoiDungRepository nguoiDungRepository)
    {
        _nguoiDungRepository = nguoiDungRepository;
    }

    public async Task<NguoiDung?> LoginAsync(string username, string password)
    {
        var user = await _nguoiDungRepository.GetByUsernameAsync(username);

        if (user == null)
            return null;

        // Nếu bạn dùng hash thì thay thế đoạn này
        if (user.MatKhau.Value != password)
            return null;

        return user;
    }

    public async Task<IEnumerable<NguoiDung>> GetAllUsersAsync()
    {
        return await _nguoiDungRepository.GetAllAsync();
    }

    public async Task<NguoiDung?> GetByIdAsync(int id)
    {
        return await _nguoiDungRepository.GetByIdAsync(id);
    }

    public async Task AddUserAsync(NguoiDung user)
    {
        await _nguoiDungRepository.AddAsync(user);
    }

    public async Task UpdateUserAsync(NguoiDung user)
    {
        await _nguoiDungRepository.UpdateAsync(user);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _nguoiDungRepository.DeleteAsync(id);
    }
}
