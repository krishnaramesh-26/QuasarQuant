using QuasarQuant.Core.Models;
using QuasarQuant.Core.Repositories;
using Microsoft.EntityFrameworkCore;
namespace QuasarQuant.Repository.Signals;

public class SignalRepository : ISignalRepository
{
    private readonly Data.AppDbContext dbContext;

    public SignalRepository(Data.AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task<TradeSignal?> GetLatestAsync(string symbol, CancellationToken cancellationToken)
    {
        return await dbContext.TradeSignals
            .Where(signal => signal.symbol == symbol)
            .OrderByDescending(signal => signal.generatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TradeSignal>> GetLatestBatchAsync(
        IEnumerable<string> symbols,
        CancellationToken cancellationToken)
    {
        var requestedSymbols = symbols
            .Distinct()
            .ToArray();

        if (requestedSymbols.Length == 0)
        {
            return Array.Empty<TradeSignal>();
        }

        return await dbContext.TradeSignals
            .AsNoTracking()
            .Where(signal => requestedSymbols.Contains(signal.symbol))
            .GroupBy(signal => signal.symbol)
            .Select(group => group
                .OrderByDescending(signal => signal.generatedAt)
                .First())
            .ToListAsync(cancellationToken);
    }
}

