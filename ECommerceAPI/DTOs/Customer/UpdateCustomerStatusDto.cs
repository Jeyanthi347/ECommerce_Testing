using System.Text.Json.Serialization;

namespace ECommerceAPI.DTOs.Customer
{
    public class UpdateCustomerStatusDto
    {
        [JsonRequired]
        public bool IsActive { get; set; }
    }
}