using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.API.Controllers;

[ApiController]
[Route("api/v1/approvals")]
[Authorize]
public class ApprovalsController : ControllerBase
{
    private readonly IApprovalService _service;

    public ApprovalsController(IApprovalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ApiResponse<PageResult<ApprovalResponse>>> GetList([FromQuery] ApprovalQueryRequest request)
        => await _service.GetListAsync(request);

    [HttpGet("{id}")]
    public async Task<ApiResponse<ApprovalResponse>> GetById(long id)
        => await _service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<ApprovalResponse>> Create([FromBody] CreateApprovalRequest request)
    {
        var applicantId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.CreateAsync(request, applicantId);
    }

    [HttpPut("{id}/approve")]
    public async Task<ApiResponse<ApprovalResponse>> Approve(long id, [FromBody] ApproveRequest request)
    {
        var operatorId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.ApproveAsync(id, request, operatorId);
    }

    [HttpPut("{id}/reject")]
    public async Task<ApiResponse<ApprovalResponse>> Reject(long id, [FromBody] RejectRequest request)
    {
        var operatorId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.RejectAsync(id, request, operatorId);
    }

    [HttpPut("{id}/transfer")]
    public async Task<ApiResponse<ApprovalResponse>> Transfer(long id, [FromBody] TransferRequest request)
    {
        var operatorId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return await _service.TransferAsync(id, request, operatorId);
    }

    [HttpGet("pending")]
    public async Task<ApiResponse<PageResult<ApprovalResponse>>> GetPending([FromQuery] ApprovalQueryRequest request)
    {
        request.Pending = true;
        return await _service.GetListAsync(request);
    }
}
