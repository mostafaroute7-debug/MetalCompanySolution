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
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public InvoiceRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(Invoice Invoice)=>await dbContext.AddAsync(Invoice);

        public void Delete(Invoice Invoice) => dbContext.Remove(Invoice);

        public IQueryable<Invoice> GetAll(int PageSize, int PageIndex)
        {
            int Skip = (PageIndex - 1) * 10;
            return dbContext.Invoices.Skip(Skip).Take(PageSize);
        }

        public async Task<Invoice?> GetByIdAsync(int Id)
        {
            return await dbContext.Invoices.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(Invoice Invoice) => dbContext.Update(Invoice);
    }
}
