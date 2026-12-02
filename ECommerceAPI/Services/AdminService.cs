
using ECommerceAPI.Data;
using ECommerceAPI.DTOs.Admin;
using ECommerceAPI.Models;
using ECommerceAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public AdminService(
            ApplicationDbContext context,
            UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalProducts = await _context.Products.CountAsync();

            var totalCategories = await _context.Categories.CountAsync();

            var customers = await _userManager.GetUsersInRoleAsync("Customer");

            var totalOrders = await _context.Orders.CountAsync();

            return new DashboardStatsDto
            {
                TotalProducts = totalProducts,
                TotalCategories = totalCategories,
                TotalCustomers = customers.Count,
                TotalOrders = totalOrders
            };
        }
    }
}
