using AutoMapper;
using MetalCompanyBLL.ViewModels.CustomerViewModels;
using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Profiles
{
    public class CustomerProfile:Profile
    {
        public CustomerProfile()
        {
            CreateMap<CreateOrUpdateCustomerViewModel, Customer>().ReverseMap();
            CreateMap<Customer, CustomerViewModel>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<CustomerViewModel, Customer>();
        }
    }
}
