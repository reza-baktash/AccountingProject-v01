using ACT.AccountGroups;
using ACT.Domain.IService;
using Microsoft.EntityFrameworkCore;

namespace ACT.Infrastructure.Service
{
    public class AccountGroupGroupService : IAccountGroupService
    {
        private readonly DataContext _context;

        public AccountGroupGroupService(DataContext context)
        {
            _context = context;
        }

        public async Task<AccountGroup?> GetByIdAsync(Guid id)
        {
            return await _context.AccountGroups.FindAsync(id);
        }

        public async Task<AccountGroup?> GetByCodeAsync(int code)
        {
            return await _context.AccountGroups
                .FirstOrDefaultAsync(a => a.Code == code);
        }

        public async Task<IEnumerable<AccountGroup>> GetAllAsync()
        {
            return await _context.AccountGroups
                .OrderBy(a => a.Code)
                .ToListAsync();
        }

        public async Task AddAsync(AccountGroup AccountGroup)
        {
            await _context.AccountGroups.AddAsync(AccountGroup);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(AccountGroup AccountGroup)
        {
            _context.AccountGroups.Update(AccountGroup);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(AccountGroup AccountGroup)
        {
            _context.AccountGroups.Remove(AccountGroup);
            await _context.SaveChangesAsync();
        }

    }
}

