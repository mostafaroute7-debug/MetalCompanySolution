using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.CustomerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;

namespace MetalCompanyPL.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly ICustomerService customerService;

        public CustomerController(ICustomerService customerService)
        {
            this.customerService = customerService;
        }
        public IActionResult Index(int PageIndex,string? Search)
        {
            var model = customerService.GetAllCustomers(10, PageIndex,Search);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_CustomersTable", model);

            return View(model);

        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrUpdateCustomerViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "أدخل البيانات بطربقه صحيحه");
                return View(nameof(Create), viewModel);
            }
            bool Result = await customerService.AddCustomer(viewModel);
            if(Result)
            {
                TempData["SuccessMessage"] = "تم اضافه العميل بنجاح";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ اُثناء اضافه العميل ,يجب ان يكون البريد الالتكرونى و الهاتف غير مسجلين لعميل من قبل";
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var Model = await customerService.GetCustomer(id);
            return View(Model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var Model = await customerService.GetCustomerToUpdate(id);
            return View(Model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,CreateOrUpdateCustomerViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "أدخل البيانات بطربقه صحيحه");
                return View(nameof(Edit), viewModel);
            }
            bool Result = await customerService.UpdateCustomer(id,viewModel);
            if (Result)
            {
                TempData["SuccessMessage"] = "تم تعديل العميل بنجاح";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ اُثناء تعديل العميل ,يجب ان يكون البريد الالتكرونى و الهاتف غير مسجلين لعميل من قبل";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var Model = await customerService.GetCustomer(id);
            return View(Model);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await customerService.DeleteCustomer(id);

            if (result)
                TempData["SuccessMessage"] = "تم حذف العميل بنجاح";
            else
                TempData["ErrorMessage"] = "حدث خطأ أثناء عملية الحذف";

            return RedirectToAction(nameof(Index));
        }
    }
}
