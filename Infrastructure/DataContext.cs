using ACT.AccountGroups;
using Microsoft.EntityFrameworkCore;

namespace ACT.Infrastructure
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        public DataContext()
        {

        }

        #region ACT

        public DbSet<AccountGroup> AccountGroups { get; set; }

        #endregion

    }
}
