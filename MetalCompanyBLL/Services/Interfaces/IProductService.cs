using MetalCompanyBLL.ViewModels.CustomerViewModels;
using MetalCompanyBLL.ViewModels.ProductViewModels;
using MetalCompanyBLL.ViewModels.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Services.Interfaces
{
    public interface IProductService
    {
        ReturnPaginatedData<ProductViewModel> GetAllProducts(int? PageSize, int? PageIndex, string? Search);
        Task<ProductViewModel?> GetProduct(int id);
        Task<bool> AddProduct(CreateEditProductViewModel Product);
        Task<bool> DeleteProduct(int id);
        Task<bool> UpdateProduct(int id, CreateEditProductViewModel UpdateProduct);
        Task<CreateEditProductViewModel?> GetProductToUpdate(int id);


    }
}
