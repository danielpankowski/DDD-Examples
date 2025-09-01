
using DDD_EventSourcingOutbox.Infrastructure.Presistence;

namespace DDD_EventSourcingOutbox.Infrastructure.Processing;

public class OutboxProcessor(UnitOfWork _uow) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var messages = _uow.Outbox.GetUnprocessed();
            if (messages.Any())
            {
                Console.WriteLine($"Processing {messages.Count()} outbox messages...");
                foreach (var message in messages)
                {
                    // Simulate sending the message
                    Console.WriteLine($"Sending outbox message {message.Id}: {message.Type} {message.Payload}");
                    message.MarkAsProcessed();
                    _uow.Commit();
                }
            }
            await Task.Delay(10000, stoppingToken);
        }
    }
}
