using MicroServices.SharedKernel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MicroServices.ProductService.Infrastructure.Data;

public class InboxRepository : IInboxRepository
{
    private readonly ProductDbContext _dbContext;

    public InboxRepository(ProductDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsAsync(string messageId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InboxMessages
            .AnyAsync(m => m.MessageId == messageId, cancellationToken);
    }

    public async Task AddAsync(InboxMessage message, CancellationToken cancellationToken = default)
    {
        await _dbContext.InboxMessages.AddAsync(message, cancellationToken);
    }

    public async Task<List<InboxMessage>> GetPendingMessagesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.InboxMessages
            .Where(m => m.Status == "Pending")
            .OrderBy(m => m.ReceivedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.InboxMessages.FindAsync(messageId);
        if (message != null)
        {
            message.Status = "Processed";
            message.ProcessedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
