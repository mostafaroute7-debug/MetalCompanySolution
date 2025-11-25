using MetalCompanyBLL.Services.Classes;
using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.ProductViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MetalCompanyPL.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        public IActionResult Index(int PageIndex, string? Search)
        {
            var model = _productService.GetAllProducts(10, PageIndex, Search);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_ProductsTable", model);

            return View(model);

        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateEditProductViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var err in error.Value.Errors)
                    {
                        Console.WriteLine($"Field: {error.Key}, Error: {err.ErrorMessage}");
                    }
                }
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = "Validation errors: " + string.Join(", ", errors);
            }
            bool Result = await _productService.AddProduct(viewModel);
            if (Result)
            {
                TempData["SuccessMessage"] = "تم اضافه العميل بنجاح";
            }
            else
            {
                TempData["ErrorMessage"] = " حدث خطأ اُثناء اضافه الصنف";
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var Model = await _productService.GetProduct(id);
            return View(Model);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _productService.DeleteProduct(id);

            if (result)
                TempData["SuccessMessage"] = "تم حذف الصنف بنجاح";
            else
                TempData["ErrorMessage"] = "حدث خطأ أثناء عملية الحذف";

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var Model = await _productService.GetProduct(id);
            return View(Model);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var Model = await _productService.GetProductToUpdate(id);
            return View(Model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, CreateEditProductViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "أدخل البيانات بطربقه صحيحه");
                return View(nameof(Edit), viewModel);
            }
            bool Result = await _productService.UpdateProduct(id, viewModel);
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

    }
}
