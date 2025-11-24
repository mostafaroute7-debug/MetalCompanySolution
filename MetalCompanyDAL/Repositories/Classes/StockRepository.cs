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
    public class StockRepository : IStockRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public StockRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(Stock Stock)=> await dbContext.AddAsync(Stock);

        public void Delete(Stock Stock)=>dbContext.Remove(Stock);

        public IQueryable<Stock> GetAll(int PageSize, int PageIndex)
        {
            int Skip = (PageIndex - 1) * 10;
            return dbContext.Stocks.Skip(Skip).Take(PageSize);
        }

        public async Task<Stock?> GetByIdAsync(int Id)
        {
            return await dbContext.Stocks.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(Stock Stock)=>dbContext.Update(Stock);
    }
}
