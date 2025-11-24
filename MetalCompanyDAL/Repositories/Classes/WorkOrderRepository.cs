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
    public class WorkOrderRepository : IWorkOrderRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public WorkOrderRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(WorkOrder WorkOrder)=>await dbContext.AddAsync(WorkOrder);

        public void Delete(WorkOrder WorkOrder) => dbContext.Remove(WorkOrder);

        public IQueryable<WorkOrder> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<WorkOrder, bool>>? condition = default)
        {
            if(condition is not null)
            {
                return dbContext.WorkOrders.Where(condition);
            }
            int Skip = (PageIndex.Value - 1) * 10;
            return dbContext.WorkOrders.Skip(Skip).Take(PageSize.Value);
        }

        public async Task<WorkOrder?> GetByIdAsync(int Id)
        {
            return await dbContext.WorkOrders.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(WorkOrder WorkOrder)=>dbContext.Update(WorkOrder);
    }
}
