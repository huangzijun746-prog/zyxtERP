using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Infrastructure.Services;

public interface IRolePermissionInitializer
{
    Task InitializeAsync();
}

public class RolePermissionInitializer : IRolePermissionInitializer
{
    private readonly AppDbContext _db;

    public RolePermissionInitializer(AppDbContext db)
    {
        _db = db;
    }

    public async Task InitializeAsync()
    {
        await _db.Database.MigrateAsync();
        await UpdateCompanyToFashionAsync();
    }

    private async Task UpdateCompanyToFashionAsync()
    {
        var company = await _db.Companies.FirstOrDefaultAsync();
        if (company != null)
        {
            company.Name = "时尚服饰有限公司";
            company.ShortName = "时尚服饰";
            await _db.SaveChangesAsync();
        }
    }
}