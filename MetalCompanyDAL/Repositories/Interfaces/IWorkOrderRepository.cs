using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface IWorkOrderRepository
    {
        IQueryable<WorkOrder> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<WorkOrder, bool>>? condition = default);
        Task<WorkOrder?> GetByIdAsync(int Id);
        Task AddAsync(WorkOrder WorkOrder);
        void Update(WorkOrder WorkOrder);
        void Delete(WorkOrder WorkOrder);
    }
}
