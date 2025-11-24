using MetalCompanyDAL.Data.Contexts;
using MetalCompanyDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyDAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MetalCompanyDbContext dbContext;

        public UnitOfWork(ICustomerRepository customerRepository,
            IInvoiceRepository invoiceRepository, 
            IProductRepository productRepository, 
            ISalesOrderLineRepository salesOrderLineRepository, 
            ISalesOrderRepository salesOrderRepository, 
            IStockRepository stockRepository, 
            IWorkOrderRepository workOrderRepository,
            MetalCompanyDbContext dbContext)
        {
            CustomerRepository = customerRepository;
            InvoiceRepository = invoiceRepository;
            ProductRepository = productRepository;
            SalesOrderLineRepository = salesOrderLineRepository;
            SalesOrderRepository = salesOrderRepository;
            StockRepository = stockRepository;
            WorkOrderRepository = workOrderRepository;
            this.dbContext = dbContext;
        }

        public ICustomerRepository CustomerRepository { get; }

        public IInvoiceRepository InvoiceRepository { get; }

        public IProductRepository ProductRepository { get; }

        public ISalesOrderLineRepository SalesOrderLineRepository { get; }

        public ISalesOrderRepository SalesOrderRepository { get; }

        public IStockRepository StockRepository { get; }

        public IWorkOrderRepository WorkOrderRepository { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await dbContext.SaveChangesAsync();
        }
    }
}
