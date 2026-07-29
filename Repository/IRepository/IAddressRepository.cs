using System;
using Ecommerce.Models;

namespace Ecommerce.Repository.IRepository;

public interface IAddressRepository
{
    //Listar Direcciones
    ICollection<Address> GetAddresses();

    Address? GetAddress(int id);
    
    ICollection<Address> GetAddressesByUser(string userId);

    bool CreateAddress(Address address);

    bool UpdateAddress(Address address);

    bool DeleteAddress(Address address);

    bool SetDefaultAddress(int addressId, string userId);

    bool Save();
}
