using MetalCompanyDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Helpers
{
    public static class CustomerHelperMethod
    {
        public static bool IsEmailExists(string email,IUnitOfWork unitOfWork)
        {
            var existing = unitOfWork.CustomerRepository.GetAll(condition: X=>X.Email == email);
            return existing.Any();
        }
        public static bool IsPhoneExists(string phone, IUnitOfWork unitOfWork)
        {
            var existing = unitOfWork.CustomerRepository.GetAll(condition:
                X => X.MainPhone == phone&&X.BackupPhone == phone);
            return existing.Any();
        }

        public static bool CutomerAvailableToDeleteOrUpdate(int CustomerId, IUnitOfWork unitOfWork)
        {
            var IsCustomerInWorkOrderNow = unitOfWork.WorkOrderRepository.GetAll(condition:
                X => X.CustomerId == CustomerId && X.CreatedAt < DateTime.Now);
            return IsCustomerInWorkOrderNow.Any();

        }
    }
}
