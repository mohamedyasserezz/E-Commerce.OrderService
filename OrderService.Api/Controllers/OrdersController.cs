using BusinessLogicLayer.Dtos;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entites;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace OrderService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService orderService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await orderService.GetOrdersAsync();
            return orders is null ? NotFound() : Ok(orders);
        }

        [HttpGet("search/orderId/{orderId}")]
        public async Task<IActionResult> GetOrderById(Guid orderId)
        {
            var order = await orderService.GetOrderByConditionAsync(Builders<Order>.Filter.Eq(o => o.OrderId, orderId));
            return order is null ? NotFound() : Ok(order);
        }

        [HttpGet("search/productId/{productId}")]
        public async Task<IActionResult> GetByProductId(Guid productId)
        {
            var filter = Builders<Order>.Filter.ElemMatch(o => o.OrderItems, Builders<OrderItem>.Filter.Eq(oi => oi.ProductId, productId));
            var orders = await orderService.GetOrdersByConditionAsync(filter);
            return orders is null ? NotFound() : Ok(orders);
        }


        [HttpGet("search/orderDate/{orderDate}")]
        public async Task<IActionResult> GetByOrderDate(DateTime orderDate)
        {
            var filter = Builders<Order>.Filter.Eq(o => o.OrderDate.ToString("yyyy-MM-dd"), orderDate.ToString("yyyy-MM-dd"));
            var orders = await orderService.GetOrdersByConditionAsync(filter);
            return orders is null ? NotFound() : Ok(orders);
        }

        [HttpGet("search/userId/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var filter = Builders<Order>.Filter.Eq(o => o.UserId, userId);
            var orders = await orderService.GetOrdersByConditionAsync(filter);
            return orders is null ? NotFound() : Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(OrderAddRequest orderRequest)
        {
            if (orderRequest is null || orderRequest.OrderItems is null || !orderRequest.OrderItems.Any())
            {
                return BadRequest("Invalid order data.");
            }

            var order = await orderService.AddOrder(orderRequest);
            return order is null ? BadRequest() : CreatedAtAction(nameof(GetOrderById), new { orderId = order.OrderId }, order);
        }


        [HttpPut("{orderId}")]
        public async Task<IActionResult> UpdateOrder(Guid orderId, OrderUpdateRequest orderRequest)
        {

            if (orderRequest is null || orderRequest.OrderItems is null || !orderRequest.OrderItems.Any())
            {
                return BadRequest("Invalid order data.");
            }

            if (orderId != orderRequest.OrderId)
            {
                return BadRequest("Order ID in the URL does not match Order ID in the request body.");
            }

            var order = await orderService.UpdateOrder(orderRequest);
            return order is null ? BadRequest() : Ok(order);
        }


        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(Guid orderId)
        {
            if (orderId == Guid.Empty)
            {
                return BadRequest("Invalid order ID.");
            }

            var result = await orderService.DeleteOrder(orderId);
            return result ? Ok() : Problem("An error occurred while deleting the order.");
        }
    }
}
