using MetalCompanyBLL.Services.Interfaces;
using MetalCompanyBLL.ViewModels.AccountViewModels;
using MetalCompanyDAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Services.Classes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;


        public AccountService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public ApplicationUser? ValidateUser(LoginViewModel LoginViewModel)
        {
            var User = _userManager.FindByEmailAsync(LoginViewModel.Email).Result;
            var isValid = _userManager.CheckPasswordAsync(User, LoginViewModel.Password).Result;

            return isValid ? User : null;
        }
    }
}
