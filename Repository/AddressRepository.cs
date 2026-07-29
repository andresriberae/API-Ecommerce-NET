using System;
using Ecommerce.Models;
using Ecommerce.Repository.IRepository;

namespace Ecommerce.Repository;

public class AddressRepository : IAddressRepository
{
    private readonly ApplicationDbContext _db;
    public AddressRepository(ApplicationDbContext db)
    {
        _db = db;
    }


    public ICollection<Address> GetAddresses()
    {
        return _db.Addresses.OrderBy(a => a.City).ToList();
    }

    public Address? GetAddress(int id)
    {
        return _db.Addresses.FirstOrDefault(a => a.Id == id);
    }


    public bool CreateAddress(Address address)
    {
        _db.Addresses.Add(address);
        return Save();
    }

    public ICollection<Address> GetAddressesByUser(string userId)
    {
        return _db.Addresses
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.City)
            .ToList();
    }

    public bool UpdateAddress(Address address)
    {
        _db.Addresses.Update(address);
        return Save();
    }

    public bool DeleteAddress(Address address)
    {
        _db.Addresses.Remove(address);
        return Save();
    }
    
    public bool SetDefaultAddress(int addressId, string userId)
    {
        // Obtener todas las direcciones del usuario
        var addresses = _db.Addresses
            .Where(a => a.UserId == userId)
            .ToList();

        // Quitar la dirección predeterminada anterior
        foreach (var address in addresses)
        {
            address.IsDefault = false;
        }

        // Buscar la nueva dirección predeterminada
        var selectedAddress = addresses
            .FirstOrDefault(a => a.Id == addressId);

        if (selectedAddress == null)
            return false;

        selectedAddress.IsDefault = true;

        return Save();
    }

    public bool Save()
    {
        return _db.SaveChanges() > 0 ? true : false;
    }
}
