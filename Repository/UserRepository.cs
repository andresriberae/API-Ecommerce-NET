using System;
using AutoMapper;
using Ecommerce.Models;
using Ecommerce.Repository.IRepository;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Repository;

public class UserRepository : IUserRepository
{

    public readonly ApplicationDbContext _db;
    private string? secretKey;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IMapper _mapper;

    public UserRepository(
        ApplicationDbContext db, 
        IConfiguration configuration, 
        UserManager<ApplicationUser> userManager, 
        RoleManager<IdentityRole> roleManager, 
        IMapper mapper)
    {
        _db = db;
        secretKey = configuration.GetValue<string>("ApiSettings:SecretKey");
        _userManager = userManager;
        _roleManager = roleManager;
        _mapper = mapper;
    }

     public ApplicationUser? GetUser(string id)
    {
        return _db.ApplicationUsers.FirstOrDefault(u => u.Id == id);
    }

    public ICollection<ApplicationUser> GetUsers()
    {
        return _db.ApplicationUsers.OrderBy(u => u.UserName).ToList();
    }

    public bool IsUniqueUser(string username)
    {
        throw new NotImplementedException();
    }
}
