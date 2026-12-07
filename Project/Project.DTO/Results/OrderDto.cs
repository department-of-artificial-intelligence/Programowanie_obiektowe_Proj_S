using System.Collections.Generic;
using System;
using Project.Model.DataModels;
using Project.Model;
using Project.Enums;

namespace Project.Services.DTOs;

public class OrderDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public OrderStatus Status { get; set; }
    public CustomerDto Customer { get; set; } = null!;
    public int CustomerId => Customer.Id;
    public RestaurantDto Place { get; set; } = null!;
    public int RestaurantId => Place.Id;
    public decimal Price { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
