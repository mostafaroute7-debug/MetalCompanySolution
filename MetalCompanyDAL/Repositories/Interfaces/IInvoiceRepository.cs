using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        IQueryable<Invoice> GetAll(int PageSize, int PageIndex);
        Task<Invoice?> GetByIdAsync(int Id);
        Task AddAsync(Invoice Invoice);
        void Update(Invoice Invoice);
        void Delete(Invoice Invoice);
    }
}
