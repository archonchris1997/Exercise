using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using OrderProcessor.CodeCleanUpExercise.Application;

namespace OrderProcessor.CodeCleanUpExercise.Infrastructure;

public class EmailSenderExService:IEmailSender
{
    private readonly HttpClient _client;
    private readonly ILogger<InventoryExService> _logger;
    
    public EmailSenderExService(HttpClient client)
    {
        _client = client;
    }
    class Payload
    {
        public Payload(string who, string body)
        {
            this.Who = who;
            this.Body = body;
        }
        public string Who { get; set; }
        public string Body { get; set; }
    }
    
    public async Task SendEmail(string who, string body)
    {
        //var payload = "{ \"to\": \"" + who + "\", \"body\": \"" + body + "\"}";
            
        var payload = new Payload(who, body);
            
        var content = JsonContent.Create(payload);
        
            
        //var content = new StringContent(payload, Encoding.UTF8, "application/json");
        try
        {
            await _client.PostAsync("https://example.com/send", content);

        }
        catch (HttpRequestException e)
        {
            _logger.LogError("Problem with Email External Service - Error sending email");
        }
       
    }
}