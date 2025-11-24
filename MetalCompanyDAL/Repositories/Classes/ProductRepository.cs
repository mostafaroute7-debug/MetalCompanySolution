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
    public class ProductRepository : IProductRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public ProductRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(Product Product)=>await dbContext.AddAsync(Product);

        public void Delete(Product Product)=>dbContext.Remove(Product);

        public IQueryable<Product> GetAll(int PageSize, int PageIndex)
        {
            int Skip = (PageIndex - 1) * 10;
            return dbContext.Products.Skip(Skip).Take(PageSize);
        }

        public async Task<Product?> GetByIdAsync(int Id)
        {
            return await dbContext.Products.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(Product Product)=>dbContext.Update(Product);
    }
}
