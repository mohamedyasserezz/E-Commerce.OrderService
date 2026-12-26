using DataAccessLayer.Entites;
using MongoDB.Driver;

namespace DataAccessLayer.RepositoryContracts;

public interface IOrderRepository
{
    /// <summary>
    /// Returns all orders from the database.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of orders.</returns>
    Task<IEnumerable<Order?>> GetOrdersAsync();

    /// <summary>
    /// Asynchronously retrieves a collection of orders that match the specified filter criteria.
    /// </summary>
    /// <param name="filter">The filter definition used to select orders. Only orders matching this filter will be returned. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of orders
    /// that satisfy the filter. The collection will be empty if no orders match the criteria.</returns>
    Task<IEnumerable<Order?>> GetOrdersByConditionAsync(FilterDefinition<Order> filter);

    /// <summary>
    /// Gets a single order that matches the specified filter condition.
    /// </summary>
    /// <param name="filter">the condition to filter the orders</param>
    /// <returns>returning order that match the filter condition</returns>
    Task<Order?> GetOrderByConditionAsync(FilterDefinition<Order> filter);

    /// <summary>
    /// Asynchronously adds a new order to the system.
    /// </summary>
    /// <param name="order">The order to add. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the added order if the operation
    /// succeeds; otherwise, null.</returns>
    Task<Order?> AddOrder(Order order);

    /// <summary>
    /// Updates the specified order with new information asynchronously.
    /// </summary>
    /// <param name="order">The order to update. Must not be null. The order's identifier determines which order is updated.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated order if the update is
    /// successful; otherwise, null if the order does not exist.</returns>
    Task<Order?> UpdateOrder(Order order);

    /// <summary>
    /// Deletes the order with the specified unique identifier.
    /// </summary>
    /// <param name="orderId">the order id that needs to be deleted.</param>
    /// <returns>returns true if the order was successfully deleted, otherwise false.</returns>
    Task<bool> DeleteOrder(Guid orderId);

}
