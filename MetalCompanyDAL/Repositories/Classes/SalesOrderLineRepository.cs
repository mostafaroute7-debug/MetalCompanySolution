using MetalCompanyDAL.Data.Contexts;
using MetalCompanyDAL.Entities;
using MetalCompanyDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public IQueryable<SalesOrderLine> GetAll(int PageSize, int PageIndex)
        {
            int Skip = (PageIndex - 1) * 10;
            return dbContext.SalesOrderLines.Skip(Skip).Take(PageSize);
        }

        public async Task<SalesOrderLine?> GetByIdAsync(int Id)
        {
            return await dbContext.SalesOrderLines.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(SalesOrderLine SalesOrderLine)=>dbContext.Update(SalesOrderLine);
    }
}
