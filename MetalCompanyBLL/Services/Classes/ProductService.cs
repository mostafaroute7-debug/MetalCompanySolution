using AutoMapper;
using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.ProductViewModels;
using MetalCompanyBLL.ViewModels.Shared;
using MetalCompanyDAL.Entities;
using MetalCompanyDAL.Repositories.Interfaces;

namespace MetalCompanyBLL.Services.Classes
{
    public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
    {
        public async Task<ProductViewModel?> GetProduct(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (product == null) return null;

            var mappedProduct = _mapper.Map<ProductViewModel>(product);
            return mappedProduct;
        }
        public async Task<bool> AddProduct(CreateEditProductViewModel productVM)
        {
            try
            {
                if (productVM == null)
                    return false;

                if (!ValidateProductBusinessRules(productVM))
                    return false;

                var stock = new Stock
                {
                    QuantityAvailable = productVM.StockQuantity,
                    Location = productVM.Location,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                await _unitOfWork.StockRepository.AddAsync(stock);
                await _unitOfWork.SaveChangesAsync(); 

                var product = _mapper.Map<Product>(productVM);

                product.StockId = stock.Id;
                product.CreatedAt = DateTime.Now;
                product.UpdatedAt = DateTime.Now;

                //product.SalesOrderLines = new List<SalesOrderLine>();
                //product.WorkOrders = new List<WorkOrder>();

                await _unitOfWork.ProductRepository.AddAsync(product);

                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public ReturnPaginatedData<ProductViewModel> GetAllProducts(int? PageSize, int? PageIndex, string? Search)
        {
            if (PageIndex == null || PageIndex == 0)
                  PageIndex = 1;
            if (PageSize == null || PageSize == 0)
                  PageSize = 10; 

            IQueryable<Product> products;

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(Search))
            {
                var searchTerm = Search.Trim().ToLower();
                products = _unitOfWork.ProductRepository.GetAll(PageSize, PageIndex,
                    x => x.Name.ToLower().Contains(searchTerm) ||
                          x.Id.ToString().Contains(searchTerm) ||
                          x.Unit.ToString().ToLower().Contains(searchTerm));
            }
            else
                products = _unitOfWork.ProductRepository.GetAll(PageSize, PageIndex);

            if (!products.Any() || products == null)
                return new ReturnPaginatedData<ProductViewModel>()
                {
                    PageIndex = PageIndex.Value,
                    PageSize = 0,
                    Data = new List<ProductViewModel>(),
                    TotalCount = 0,
                    TotalPages = 0
                };

            var mappedProducts = _mapper.Map<IEnumerable<ProductViewModel>>(products);

            // Get total count for pagination (without pagination for count)
            int totalCount;
            if (!string.IsNullOrWhiteSpace(Search))
            {
                var searchTerm = Search.Trim().ToLower();
                totalCount = _unitOfWork.ProductRepository.GetAll(condition:
                    x => x.Name.ToLower().Contains(searchTerm) ||
                         x.Id.ToString().Contains(searchTerm) ||
                         x.Unit.ToString().ToLower().Contains(searchTerm))
                    .Count();
            }
            else
                totalCount = _unitOfWork.ProductRepository.GetAll().Count();

            var returnData = new ReturnPaginatedData<ProductViewModel>()
            {
                PageIndex = PageIndex.Value,
                PageSize = mappedProducts.Count(),
                Data = mappedProducts.ToList(),
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / PageSize.Value)
            };

            return returnData;
        }
        public async Task<bool> DeleteProduct(int id)
        {
            try
            {
                var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
                if (product == null)
                    return false;

                var hasSalesOrderLines = _unitOfWork.SalesOrderLineRepository.GetAll(
                    condition: x => x.ProductId == id).Any();

                var hasWorkOrders = _unitOfWork.WorkOrderRepository.GetAll(
                    condition: x => x.ProductId == id).Any();

                if (hasSalesOrderLines || hasWorkOrders)
                       return false;

                _unitOfWork.ProductRepository.Delete(product);

                var stock = await _unitOfWork.StockRepository.GetByIdAsync(product.StockId);
                if (stock != null)
                    _unitOfWork.StockRepository.Delete(stock);

                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public  async Task<CreateEditProductViewModel?> GetProductToUpdate(int id)
        {
            var Product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (Product == null) return null;
            var MappedProduct = _mapper.Map<CreateEditProductViewModel>(Product);
            return MappedProduct;
        }

        public async Task<bool> UpdateProduct(int id, CreateEditProductViewModel updateProduct)
        {
            try
            {
                var repo = _unitOfWork.ProductRepository;

                var existingProduct = await repo.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    Console.WriteLine($"Product with ID {id} not found");
                    return false;
                }

                // Validate business rules
                if (!ValidateProductBusinessRules(updateProduct))
                {
                    Console.WriteLine("Business rules validation failed");
                    return false;
                }

                var stock = await _unitOfWork.StockRepository.GetByIdAsync(existingProduct.StockId);
                if (stock != null)
                {
                    stock.QuantityAvailable = updateProduct.StockQuantity;
                    stock.Location = updateProduct.Location; 
                    stock.UpdatedAt = DateTime.Now;
                    _unitOfWork.StockRepository.Update(stock);
                    Console.WriteLine($"Stock updated for product {id}");
                }
                else
                {
                    Console.WriteLine($"Stock not found for product {id}");
                    return false;
                }

                var mappedProduct = _mapper.Map(updateProduct, existingProduct);
                mappedProduct.UpdatedAt = DateTime.Now;

                repo.Update(mappedProduct);
                Console.WriteLine($"Product {id} updated successfully");

                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #region ProductHelperMethod

        private bool ValidateProductBusinessRules(CreateEditProductViewModel product)
        {
            if (product.PricePerUnit <= 0)
                return false;

            if (product.CostPerUnit.HasValue && product.CostPerUnit <= 0)
                return false;

            if (product.StockQuantity < 0)
                return false;

            if (product.ReorderLevel < 0)
                return false;

            if (product.LossPercentage.HasValue && (product.LossPercentage < 0 || product.LossPercentage > 100))
                return false;

            return true;
        }

        #endregion
    }
}
