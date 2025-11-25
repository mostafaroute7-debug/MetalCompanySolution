using MetalCompanyDAL.Entities.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MetalCompanyBLL.ViewModels.ProductViewModels
{
    public class CreateEditProductViewModel
    {

        public int Id { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        public ProductType Type { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        [RegularExpression(@"^(?!.*\s{2,})[A-Za-z\u0600-\u06FF]+(?:\s[A-Za-z\u0600-\u06FF]+)*$",
                     ErrorMessage = "الاسم يجب أن يكون عربي أو إنجليزي بدون أرقام وبدون أكثر من مسافة.")]
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]

        public string Unit { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]

        public decimal PricePerUnit { get; set; }

        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]
        public string Location { get; set; } = default!;
        public decimal? CostPerUnit { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]

        public decimal StockQuantity { get; set; }
        [Required(ErrorMessage = "يجب ادخال هذا الحقل")]

        public decimal ReorderLevel { get; set; }
        public decimal? LossPercentage { get; set; }

    


    }
}
