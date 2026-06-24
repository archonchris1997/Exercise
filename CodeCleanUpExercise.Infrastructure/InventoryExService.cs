using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using OrderProcessor.CodeCleanUpExercise.Application;
using OrderProcessor.CodeCleanUpExercise.Domain;

namespace OrderProcessor.CodeCleanUpExercise.Infrastructure;

public class InventoryExService:IInventoryExService
{
    private readonly ILogger<InventoryExService> _logger;
    private readonly HttpClient _client;

    public InventoryExService(HttpClient client)
    {
        _client = client;
    }
    
    public async Task<int> GetInventory(string product)
    {
        var url = $"https://example.com/inventory?product={product}";

        try
        {
            var result = await _client.GetStringAsync(url);
            
            //var result1= _client.GetFromJsonAsync(typeof(Order), result);
            
            //var result1 = await _client.GetFromJsonAsync<Order>(url);
            
            if (result.Contains("many"))
            {
                return 100;
            }

            if (result.Contains("few"))
            {
                return 3;
            }

            return 0;
        }
        catch (HttpRequestException e)
        {
            _logger.LogError("External Api Inventory is not working");
            throw new HttpRequestException("External Api Inventory is not working");
                
        }
           
    }
}