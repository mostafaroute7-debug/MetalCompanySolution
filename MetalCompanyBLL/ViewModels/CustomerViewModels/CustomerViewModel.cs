using MetalCompanyDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.ViewModels.CustomerViewModels
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string Type { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? TaxNumber { get; set; }
        public string Address { get; set; } = default!;
        public string MainPhone { get; set; } = default!;
        public string BackupPhone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Notes { get; set; }
    }
}
