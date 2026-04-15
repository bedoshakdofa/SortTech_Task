using System.Collections.Concurrent;
using Task_Sortech.Helper;
using Task_Sortech.Models;

namespace Task_Sortech.Repository;

public class LogRepository : ILogRepository
{
    private ConcurrentQueue<BlockAttemptLog>  BlockAttemptLogs = new ();
    
    public void AddLog(BlockAttemptLog log)
    {
     
        BlockAttemptLogs.Enqueue(log);
    }

    public PaginatedList<BlockAttemptLog> GetBlockAttemptLogs(Params param)
    {
        return PaginatedList<BlockAttemptLog>.Create(BlockAttemptLogs.AsQueryable(), param.PageNumber, param.PageSize);
    }
}

