using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;
using MongoDB.Driver;

namespace BusinessLogicLayer.ServiceContracts
{
    public interface IOrderService
    {
        /// <summary>
        /// retrieves all orders from the database and returns them as a list of OrderResponse objects.
        /// </summary>
        /// <returns>A list of OrderResponse objects representing all orders in the database.</returns>
        Task<List<OrderResponse>> GetOrdersAsync();
        /// <summary>
        /// retrieves a list of orders that match the specified filter criteria.
        /// </summary>
        /// <param name="filter">The filter definition used to select orders.</param>
        /// <returns>A list of order responses matching the filter criteria. The list will be empty if no orders match.</returns>
        Task<List<OrderResponse>> GetOrdersByConditionAsync(FilterDefinition<Order> filter);
        /// <summary>
        /// retrieves a single order that matches the specified filter criteria.
        /// </summary>
        /// <param name="filter">The filter definition used to select the order.</param>
        /// <returns>An order response matching the filter criteria, or null if no order matches.</returns>
        Task<OrderResponse?> GetOrderByConditionAsync(FilterDefinition<Order> filter);

        /// <summary>
        /// Creates a new order based on the specified order request.
        /// </summary>
        /// <param name="orderRequest">The details of the order to add. Cannot be null.</param>
        /// <returns>An OrderResponse with details of the created order, or null if the order could not be created.</returns>

        Task<OrderResponse?> AddOrder(OrderAddRequest orderRequest);

        /// <summary>
        /// Updates an existing order with the specified changes.
        /// </summary>
        /// <param name="orderRequest">An object containing the updated order details. Cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains an OrderResponse with the
        /// updated order information if the update is successful; otherwise, null.</returns>
        Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderRequest);

        /// <summary>
        /// Deletes the order with the specified unique identifier.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the order
        /// was successfully deleted; otherwise, <see langword="false"/>.</returns>
        Task<bool> DeleteOrder(Guid orderId);
    }
}
