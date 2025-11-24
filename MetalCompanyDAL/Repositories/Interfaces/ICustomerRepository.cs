using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        IQueryable<Customer> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<Customer, bool>>? condition = default);
        Task<Customer?> GetByIdAsync(int Id);
        Task AddAsync(Customer customer);
        void Update(Customer customer);
        void Delete(Customer customer);
        int CountCustomer();
    }
}
