using System.Text;
using Azure.Messaging.ServiceBus;

namespace FaceAnonimizer.Web.Services;

public class ServiceBusQueueService(ServiceBusClient client, string queueName)
{
    public async Task SendMessageAsync(string messageBody)
    {
        await using var sender = client.CreateSender(queueName);
        var message = new ServiceBusMessage(Encoding.UTF8.GetBytes(messageBody));

        await sender.SendMessageAsync(message);
    }
}