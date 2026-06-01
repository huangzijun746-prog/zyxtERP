using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/designs")]
[Authorize]
public class DesignsController : ControllerBase
{
    [HttpGet]
    public async Task<ApiResponse<object>> GetDesignDrafts([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
    {
        var drafts = new[]
        {
            new { Id = 1, StyleNo = "DES-2026-Q001", Name = "2026秋季男装系列", DesignerId = 1, DesignerName = "王浩然", Season = 3, SeasonName = "秋季", Series = "商务系列", Description = "包含夹克、衬衫、裤子等共15款", Status = 2, StatusName = "设计中", Remark = "", Samples = Array.Empty<object>(), CreatedAt = "2026-04-01" },
            new { Id = 2, StyleNo = "DES-2026-S002", Name = "2026夏季女装系列", DesignerId = 2, DesignerName = "陈雨萱", Season = 2, SeasonName = "夏季", Series = "优雅系列", Description = "包含连衣裙、上衣、半身裙等共20款", Status = 4, StatusName = "已上市", Remark = "", Samples = Array.Empty<object>(), CreatedAt = "2026-02-01" },
            new { Id = 3, StyleNo = "DES-2026-Q003", Name = "2026秋季童装系列", DesignerId = 3, DesignerName = "刘子轩", Season = 3, SeasonName = "秋季", Series = "卡通系列", Description = "包含T恤、裤子、外套等共12款", Status = 2, StatusName = "设计中", Remark = "", Samples = Array.Empty<object>(), CreatedAt = "2026-04-15" },
        };
        return ApiResponse<object>.Ok(new { items = drafts, total = 3, page, pageSize });
    }

    [HttpGet("{id}")]
    public async Task<ApiResponse<object>> GetDesignDraft(long id)
    {
        var draft = new { Id = id, StyleNo = "DES-2026-Q001", Name = "2026秋季男装系列", DesignerId = 1, DesignerName = "王浩然", Season = 3, SeasonName = "秋季", Series = "商务系列", Description = "包含夹克、衬衫、裤子等共15款", Status = 2, StatusName = "设计中" };
        return ApiResponse<object>.Ok(draft);
    }

    [HttpPost]
    public async Task<ApiResponse<object>> CreateDesignDraft([FromBody] object request) => ApiResponse<object>.Ok(new { Id = 4, Message = "设计稿创建成功" });

    [HttpPut("{id}")]
    public async Task<ApiResponse<object>> UpdateDesignDraft(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "设计稿更新成功" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteDesignDraft(long id) => ApiResponse.Ok("设计稿删除成功");

    [HttpPost("{id}/submit")]
    public async Task<ApiResponse<object>> SubmitForReview(long id) => ApiResponse<object>.Ok(new { Message = "已提交审核" });

    [HttpPost("{id}/approve")]
    public async Task<ApiResponse<object>> ApproveDraft(long id) => ApiResponse<object>.Ok(new { Message = "已审核通过" });

    [HttpPost("{id}/sample")]
    public async Task<ApiResponse<object>> MarkSampled(long id) => ApiResponse<object>.Ok(new { Message = "已打样" });

    [HttpPost("{id}/produce")]
    public async Task<ApiResponse<object>> MarkInProduction(long id) => ApiResponse<object>.Ok(new { Message = "已投产" });

    [HttpPost("{id}/samples")]
    public async Task<ApiResponse<object>> CreateSample(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = 1, Message = "样衣创建成功" });
}

[ApiController]
[Route("api/v1/designs/samples")]
[Authorize]
public class DesignSamplesController : ControllerBase
{
    [HttpPut("{id}/status")]
    public async Task<ApiResponse<object>> UpdateSampleStatus(long id, [FromBody] object request) => ApiResponse<object>.Ok(new { Id = id, Message = "样衣状态已更新" });

    [HttpDelete("{id}")]
    public async Task<ApiResponse> DeleteSample(long id) => ApiResponse.Ok("样衣删除成功");
}
