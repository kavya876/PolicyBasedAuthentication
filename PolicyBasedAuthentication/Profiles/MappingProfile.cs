using AutoMapper;
using DataAccess.Entities;
using Models.DTOs;

namespace ECommerceWithEmail.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<CustomerDto, Customer>().ReverseMap();


        }
    }
}