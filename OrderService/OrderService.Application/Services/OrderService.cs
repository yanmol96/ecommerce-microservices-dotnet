using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;

namespace OrderService.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repo;
    private readonly IMessagePublisher _publisher;

    public OrderService(IOrderRepository repo, IMessagePublisher publisher)
    {
        _repo = repo;
        _publisher = publisher;
    }

    public async Task<Order> CreateOrder(OrderDto dto)
    {
        var order = new Order
        {
            ProductName = dto.ProductName,
            Quantity = dto.Quantity
        };

        await _repo.Add(order);

        _publisher.Publish("order.created", order.ProductName);

        return order;
    }

    public async Task<List<Order>> GetOrders()
    {
        return await _repo.GetAll();
    }
}