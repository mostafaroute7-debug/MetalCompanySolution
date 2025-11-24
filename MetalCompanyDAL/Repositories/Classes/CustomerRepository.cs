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
    public class CustomerRepository : ICustomerRepository
    {
        private readonly MetalCompanyDbContext dbContext;

        public CustomerRepository(MetalCompanyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(Customer customer)=>await dbContext.AddAsync(customer);

        public int CountCustomer()
        {
            return dbContext.Customers.Count();
        }

        public void Delete(Customer customer) => dbContext.Remove(customer);

        public IQueryable<Customer> GetAll(int? PageSize = 10, int? PageIndex = 1, Expression<Func<Customer, bool>>? condition = default)
        {
            if(condition is not null)
            {
                int Skip = (PageIndex.Value - 1) * 10;
                return dbContext.Customers.Where(condition).Skip(Skip).Take(PageSize.Value);
            }
            if(PageSize is not null&& PageIndex is not null)
            {
                int Skip = (PageIndex.Value - 1) * 10;
                return dbContext.Customers.Skip(Skip).Take(PageSize.Value);
            }
            else
            {
                return dbContext.Customers;
            }
        }

        public async Task<Customer?> GetByIdAsync(int Id)
        {
            return await dbContext.Customers.Where(X => X.Id == Id).FirstOrDefaultAsync();
        }

        public void Update(Customer customer) => dbContext.Update(customer);
    }
}
