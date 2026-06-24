namespace OrderProcessor.CodeCleanUpExercise.Application;

public interface IInventoryExService
{
    Task<int> GetInventory(string product);
}