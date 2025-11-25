using MetalCompanyDAL.Data.Contexts;
using MetalCompanyDAL.Entities;
using MetalCompanyDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Classes
{
    public class SalesOrderLineRepository : ISalesOrderLineRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public SalesOrderLineRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(SalesOrderLine SalesOrderLine)=>await dbContext.AddAsync(SalesOrderLine);

        public void Delete(SalesOrderLine SalesOrderLine) => dbContext.Remove(SalesOrderLine);

   
        public IQueryable<SalesOrderLine> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<SalesOrderLine, bool>>? condition = default)
        {
            if (condition is not null)
            {
                int Skip = (PageIndex.Value - 1) * 10;
                return dbContext.SalesOrderLines.Where(condition).Skip(Skip).Take(PageSize.Value);
            }
            if (PageSize is not null && PageIndex is not null)
            {
                int Skip = (PageIndex.Value - 1) * 10;
                return dbContext.SalesOrderLines.Skip(Skip).Take(PageSize.Value);
            }
            else
            {
                return dbContext.SalesOrderLines;
            }
        }


        public async Task<SalesOrderLine?> GetByIdAsync(int Id)
        {
            return await dbContext.SalesOrderLines.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(SalesOrderLine SalesOrderLine)=>dbContext.Update(SalesOrderLine);
    }
}
