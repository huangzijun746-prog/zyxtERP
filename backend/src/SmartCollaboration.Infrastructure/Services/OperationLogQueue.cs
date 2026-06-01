using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartCollaboration.Domain.Entities;
using SmartCollaboration.Infrastructure.Data;
using System.Collections.Concurrent;

namespace SmartCollaboration.Infrastructure.Services;

public interface IOperationLogQueue
{
    void Enqueue(OperationLog log);
    Task ProcessQueueAsync(CancellationToken stoppingToken);
}

public class OperationLogQueue : IOperationLogQueue
{
    private readonly ConcurrentQueue<OperationLog> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OperationLogQueue> _logger;

    public OperationLogQueue(IServiceScopeFactory scopeFactory, ILogger<OperationLogQueue> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void Enqueue(OperationLog log)
    {
        _queue.Enqueue(log);
        _signal.Release();
    }

    public async Task ProcessQueueAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _signal.WaitAsync(stoppingToken);
            
            var logs = new List<OperationLog>();
            while (_queue.TryDequeue(out var log))
            {
                logs.Add(log);
            }

            if (logs.Count > 0)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    
                    db.OperationLogs.AddRange(logs);
                    await db.SaveChangesAsync(stoppingToken);
                    
                    _logger.LogDebug("Batch saved {Count} operation logs", logs.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to batch save operation logs");
                    foreach (var log in logs)
                    {
                        _queue.Enqueue(log);
                    }
                    await Task.Delay(1000, stoppingToken);
                }
            }
        }
    }
}