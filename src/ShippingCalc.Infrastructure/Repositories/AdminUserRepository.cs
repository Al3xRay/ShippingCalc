using Microsoft.EntityFrameworkCore;
using ShippingCalc.Domain.Entities;
using ShippingCalc.Domain.Interfaces;
using ShippingCalc.Infrastructure.Data;

namespace ShippingCalc.Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly AppDbContext _context;

    public AdminUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminUser?> GetByUsernameAsync(string username)
    {
        var user = await _context.AdminUsers
            .FirstOrDefaultAsync(u => u.Username == username);

        return user;
    }
}
