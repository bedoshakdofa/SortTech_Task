using Task_Sortech.Helper;
using Task_Sortech.Models;

namespace Task_Sortech.Repository;

public interface ILogRepository
{
    void AddLog(BlockAttemptLog log);


    PaginatedList<BlockAttemptLog> GetBlockAttemptLogs(Params param);
}