using MetalCompany.Controllers;
using MetalCompanyBLL.Services.Classes;
using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.AccountViewModels;
using MetalCompanyDAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MetalCompanyPL.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService accountService;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(IAccountService accountService, SignInManager<ApplicationUser> signInManager)
        {
            this.accountService = accountService;
            this.signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var User = accountService.ValidateUser(model);
            if (User is null)
            {
                ModelState.AddModelError("InvalidLogin", "غير مسموح الدخول");
                return View(model);
            }

            var Result = signInManager.PasswordSignInAsync(User,
                model.Password,true,
                false).Result;

            if (Result.IsNotAllowed)
                ModelState.AddModelError("InvalidLogin", "غير مسموح الدخول");
            if (Result.IsLockedOut)
                ModelState.AddModelError("InvalidLogin", "تم قفل المستخدم");
            if (Result.Succeeded)
                return RedirectToAction(nameof(CustomerController.Index), "Customer");

            ModelState.AddModelError("InvalidLogin", "Login Failed");
            return View(model);
        }
        #region Sign Out

        [HttpPost]
        public ActionResult Logout()
        {
            signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}
