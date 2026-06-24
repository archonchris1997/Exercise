/*
 *
 * Refactor this application so it is maintainable, testable, and safe to evolve.
 * Keep the same broad behavior, but improve design, error handling, validation, async usage, observability, and correctness.
 * Identify the top risks first, explain your priorities, and justify trade-offs.
 *
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

using OrderProcessor.CodeCleanUp.Infrastructure;
using OrderProcessor.CodeCleanUpExercise.Application;
using OrderProcessor.CodeCleanUpExercise.Domain;
using OrderProcessor.CodeCleanUpExercise.Infrastructure;

namespace OrderProcessor
{
    
    public enum MenuType
    {
        AddOrder,
        ProcessOrders,
        Export,
        Quit
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("START");
            
            HttpClient httpClient = new HttpClient();
            IEmailSender es = new EmailSenderExService(httpClient);
            IInventoryExService i = new InventoryExService(httpClient);
            IOrdersRepository repo = new OrderRepository();

            //var logfactory = LoggerFactory.Create(builder => builder.AddConsole());
            using var logFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });
            //ILogger<Program> logger = new Logger<Program>(logfactory);
            ILogger<OrderService> logger = logFactory.CreateLogger<OrderService>();

            
            var svc = new OrderService(repo, logger,i, es);

            while (true)
            {
                Console.WriteLine("1=add order, 2=process orders, 3=export, 4=quit");
                var k = Console.ReadLine();
                
                var o = int.Parse(k);
                
                var option = (MenuType)o;

                if (option == MenuType.AddOrder)
                {
                    Console.Write("Customer name: ");
                    var name = Console.ReadLine();

                    Console.Write("Product: ");
                    var product = Console.ReadLine();

                    Console.Write("Price: ");
                    var priceText = Console.ReadLine();

                    Console.Write("Quantity: ");
                    var qtyText = Console.ReadLine();

                    decimal price = 0;
                    int qty = 0;

                    try
                    {
                        price = decimal.Parse(priceText);
                        qty = int.Parse(qtyText);
                    }
                    catch
                    {
                        throw new InvalidCastException("Invalid data");
                    }

                    svc.AddOrder(name, product, price, qty);
                }
                else if (option == MenuType.ProcessOrders)
                {
                    svc.ProcessOrders();
                }
                else if (option == MenuType.Export)
                {
                    svc.Export();
                }
                else if (option == MenuType.Quit)
                {
                    break;
                }
            }
        }
    }

   
    
}