using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using OrderProcessor.CodeCleanUpExercise.Domain;
using OrderProcessor.CodeCleanUpExercise.Infrastructure;

namespace OrderProcessor.CodeCleanUpExercise.Application;

 public class OrderService
    {
        //public static List<Order> Orders = new List<Order>();
        private readonly IOrdersRepository _ordersRepository;
        public static decimal TotalRevenue = 0;
        //public static string LogFile = "log.txt";
        private readonly ILogger<OrderService> _logger;
        
        //public static HttpClient Client = new HttpClient();
        
        private readonly IInventoryExService _inventoryExService;
        private readonly IEmailSender _emailSender;

        public OrderService(IOrdersRepository ordersRepository, ILogger<OrderService> logger,  IInventoryExService inventoryExService,  IEmailSender emailSender)
        {
            _ordersRepository = ordersRepository;
            _logger = logger;
            _inventoryExService = inventoryExService;
            _emailSender = emailSender;
            
        }

        public async Task AddOrder(string customerName, string product, decimal price, int qty)
        {
            Guid id = Guid.NewGuid();
            
            var order = new Order(id, customerName, product, price, qty, Status.Pending);
            
            //Orders.Add(o);
            
           await _ordersRepository.AddAsync(order);

            //File.AppendAllText(LogFile, "added order " + o.Id + " at " + DateTime.Now + Environment.NewLine);
            
            _logger.LogInformation("Order added with OrderId {id}: " + order.Id);
            
            Console.WriteLine("Added");
        }


        public int CountOrders()
        {
            return _ordersRepository.CountOrders();
            
        }
        public async Task ProcessOrders()
        {
            var num = CountOrders();
            var orders = await _ordersRepository.GetAllAsync();
            
            Console.WriteLine("processing " + CountOrders() + " orders");
            decimal totalPerOrder = 0;
            
            for (int i = 0; i < num; i++)
            {
                var order = orders[i];

                order.Process();
                
                try
                {
                    
                    // fake inventory call
                    var inventory = await _inventoryExService.GetInventory(order.ProductName);
                    
                    //_client.GetInventory()
                        
                    if (inventory > 0)
                    {
                        //Thread.Sleep(500);
                        Task.Delay(500);
                        
                        totalPerOrder= order.CalculateTotalRevenue(order.Quantity, order.Price);
                        
                     
                        
                        TotalRevenue = TotalRevenue + totalPerOrder;

                        if (order.ProductName.ToLower().Contains("vip"))
                        {
                            totalPerOrder = totalPerOrder - 5;
                        }

                        var sqlDapper = @"INSERT INTO  Orders(Id, CustomerName, ProductName, Price, Quantity, Status) VALUES (@Id, @CustomerName, @ProductName, @Price, @Quantity, @Status) ";
                        
                        /*
                        var sql =
                            "insert into Orders(Id,Customer,Product,Price,Qty,Status) values (" +
                            o.Id + ",'" + o.CustomerName + "','" + o.ProductName + "'," + o.Price + "," + o.Quantity + ",'processed')";
                        */
                      
                        
                        var sd= SaveToDatabase(sqlDapper);

                        var se = _emailSender.SendEmail(order.CustomerName, "your order is processed");
                        
                        await Task.WhenAll(sd, se);
                        
                        order.Process();
                        //o.Status = "processed";
                        _logger.LogInformation("Order processed with OrderId {id}: " + order.Id);
                        //Console.WriteLine("processed " + o.Id);
                    }
                    else
                    {   
                        order.FailedProcess();
                        //o.Status = "failed";
                        Console.WriteLine("no inventory");
                    }
                }
                catch (Exception ex)
                {
                    //File.AppendAllText(LogFile, ex.ToString());
                    _logger.LogError("Order processing error: " + ex.Message);
                    throw new InvalidOperationException("Order processing error: " + ex.Message);
                }
            }
        }

       

        public async Task SaveToDatabase(string sql)
        {
            await File.AppendAllTextAsync("db.sql", sql + Environment.NewLine);
        }


        public async Task Export()
        {
            //var text = "";
            var orders = await _ordersRepository.GetAllAsync();
            
            
            StringBuilder sb = new StringBuilder();
            //sb.AppendLine("Orders");
            
            foreach (var o in orders)
            {
                //text += o.Id + "," + o.CustomerName + "," + o.ProductName + "," + o.Price + "," + o.Quantity + "," + o.Status + "\n";
                sb.Append(o.Id).Append(',').AppendLine(Escape(o.CustomerName)).Append(',').Append(Escape(o.ProductName)).Append(',').Append(o.Price).Append(',').Append(o.Quantity).Append(',').Append(o.Status);
                sb.AppendLine();
            }
            
            await File.WriteAllTextAsync("export.csv", sb.ToString());

            
            sb.AppendLine("Total Revenue: " + TotalRevenue);
            //var summary = "TOTAL=" + TotalRevenue + "\n";
            
            
            await File.AppendAllTextAsync("export.csv", sb.ToString());

            Console.WriteLine("done");
        }

        private string Escape(string palavra)
        {
            if (palavra.Contains(','))
            {
                palavra = palavra.Replace(',', ' ');
            }
            
            return palavra;
            
        }
    }

