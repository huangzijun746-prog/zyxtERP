using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/suppliers")]
[Authorize]
public class SuppliersController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetSuppliers([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var suppliers = new[]
        {
            new { Id = 1, Code = "SUP-001", Name = "恒丰纺织有限公司", ContactPerson = "张经理", Phone = "13900001001", Address = "浙江省杭州市萧山区", Type = 1, TypeName = "面料供应商", Status = 1, StatusName = "合作中", Remark = "长期合作伙伴", Ratings = Array.Empty<object>(), RatingCount = 0, CreatedAt = "2026-01-01" },
            new { Id = 2, Code = "SUP-002", Name = "华美丝绸厂", ContactPerson = "李女士", Phone = "13800001002", Address = "江苏省苏州市吴江区", Type = 1, TypeName = "丝绸供应商", Status = 1, StatusName = "合作中", Remark = "品质优良", Ratings = Array.Empty<object>(), RatingCount = 0, CreatedAt = "2026-01-01" },
            new { Id = 3, Code = "SUP-003", Name = "鼎盛拉链有限公司", ContactPerson = "王总", Phone = "13700001003", Address = "广东省东莞市", Type = 2, TypeName = "辅料供应商", Status = 1, StatusName = "合作中", Remark = "", Ratings = Array.Empty<object>(), RatingCount = 0, CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(new { items = suppliers, total = 3, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetSupplier(long id)
    {
        var supplier = new { Id = id, Code = "SUP-001", Name = "恒丰纺织有限公司", ContactPerson = "张经理", Phone = "13900001001", Address = "浙江省杭州市萧山区", Type = 1, TypeName = "面料供应商", Status = 1, StatusName = "合作中" };
        return ApiResponse<object>.Ok(supplier);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateSupplier([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "供应商创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateSupplier(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "供应商更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteSupplier(long id) => ApiResponse.Ok("供应商删除成功");
}

[ApiController]
[Route("api/v1/materials")]
[Authorize]
public class MaterialsController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetMaterials([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var materials = new[]
        {
            new { Id = 1, Code = "MAT-001", Name = "纯棉面料", Category = 1, CategoryName = "面料", Spec = "160cm幅宽", Unit = "米", ReferencePrice = 25.00, Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 2, Code = "MAT-002", Name = "真丝面料", Category = 1, CategoryName = "面料", Spec = "114cm幅宽", Unit = "米", ReferencePrice = 90.00, Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 3, Code = "MAT-003", Name = "金属拉链", Category = 2, CategoryName = "辅料", Spec = "#5号", Unit = "条", ReferencePrice = 1.50, Remark = "", CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(new { items = materials, total = 3, page, pageSize });
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateMaterial([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "材料创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateMaterial(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "材料更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteMaterial(long id) => ApiResponse.Ok("材料删除成功");
}

[ApiController]
[Route("api/v1/purchase-orders")]
[Authorize]
public class PurchaseOrdersController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetPurchaseOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var orders = new[]
        {
            new { Id = 1, OrderNo = "PO-2026-001", SupplierId = 1, SupplierName = "恒丰纺织", Type = 1, TypeName = "材料采购", TotalAmount = 25000.00, Status = 3, StatusName = "已完成", DeliveryDate = "2026-05-10", Remark = "", Items = Array.Empty<object>(), CreatedAt = "2026-05-01" },
            new { Id = 2, OrderNo = "PO-2026-002", SupplierId = 2, SupplierName = "华美丝绸", Type = 1, TypeName = "材料采购", TotalAmount = 45000.00, Status = 2, StatusName = "待发货", DeliveryDate = "2026-05-25", Remark = "", Items = Array.Empty<object>(), CreatedAt = "2026-05-15" },
        };
        return ApiResponse<object>.Ok(new { items = orders, total = 2, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetPurchaseOrder(long id)
    {
        var order = new { Id = id, OrderNo = "PO-2026-001", SupplierId = 1, SupplierName = "恒丰纺织", Type = 1, TypeName = "材料采购", TotalAmount = 25000.00, Status = 3, StatusName = "已完成" };
        return ApiResponse<object>.Ok(order);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreatePurchaseOrder([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 3, Message = "采购单创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdatePurchaseOrder(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "采购单更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeletePurchaseOrder(long id) => ApiResponse.Ok("采购单删除成功");

    [HttpPost("{id}/submit")]
    public async Task<ApiResponse<object>> SubmitPurchaseOrder(long id) => ApiResponse<object>.Ok(new { Message = "采购单已提交" });

    [HttpPost("{id}/receive")]
    public async Task<ApiResponse<object>> ReceivePurchaseOrder(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Message = "收货成功" });
}
