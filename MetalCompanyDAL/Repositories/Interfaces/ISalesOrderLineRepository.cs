using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface ISalesOrderLineRepository
    {
        IQueryable<SalesOrderLine> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<SalesOrderLine, bool>>? condition = default);
        Task<SalesOrderLine?> GetByIdAsync(int Id);
        Task AddAsync(SalesOrderLine SalesOrderLine);
        void Update(SalesOrderLine SalesOrderLine);
        void Delete(SalesOrderLine SalesOrderLine);
    }
}
