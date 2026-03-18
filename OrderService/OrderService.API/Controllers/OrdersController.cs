using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderDto dto)
    {
        var result = await _service.CreateOrder(dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var orders = await _service.GetOrders();
        return Ok(orders);
    }
}