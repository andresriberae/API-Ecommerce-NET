using AutoMapper;
using Ecommerce.Models;
using Ecommerce.Models.Dtos;

namespace Ecommerce.Mapping;

public class AddressProfile : Profile
{
    public AddressProfile()
    {
        CreateMap<CreateAddressDto, Address>();

        CreateMap<UpdateAddressDto, Address>();

        CreateMap<Address, AddressDto>();
    }
}