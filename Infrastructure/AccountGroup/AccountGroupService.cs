using ACT.AccountGroups;
using ACT.Domain.IService;
using Domain.Dto;
using Microsoft.EntityFrameworkCore;

namespace ACT.Infrastructure.Service
{
    public class AccountGroupService : IAccountGroupService
    {
        private readonly DataContext _context;

        public AccountGroupService(DataContext context)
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

        public async Task<List<AccountGroupDto>> GetTreeAsync()
        {
            var allGroups = await _context.AccountGroups
                .OrderBy(a => a.Code)
                .ToListAsync();

            var lookup = allGroups.ToDictionary(x => x.ID, x => new AccountGroupDto
            {
                ID = x.ID,
                Code = x.Code,
                Title = x.Title,
                ParentID = x.ParentID,
                LevelCode = x.LevelCode,
                Children = new List<AccountGroupDto>()
            });

            List<AccountGroupDto> rootNodes = new List<AccountGroupDto>();
            foreach (var group in lookup.Values)
            {
                if (group.ParentID != null && lookup.ContainsKey(group.ParentID.Value))
                {
                    lookup[group.ParentID.Value].Children.Add(group);
                }
                else
                {
                    rootNodes.Add(group);
                }
            }

            return rootNodes;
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

