using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Authorize]
public class CustomersController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var customers = new[]
        {
            new { Id = 1, Code = "CUS-001", Name = "北京华联商场", ContactPerson = "周经理", Phone = "13800002001", Address = "北京市朝阳区", Level = 1, LevelName = "VIP客户", Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 2, Code = "CUS-002", Name = "上海银泰百货", ContactPerson = "吴经理", Phone = "13800002002", Address = "上海市静安区", Level = 1, LevelName = "VIP客户", Remark = "", CreatedAt = "2026-01-01" },
            new { Id = 3, Code = "CUS-003", Name = "广州天河城", ContactPerson = "郑经理", Phone = "13800002003", Address = "广州市天河区", Level = 2, LevelName = "普通客户", Remark = "", CreatedAt = "2026-01-01" },
        };
        return ApiResponse<object>.Ok(new { items = customers, total = 3, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetCustomer(long id)
    {
        var customer = new { Id = id, Code = "CUS-001", Name = "北京华联商场", ContactPerson = "周经理", Phone = "13800002001", Address = "北京市朝阳区", Level = 1, LevelName = "VIP客户" };
        return ApiResponse<object>.Ok(customer);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateCustomer([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "客户创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateCustomer(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "客户更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteCustomer(long id) => ApiResponse.Ok("客户删除成功");
}

[ApiController]
[Route("api/v1/sales-orders")]
[Authorize]
public class SalesOrdersController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetSalesOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var orders = new[]
        {
            new { Id = 1, OrderNo = "SO-2026-001", CustomerId = 1, CustomerName = "北京华联商场", TotalAmount = 29950.00, Status = 4, StatusName = "已发货", DeliveryDate = "2026-05-15", Remark = "", Items = Array.Empty<object>(), CreatedAt = "2026-05-10" },
            new { Id = 2, OrderNo = "SO-2026-002", CustomerId = 2, CustomerName = "上海银泰百货", TotalAmount = 13770.00, Status = 2, StatusName = "待发货", DeliveryDate = "2026-05-22", Remark = "", Items = Array.Empty<object>(), CreatedAt = "2026-05-18" },
            new { Id = 3, OrderNo = "SO-2026-003", CustomerId = 3, CustomerName = "广州天河城", TotalAmount = 9900.00, Status = 5, StatusName = "已完成", DeliveryDate = "2026-05-10", Remark = "", Items = Array.Empty<object>(), CreatedAt = "2026-05-05" },
        };
        return ApiResponse<object>.Ok(new { items = orders, total = 3, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetSalesOrder(long id)
    {
        var order = new { Id = id, OrderNo = "SO-2026-001", CustomerId = 1, CustomerName = "北京华联商场", TotalAmount = 29950.00, Status = 4, StatusName = "已发货" };
        return ApiResponse<object>.Ok(order);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateSalesOrder([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "销售单创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateSalesOrder(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "销售单更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteSalesOrder(long id) => ApiResponse.Ok("销售单删除成功");

    [HttpPost("{id}/confirm")]
    public async Task<ApiResponse<object>> ConfirmSalesOrder(long id) => ApiResponse<object>.Ok(new { Message = "订单已确认" });

    [HttpPost("{id}/ship")]
    public async Task<ApiResponse<object>> ShipSalesOrder(long id) => ApiResponse<object>.Ok(new { Message = "订单已发货" });

    [HttpPost("{id}/complete")]
    public async Task<ApiResponse<object>> CompleteSalesOrder(long id) => ApiResponse<object>.Ok(new { Message = "订单已完成" });
}
