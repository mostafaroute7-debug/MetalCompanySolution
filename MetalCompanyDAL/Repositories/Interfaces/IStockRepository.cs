using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface IStockRepository
    {
        IQueryable<Stock> GetAll(int PageSize, int PageIndex);
        Task<Stock?> GetByIdAsync(int Id);
        Task AddAsync(Stock Stock);
        void Update(Stock Stock);
        void Delete(Stock Stock);
    }
}
