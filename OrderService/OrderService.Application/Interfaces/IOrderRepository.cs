using OrderService.Domain.Entities;

namespace OrderService.Application.Interfaces;

public interface IOrderRepository
{
    Task Add(Order order);
    Task<List<Order>> GetAll();
}