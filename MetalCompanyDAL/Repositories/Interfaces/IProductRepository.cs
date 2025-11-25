using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface IProductRepository
    {
        IQueryable<Product> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<Product, bool>>? condition = default);
        Task<Product?> GetByIdAsync(int Id);
        Task AddAsync(Product Product);
        void Update(Product Product);
        void Delete(Product Product);
    }
}
