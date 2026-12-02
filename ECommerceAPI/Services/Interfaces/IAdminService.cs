
using ECommerceAPI.DTOs.Admin;

namespace ECommerceAPI.Services.Interfaces
{
    public interface IAdminService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }
}
