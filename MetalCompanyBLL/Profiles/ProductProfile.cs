using AutoMapper;
using MetalCompanyBLL.ViewModels.ProductViewModels;
using MetalCompanyDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetalCompanyBLL.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductViewModel>()
                 .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.ProductType.ToString()))
                 .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit.ToString()));

            CreateMap<CreateEditProductViewModel, Product>()
                .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Unit)).ReverseMap();

         
        }

    }
}
