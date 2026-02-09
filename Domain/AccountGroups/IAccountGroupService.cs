using ACT.AccountGroups;
using Domain.Dto;

namespace ACT.Domain.IService
{
    public interface IAccountGroupService
    {
        Task<AccountGroup> GetByIdAsync(Guid id);
        Task<AccountGroup> GetByCodeAsync(int code);
        Task<List<AccountGroupDto>> GetTreeAsync();
        Task AddAsync(AccountGroup data);
        Task UpdateAsync(AccountGroup data);
        Task DeleteAsync(AccountGroup data);
    }
}
