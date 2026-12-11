using ECommerce.Api.DTOs;

namespace ECommerce.Api.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default);
    Task<DashboardReportResponse> GetReportAsync(CancellationToken ct = default);
}