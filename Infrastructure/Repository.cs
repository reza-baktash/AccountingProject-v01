using ACT.Domain;
using Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACT.Infrastructure
{
    public abstract class Repository<T> : IRepository<T> where T : BaseEntity, new()
    {
        protected readonly DataContext db;
        private readonly DbSet<T> dbSet;

        public Repository()
        {
            db = new DataContext();
            dbSet = db.Set<T>();
        }

        public virtual async Task<ResultDto> SaveAsync()
        {
            ResultDto result = new();
            try
            {
                result.Error = new(await db.SaveChangesAsync(), "عملیات با موفقیت انجام شد");
            }
            catch (Exception ex)
            {
                result.Error = new(ex.HResult, ex.Message);
            }
            return result;
        }
    }

}
