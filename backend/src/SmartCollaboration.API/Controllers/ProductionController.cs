using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/workshops")]
[Authorize]
public class WorkshopsController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetWorkshops([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var workshops = new[]
        {
            new { Id = 1, Name = "第一车间", Manager = "赵建国", Type = "裁剪车间", Address = "A栋1层", Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 2, Name = "第二车间", Manager = "钱小明", Type = "缝制车间", Address = "A栋2层", Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 3, Name = "第三车间", Manager = "孙丽华", Type = "后整理车间", Address = "B栋1层", Remark = "", CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(new { items = workshops, total = 3, page, pageSize });
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateWorkshop([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "车间创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateWorkshop(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "车间更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteWorkshop(long id) => ApiResponse.Ok("车间删除成功");
}

[ApiController]
[Route("api/v1/production-steps")]
[Authorize]
public class ProductionStepsController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetSteps()
    {
        var steps = new[]
        {
            new { Id = 1, Name = "裁剪", SortOrder = 1, StandardHours = 2.0, Description = "按图纸裁剪布料", CreatedAt = "2026-01-01" },
            new { Id = 2, Name = "缝制", SortOrder = 2, StandardHours = 8.0, Description = "缝合各部件", CreatedAt = "2026-01-01" },
            new { Id = 3, Name = "整烫", SortOrder = 3, StandardHours = 1.0, Description = "整理和熨烫", CreatedAt = "2026-01-01" },
            new { Id = 4, Name = "包装", SortOrder = 4, StandardHours = 0.5, Description = "检验和包装", CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(steps);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateStep([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 5, Message = "工序创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateStep(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "工序更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteStep(long id) => ApiResponse.Ok("工序删除成功");
}

[ApiController]
[Route("api/v1/production-orders")]
[Authorize]
public class ProductionOrdersController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetProductionOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var orders = new[]
        {
            new { Id = 1, OrderNo = "PRD-2026-001", ProductSKUId = 1, SkuName = "秋季男士夹克-黑色-M", WorkshopId = 1, WorkshopName = "第一车间", Quantity = 200, ProducedQty = 150, DefectQty = 2, PlanDate = "2026-05-30", Status = 2, StatusName = "生产中", Remark = "", Progresses = Array.Empty<object>(), CreatedAt = "2026-05-01" },
            new { Id = 2, OrderNo = "PRD-2026-002", ProductSKUId = 2, SkuName = "夏季女士连衣裙-粉色-S", WorkshopId = 2, WorkshopName = "第二车间", Quantity = 100, ProducedQty = 100, DefectQty = 0, PlanDate = "2026-04-25", Status = 4, StatusName = "已完成", Remark = "", Progresses = Array.Empty<object>(), CreatedAt = "2026-04-10" },
        };
        return ApiResponse<object>.Ok(new { items = orders, total = 2, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetProductionOrder(long id)
    {
        var order = new { Id = id, OrderNo = "PRD-2026-001", ProductSKUId = 1, SkuName = "秋季男士夹克-黑色-M", WorkshopId = 1, WorkshopName = "第一车间", Quantity = 200, ProducedQty = 150, DefectQty = 2, Status = 2, StatusName = "生产中" };
        return ApiResponse<object>.Ok(order);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateProductionOrder([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 3, Message = "生产单创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateProductionOrder(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "生产单更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteProductionOrder(long id) => ApiResponse.Ok("生产单删除成功");

    [HttpPost("{id}/start")]
    public async Task<ApiResponse<object>> StartProductionOrder(long id) => ApiResponse<object>.Ok(new { Message = "生产已开始" });

    [HttpPost("{id}/complete")]
    public async Task<ApiResponse<object>> CompleteProductionOrder(long id) => ApiResponse<object>.Ok(new { Message = "生产已完成" });

    [HttpPost("{id}/progress")]
    public async Task<ApiResponse<object>> RecordProgress(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Message = "进度已记录" });
}
