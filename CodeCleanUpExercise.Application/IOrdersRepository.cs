using OrderProcessor.CodeCleanUpExercise.Domain;

namespace OrderProcessor.CodeCleanUpExercise.Application;

public interface IOrdersRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order> GetByIdAsync(Guid id);
    Task<Order> AddAsync(Order order);
    Task<Order> UpdateAsync(Order order);

    int CountOrders();

}