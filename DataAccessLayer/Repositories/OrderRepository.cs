using DataAccessLayer.Entites;
using DataAccessLayer.RepositoryContracts;
using MongoDB.Driver;

namespace DataAccessLayer.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _orders;
    private readonly string _collectionName = "Orders";
    public OrderRepository(IMongoDatabase mongoDatabase)
    {
        _orders = mongoDatabase.GetCollection<Order>(_collectionName);
    }
    public async Task<IEnumerable<Order?>> GetOrdersAsync()
    {
        return (await _orders.FindAsync(_ => true)).ToList();
    }

    public async Task<IEnumerable<Order?>> GetOrdersByConditionAsync(FilterDefinition<Order> filter)
    {
       
        return (await _orders.FindAsync(filter)).ToList();
    }
    public async Task<Order?> GetOrderByConditionAsync(FilterDefinition<Order> filter)
    {
        var order = await _orders.Find(filter).FirstOrDefaultAsync();

        if (order == null) 
            return null;

        return order;
    }

    public async Task<Order?> AddOrder(Order order)
    {
        order.OrderId = Guid.NewGuid();

        order._id = order.OrderId;

        foreach (var item in order.OrderItems)
        {
            item._id = Guid.NewGuid();
        }

        await _orders.InsertOneAsync(order);

        return order;
    }

    public async Task<Order?> UpdateOrder(Order order)
    {
        var filter = Builders<Order>.Filter.Eq(Order => Order.OrderId, order.OrderId);

        var orderToUpdate = await _orders.Find(filter).FirstOrDefaultAsync();

        if (orderToUpdate == null)
            return null;

        order._id = orderToUpdate._id;
        await _orders.ReplaceOneAsync(filter, order);

        return order;
    }


    public async Task<bool> DeleteOrder(Guid orderId)
    {
        var filter = Builders<Order>.Filter.Eq(Order => Order.OrderId, orderId);


        var result = await _orders.DeleteOneAsync(filter);


        return result.DeletedCount > 0;


    }
}
