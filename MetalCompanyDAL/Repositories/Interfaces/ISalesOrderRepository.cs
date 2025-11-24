using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface ISalesOrderRepository
    {
        IQueryable<SalesOrder> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<SalesOrder, bool>>? condition = default);
        Task<SalesOrder?> GetByIdAsync(int Id);
        Task AddAsync(SalesOrder SalesOrder);
        void Update(SalesOrder SalesOrder);
        void Delete(SalesOrder SalesOrder);
    }
}
