using MetalCompanyBLL.ViewModels.CustomerViewModels;
using MetalCompanyBLL.ViewModels.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Services.Interfaces
{
    public interface ICustomerService
    {
        ReturnPaginatedData<CustomerViewModel> GetAllCustomers(int? PageSize,int? PageIndex,string? Search);
        Task<CustomerViewModel?> GetCustomer(int id);
        Task<bool> AddCustomer(CreateOrUpdateCustomerViewModel customer);
        Task<bool> DeleteCustomer(int id);
        Task<bool> UpdateCustomer(int id, CreateOrUpdateCustomerViewModel UpdateCustomer);
        Task<CreateOrUpdateCustomerViewModel?> GetCustomerToUpdate(int id);

    }
}
