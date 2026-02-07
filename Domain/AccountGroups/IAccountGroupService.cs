using ACT.AccountGroups;

namespace ACT.Domain.IService
{
    public interface IAccountGroupService
    {
        Task<AccountGroup> GetByIdAsync(Guid id);
        Task<AccountGroup> GetByCodeAsync(int code);
        Task<IEnumerable<AccountGroup>> GetAllAsync();
        Task AddAsync(AccountGroup data);
        Task UpdateAsync(AccountGroup data);
        Task DeleteAsync(AccountGroup data);
    }
}
