using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    [HttpGet("stock")]
    public async Task<ApiResponse<object>> GetStockList([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var stock = new[]
        {
            new { Id = 1, WarehouseId = 1, WarehouseName = "A区仓库", ProductSKUId = 1, SkuCode = "MJ-BLK-M", ProductCode = "MJ-2026-Q001", ProductName = "秋季新款男士夹克", ColorName = "黑色", SizeName = "M", CategoryName = "男装", Quantity = 150, LockedQuantity = 0, AvailableQuantity = 150, IsLowStock = false, CreatedAt = "2026-05-20" },
            new { Id = 2, WarehouseId = 1, WarehouseName = "A区仓库", ProductSKUId = 2, SkuCode = "WDR-PNK-S", ProductCode = "WDR-2026-S002", ProductName = "夏季女士连衣裙", ColorName = "粉色", SizeName = "S", CategoryName = "女装", Quantity = 80, LockedQuantity = 5, AvailableQuantity = 75, IsLowStock = false, CreatedAt = "2026-05-18" },
            new { Id = 3, WarehouseId = 2, WarehouseName = "B区仓库", ProductSKUId = 3, SkuCode = "CKT-BLU-120", ProductCode = "CKT-2026-S003", ProductName = "儿童纯棉T恤", ColorName = "蓝色", SizeName = "120", CategoryName = "童装", Quantity = 300, LockedQuantity = 0, AvailableQuantity = 300, IsLowStock = false, CreatedAt = "2026-05-19" },
        };
        return ApiResponse<object>.Ok(new { items = stock, total = 3, page, pageSize });
    }

    [HttpGet("transactions")]
    public async Task<ApiResponse<object>> GetTransactions([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var transactions = new[]
        {
            new { Id = 1, WarehouseId = 1, WarehouseName = "A区仓库", ProductSKUId = 1, SkuCode = "MJ-BLK-M", ProductName = "秋季新款男士夹克", ColorName = "黑色", SizeName = "M", Type = 1, TypeName = "入库", Quantity = 50, BeforeQuantity = 100, AfterQuantity = 150, ReferenceNo = "PO-2026-001", CreatedAt = "2026-05-20" },
            new { Id = 2, WarehouseId = 1, WarehouseName = "A区仓库", ProductSKUId = 2, SkuCode = "WDR-PNK-S", ProductName = "夏季女士连衣裙", ColorName = "粉色", SizeName = "S", Type = 2, TypeName = "出库", Quantity = 10, BeforeQuantity = 90, AfterQuantity = 80, ReferenceNo = "SO-2026-001", CreatedAt = "2026-05-18" },
        };
        return ApiResponse<object>.Ok(new { items = transactions, total = 2, page, pageSize });
    }

    [HttpGet("checks")]
    public async Task<ApiResponse<object>> GetChecks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var checks = new[]
        {
            new { Id = 1, CheckNo = "CK-2026-001", WarehouseId = 1, WarehouseName = "A区仓库", Status = 2, StatusName = "已完成", Remark = "季度盘点", CompletedAt = "2026-05-15", Items = Array.Empty<object>(), CreatedAt = "2026-05-10" },
        };
        return ApiResponse<object>.Ok(new { items = checks, total = 1, page, pageSize });
    }

    [HttpPost("stock-in")]
    public async Task<ApiResponse<object>> StockIn([FromBody] object request) => ApiResponse<object>.Ok(new { Message = "入库成功" });

    [HttpPost("stock-out")]
    public async Task<ApiResponse<object>> StockOut([FromBody] object request) => ApiResponse<object>.Ok(new { Message = "出库成功" });

    [HttpPost("transfer")]
    public async Task<ApiResponse<object>> Transfer([FromBody] object request) => ApiResponse<object>.Ok(new { Message = "调拨成功" });

    [HttpPost("checks")]
    public async Task<ApiResponse<object>> CreateCheck([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 2, Message = "盘点单创建成功" });
}

[ApiController]
[Route("api/v1/warehouses")]
[Authorize]
public class WarehousesController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetWarehouses([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var warehouses = new[]
        {
            new { Id = 1, Name = "A区仓库", Code = "WA-001", Address = "A栋1层", Type = 1, TypeName = "成品仓", CreatedAt = "2026-01-01" },
            new { Id = 2, Name = "B区仓库", Code = "WA-002", Address = "B栋1层", Type = 1, TypeName = "成品仓", CreatedAt = "2026-01-01" },
            new { Id = 3, Name = "面料仓库", Code = "WA-003", Address = "C栋1层", Type = 2, TypeName = "原料仓", CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(new { items = warehouses, total = 3, page, pageSize });
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateWarehouse([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "仓库创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateWarehouse(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "仓库更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteWarehouse(long id) => ApiResponse.Ok("仓库删除成功");
}
