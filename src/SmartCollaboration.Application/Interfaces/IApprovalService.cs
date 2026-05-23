using SmartCollaboration.Application.DTOs.Response;
using SmartCollaboration.Application.Interfaces;

namespace SmartCollaboration.Application.Interfaces;

public interface IApprovalService
{
    Task<ApiResponse<PageResult<ApprovalResponse>>> GetListAsync(ApprovalQueryRequest request);
    Task<ApiResponse<ApprovalResponse>> GetByIdAsync(long id);
    Task<ApiResponse<ApprovalResponse>> CreateAsync(CreateApprovalRequest request, long applicantId);
    Task<ApiResponse<ApprovalResponse>> ApproveAsync(long id, ApproveRequest request, long operatorId);
    Task<ApiResponse<ApprovalResponse>> RejectAsync(long id, RejectRequest request, long operatorId);
    Task<ApiResponse<ApprovalResponse>> TransferAsync(long id, TransferRequest request, long operatorId);
}
