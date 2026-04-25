using ShippingCalc.Domain.Entities;

namespace ShippingCalc.Domain.Interfaces;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByUsernameAsync(string username);
}
