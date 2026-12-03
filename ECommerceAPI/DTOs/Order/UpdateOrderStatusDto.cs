using ECommerceAPI.Enums;
using ECommerceAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECommerceAPI.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        [JsonRequired]
        [EnumDataType(typeof(OrderStatus))]
        public OrderStatus OrderStatus { get; set; }
    }
}