using OrderService.Application.DTOs;
using OrderService.Domain.Entities;

namespace OrderService.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrder(OrderDto dto);
    Task<List<Order>> GetOrders();
}