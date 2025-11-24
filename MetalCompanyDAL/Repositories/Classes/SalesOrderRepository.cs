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
    public class SalesOrderRepository : ISalesOrderRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public SalesOrderRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(SalesOrder SalesOrder)=>await dbContext.AddAsync(SalesOrder);

        public void Delete(SalesOrder SalesOrder)=>dbContext.Remove(SalesOrder);

        public IQueryable<SalesOrder> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<SalesOrder, bool>>? condition = default)
        {
            if(condition is not null)
            {
                return dbContext.SalesOrders.Where(condition);
            }

            int Skip = (PageIndex.Value - 1) * 10;
            return dbContext.SalesOrders.Skip(Skip).Take(PageSize.Value);
        }

        public async Task<SalesOrder?> GetByIdAsync(int Id)
        {
            return await dbContext.SalesOrders.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(SalesOrder SalesOrder)=> dbContext.Update(SalesOrder);
    }
}