using OrderProcessor.CodeCleanUpExercise.Application;
using OrderProcessor.CodeCleanUpExercise.Domain;

namespace OrderProcessor.CodeCleanUp.Infrastructure;

public class OrderRepository : IOrdersRepository
{
    public static List<Order> Orders = new List<Order>();
    
    
    public async Task<List<Order>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Order> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<Order> AddAsync(Order order)
    {
        throw new NotImplementedException();
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        throw new NotImplementedException();
    }

    public int CountOrders()
    {
        return Orders.Count;
    }
}