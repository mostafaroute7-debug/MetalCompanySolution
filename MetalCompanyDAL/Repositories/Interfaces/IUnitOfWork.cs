using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public ICustomerRepository CustomerRepository { get; }
        public IInvoiceRepository InvoiceRepository { get; }
        public IProductRepository ProductRepository { get; }
        public ISalesOrderLineRepository SalesOrderLineRepository { get; }
        public ISalesOrderRepository SalesOrderRepository { get; }
        public IStockRepository StockRepository { get; }
        public IWorkOrderRepository WorkOrderRepository { get; }

        public Task<int> SaveChangesAsync();
    }
}
