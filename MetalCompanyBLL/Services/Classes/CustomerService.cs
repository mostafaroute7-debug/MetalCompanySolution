using AutoMapper;
using MetalCompanyBLL.Helpers;
using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.CustomerViewModels;
using MetalCompanyBLL.ViewModels.Shared;
using MetalCompanyDAL.Entities;
using MetalCompanyDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Services.Classes
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CustomerService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<bool> AddCustomer(CreateOrUpdateCustomerViewModel customer)
        {
            try
            {
                if (CustomerHelperMethod.IsEmailExists(customer.Email, unitOfWork)
                    || CustomerHelperMethod.IsPhoneExists(customer.MainPhone, unitOfWork)||
                    CustomerHelperMethod.IsPhoneExists(customer.BackupPhone, unitOfWork))
                    return  false;

                var MappedCustomer = mapper.Map<Customer>(customer);
                await unitOfWork.CustomerRepository.AddAsync(MappedCustomer);
                return await unitOfWork.SaveChangesAsync() > 0;

            }
            catch
            {
                return  false;
            }
        }

        public async Task<bool> DeleteCustomer(int id)
        {
            try
            {
                if (CustomerHelperMethod.CutomerAvailableToDeleteOrUpdate(id, unitOfWork))
                    return false;

                var CustomerWorkOrders = unitOfWork.WorkOrderRepository.GetAll(condition:X=>X.CustomerId == id);
                if (CustomerWorkOrders.Any())
                {
                    foreach (var CustomerWorkOrder in CustomerWorkOrders)
                    {
                        unitOfWork.WorkOrderRepository.Delete(CustomerWorkOrder);
                    }
                }

                var CustomerSalesOrders = unitOfWork.SalesOrderRepository.GetAll(condition:
                    X => X.CustomerId == id);

                if (CustomerSalesOrders.Any())
                {
                    foreach(var CustomerSalesOrder in CustomerSalesOrders)
                    {
                        unitOfWork.SalesOrderRepository.Delete(CustomerSalesOrder);
                    }
                }

                var Customer =await unitOfWork.CustomerRepository.GetByIdAsync(id);

                unitOfWork.CustomerRepository.Delete(Customer);

                return await unitOfWork.SaveChangesAsync()>0;

            }
            catch
            {
                return false;
            }
        }

        public ReturnPaginatedData<CustomerViewModel> GetAllCustomers(int? PageSize, int? PageIndex,string? Search)
        {
            var Repo = unitOfWork.CustomerRepository;
            if(PageIndex == 0)
            {
                PageIndex = 1;
            }
            IQueryable<Customer> Customers;
            if (Search is not null)
            {
                Customers = Repo.GetAll(PageSize, PageIndex,
                    X=>X.Name.ToLower().Contains(Search.ToLower())||
                    X.Id.ToString().Contains(Search.ToLower())||
                    X.Address.ToString().Contains(Search.ToLower())||
                    X.MainPhone.ToString().Contains(Search.ToLower()));
            }
            else
            {
                Customers = Repo.GetAll(PageSize, PageIndex);
            }

            if (!Customers.Any() || Customers is null) return new ReturnPaginatedData<CustomerViewModel>()
            {
                PageIndex = PageIndex.Value,
                PageSize = 0,
                Data = [],
                TotalCount = 0,
                TotalPages = 0
            };
            var MappedCustomers  = mapper.Map<IEnumerable<CustomerViewModel>>(Customers);



            var ReturnData = new ReturnPaginatedData<CustomerViewModel>()
            {
                PageIndex = PageIndex.Value,
                PageSize = MappedCustomers.Count(),
                Data = MappedCustomers.ToList(),
                TotalCount = Repo.CountCustomer(),
                TotalPages = (int)Math.Ceiling((double)Repo.CountCustomer() / PageSize.Value)
            };


            return ReturnData;
        }

        public async Task<CustomerViewModel?> GetCustomer(int id)
        {
            var Customer = await unitOfWork.CustomerRepository.GetByIdAsync(id);
            if (Customer == null) return null;
            var MappedCustomer = mapper.Map<CustomerViewModel>(Customer);
            return MappedCustomer;
        }

        public async Task<CreateOrUpdateCustomerViewModel?> GetCustomerToUpdate(int id)
        {
            var Customer = await unitOfWork.CustomerRepository.GetByIdAsync(id);
            if (Customer == null) return null;
            var MappedCustomer = mapper.Map<CreateOrUpdateCustomerViewModel>(Customer);
            return MappedCustomer; 
        }

        public async Task<bool> UpdateCustomer(int id, CreateOrUpdateCustomerViewModel UpdateCustomer)
        {
            try
            {
                var Repo = unitOfWork.CustomerRepository;
                if (CustomerHelperMethod.CutomerAvailableToDeleteOrUpdate(id, unitOfWork))
                    return false;

                var EmailExisting = unitOfWork.CustomerRepository.GetAll(
                    condition: X => X.Email == UpdateCustomer.Email && X.Id == id);

                var PhoneExisting = unitOfWork.CustomerRepository.GetAll(
                   condition: X => X.MainPhone == UpdateCustomer.MainPhone&&
                   X.MainPhone == UpdateCustomer.BackupPhone && X.BackupPhone == UpdateCustomer.MainPhone &&
                   X.BackupPhone == UpdateCustomer.BackupPhone
                   && X.Id == id);

                var Customer = await Repo.GetByIdAsync(id);

                if(Customer == null) return false;

                var MappedCustomer = mapper.Map(UpdateCustomer, Customer);

                MappedCustomer.UpdatedAt = DateTime.Now;

                Repo.Update(MappedCustomer);
                return await unitOfWork.SaveChangesAsync() > 0;

            } 
            catch
            {
                return false;
            }
        }
    }
}
