using Microsoft.EntityFrameworkCore;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Domain.Enums;
using SmartCollaboration.Infrastructure.Data;

namespace SmartCollaboration.Infrastructure.Services;

public interface IDemoDataSeeder
{
    Task SeedAsync();
}

public class DemoDataSeeder : IDemoDataSeeder
{
    private readonly AppDbContext _db;
    private static readonly DateTime SeedTime = new(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc);

    public DemoDataSeeder(AppDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedDepartmentsAsync();
            await SeedExtraEmployeesAsync();
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during demo data seeding: {ex.Message}");
        }
    }

    private async Task SeedDepartmentsAsync()
    {
        var existingDepts = await _db.Departments.Where(d => !string.IsNullOrEmpty(d.Code)).ToListAsync();
        var existingCodes = existingDepts.Select(d => d.Code!).ToHashSet();

        var requiredDepts = new[]
        {
            ("设计部", "DESIGN", "服装设计与创新", 1),
            ("生产部", "PROD", "服装生产与制造", 2),
            ("销售部", "SALES", "市场销售与渠道管理", 3),
            ("采购部", "PURCHASE", "面料与物资采购", 4),
            ("仓储部", "WAREHOUSE", "仓储物流管理", 5),
            ("人力资源部", "HR", "人力资源与行政管理", 6),
        };

        foreach (var (name, code, desc, sort) in requiredDepts)
        {
            if (!existingCodes.Contains(code))
            {
                var dept = new Department
                {
                    Name = name,
                    Code = code,
                    ParentId = 1,
                    CompanyId = 1,
                    Level = 1,
                    Path = "/1",
                    Sort = sort,
                    Description = desc,
                    CreatedAt = SeedTime,
                    UpdatedAt = SeedTime
                };
                _db.Departments.Add(dept);
            }
        }
        await _db.SaveChangesAsync();
    }

    private async Task SeedExtraEmployeesAsync()
    {
        var existingNames = await _db.Employees.Select(e => e.Name).ToListAsync();
        
        var deptDesign = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "DESIGN");
        var deptProd = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "PROD");
        var deptSales = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "SALES");
        var deptPurchase = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "PURCHASE");
        var deptWarehouse = await _db.Departments.FirstOrDefaultAsync(d => d.Code == "WAREHOUSE");

        var entries = new List<(string name, Gender gender, Department? dept, string position, string? phone)>
        {
            ("李晓燕", Gender.Female, deptDesign, "设计总监", "13800001001"),
            ("王浩然", Gender.Male, deptDesign, "男装设计师", "13800001002"),
            ("陈雨萱", Gender.Female, deptDesign, "女装设计师", "13800001003"),
            ("赵建国", Gender.Male, deptProd, "生产经理", "13800001004"),
            ("孙商业", Gender.Male, deptSales, "销售总监", "13800001005"),
            ("周建国", Gender.Male, deptPurchase, "采购经理", "13800001006"),
            ("吴志强", Gender.Male, deptWarehouse, "仓储主管", "13800001007"),
        };

        string nextNo = await GetNextEmployeeNoAsync();
        foreach (var (name, gender, dept, position, phone) in entries)
        {
            if (existingNames.Contains(name) || dept == null)
                continue;
                
            _db.Employees.Add(new Employee
            {
                EmployeeNo = nextNo,
                Name = name,
                Gender = gender,
                DepartmentId = dept.Id,
                Position = position,
                Phone = phone,
                Email = $"{nextNo.ToLower()}@fashion.com",
                EntryDate = new DateOnly(2024, 6, 1),
                Status = EmployeeStatus.Active,
                Education = "本科",
                CreatedAt = SeedTime,
                UpdatedAt = SeedTime
            });
            nextNo = IncrementEmployeeNo(nextNo);
        }
    }

    private async Task<string> GetNextEmployeeNoAsync()
    {
        var lastEmployee = await _db.Employees.OrderByDescending(e => e.EmployeeNo).FirstOrDefaultAsync();
        if (lastEmployee == null)
            return "E0002";

        return IncrementEmployeeNo(lastEmployee.EmployeeNo);
    }

    private static string IncrementEmployeeNo(string no)
    {
        var numStr = new string(no.SkipWhile(c => c == 'E').ToArray());
        if (int.TryParse(numStr, out var num))
            return $"E{(num + 1):D4}";
        return "E0002";
    }
}
