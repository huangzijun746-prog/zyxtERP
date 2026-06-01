using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var products = new[]
        {
            new { Id = 1, Code = "MJ-2026-Q001", Name = "秋季新款男士夹克", CategoryId = 1, CategoryName = "男装", Season = 3, SeasonName = "秋季", Style = 1, StyleName = "商务休闲", Material = "聚酯纤维65%,棉35%", TagPrice = 599.00, Status = 1, StatusName = "在售", CreatedAt = "2026-05-01" },
            new { Id = 2, Code = "WDR-2026-S002", Name = "夏季女士连衣裙", CategoryId = 2, CategoryName = "女装", Season = 2, SeasonName = "夏季", Style = 2, StyleName = "优雅", Material = "真丝100%", TagPrice = 459.00, Status = 1, StatusName = "在售", CreatedAt = "2026-04-15" },
            new { Id = 3, Code = "CKT-2026-S003", Name = "儿童纯棉T恤", CategoryId = 3, CategoryName = "童装", Season = 2, SeasonName = "夏季", Style = 3, StyleName = "卡通", Material = "纯棉100%", TagPrice = 99.00, Status = 1, StatusName = "在售", CreatedAt = "2026-05-10" },
        };
        return ApiResponse<object>.Ok(new { items = products, total = 3, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetProduct(long id)
    {
        var product = new { Id = id, Code = "MJ-2026-Q001", Name = "秋季新款男士夹克", CategoryId = 1, CategoryName = "男装", Season = 3, SeasonName = "秋季", Material = "聚酯纤维65%,棉35%", TagPrice = 599.00, Status = 1, StatusName = "在售", CreatedAt = "2026-05-01" };
        return ApiResponse<object>.Ok(product);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateProduct([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "商品创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateProduct(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "商品更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteProduct(long id) => ApiResponse.Ok("商品删除成功");

    [HttpGet("{id}/skus")]
    public async Task<ApiResponse<object>> GetSKUs(long id)
    {
        var skus = new[] { new { Id = 1, ProductId = id, ColorId = 1, ColorName = "黑色", SizeId = 1, SizeName = "M", RetailPrice = 599.00 } };
        return ApiResponse<object>.Ok(skus);
    }

    [HttpGet("categories")]
    public async Task<ApiResponse<object>> GetCategories()
    {
        var categories = new[] { new { Id = 1, Name = "男装", Code = "MAN", ParentId = 0, Sort = 1, ProductCount = 50, Children = Array.Empty<object>() }, new { Id = 2, Name = "女装", Code = "WOMAN", ParentId = 0, Sort = 2, ProductCount = 60, Children = Array.Empty<object>() }, new { Id = 3, Name = "童装", Code = "KIDS", ParentId = 0, Sort = 3, ProductCount = 30, Children = Array.Empty<object>() } };
        return ApiResponse<object>.Ok(new { items = categories, total = 3 });
    }

    [HttpGet("colors")]
    public async Task<ApiResponse<object>> GetColors([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var colors = new[] { new { Id = 1, Name = "黑色", HexCode = "#000000", Sort = 1 }, new { Id = 2, Name = "白色", HexCode = "#FFFFFF", Sort = 2 }, new { Id = 3, Name = "蓝色", HexCode = "#0000FF", Sort = 3 } };
        return ApiResponse<object>.Ok(new { items = colors, total = 3 });
    }

    [HttpGet("sizes")]
    public async Task<ApiResponse<object>> GetSizes([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var sizes = new[] { new { Id = 1, Name = "S", Sort = 1, SizeGroup = "成人" }, new { Id = 2, Name = "M", Sort = 2, SizeGroup = "成人" }, new { Id = 3, Name = "L", Sort = 3, SizeGroup = "成人" }, new { Id = 4, Name = "XL", Sort = 4, SizeGroup = "成人" } };
        return ApiResponse<object>.Ok(new { items = sizes, total = 4 });
    }
}
