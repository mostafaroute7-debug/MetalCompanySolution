using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.ViewModels.CustomerViewModels
{
    public class CreateOrUpdateCustomerViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        public CustomerType Type { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        [RegularExpression(@"^(?!.*\s{2,})[A-Za-z\u0600-\u06FF]+(?:\s[A-Za-z\u0600-\u06FF]+)*$",
                    ErrorMessage = "الاسم يجب أن يكون عربي أو إنجليزي بدون أرقام وبدون أكثر من مسافة.")]
        public string Name { get; set; } = default!;
        public string? TaxNumber { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        public string Address { get; set; } = default!;
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        [Phone(ErrorMessage = "طريقه خاطئة لادخال رقم الهاتف")]
        public string MainPhone { get; set; } = default!;
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        [Phone(ErrorMessage = "طريقه خاطئة لادخال رقم الهاتف")]
        public string BackupPhone { get; set; } = default!;
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        [EmailAddress(ErrorMessage = "طريقه خاطئة لادخال البريد الالكترونى")]
        public string Email { get; set; } = default!;
        public string? Notes { get; set; }
    }
}
