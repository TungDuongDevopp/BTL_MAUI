using NganSach.Domain.Entities;
using NganSach.Core.Interfaces.Repositories;
using NganSach.Core.Interfaces.Usecases;

namespace NganSach.Core.Services
{
    public class ChiTietThuChiService : IChiTietThuChiService
    {
        private readonly IChiTietThuChiRepository _repository;

        public ChiTietThuChiService(IChiTietThuChiRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ChiTietThuChi>> GetAllByPhieuAsync(int maPhieu)
        {
            return await _repository.GetAllByPhieuAsync(maPhieu);
        }

        public async Task<ChiTietThuChi?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(ChiTietThuChi entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(ChiTietThuChi entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
