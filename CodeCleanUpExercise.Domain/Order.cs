using System.Runtime.InteropServices;

namespace OrderProcessor.CodeCleanUpExercise.Domain;

public class Order
{
        
    public Guid Id{ get; private set; }
    public string CustomerName{ get; private set; }
    public string ProductName{ get; private set; }
    public decimal Price{ get; private set; }
    public int Quantity{ get; private set; }
    public Status Status{ get; private set; }
    public DateTime CreatedAt{ get; }

    public Order(Guid id, string customerName, string productName, decimal price, int qty, Status status)
    {
        if (customerName == null)
        {
            throw new ArgumentNullException("customerName");
        }

        if (productName == null)
        {
            throw new ArgumentNullException("productName");
        }

        if (status == null)
        {
            throw new ArgumentNullException("status");
                
        }

        if (qty <= 0)
        {
            throw new ArgumentException("qty is zero or less than zero");
        }

        if (price < 0)
        {
            throw new ArgumentException("price is negative");
        }
            
        Id = id;
        CustomerName = customerName;
        ProductName = productName;
        Price = price;
        Quantity = qty;
        Status = status;
        CreatedAt = DateTime.Now;
    }

    public void Process()
    {
        if (Status == Status.Pending)
        {
            Status = Status.Processing;
        }
        
        if (Status == Status.Processed)
        {
            throw new InvalidOperationException("Order already processed");
        }
        
        if (Status == Status.Cancelled){
            throw new InvalidOperationException("Order already cancelled");
        }

        if (Status == Status.Failed)
        {
            throw new InvalidOperationException("Order already failed");
        }
        
        Status = Status.Processed;
            
    }
    
    //public decimal TotalRevenue { get; private set; }
    
    public decimal CalculateTotalRevenue(int  quantity, decimal price)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("quantity is zero or less than zero");
        }

        if (price <= 0)
        {
            throw new ArgumentException("price is zero or less than zero");
        }
        
        decimal total = quantity * price;
        
        return total;
    }

    public void FailedProcess()
    {
        Status = Status.Failed;
    }
}

public enum Status
{
    Pending,
   Processing,
    Processed,
    Cancelled,
    Failed
}