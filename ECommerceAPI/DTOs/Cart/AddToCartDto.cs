
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECommerceAPI.DTOs.Cart
{
    public class AddToCartDto
    {
        [JsonRequired]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [JsonRequired]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
