using Microsoft.AspNetCore.Mvc;
using Task_Sortech.Models;
using Task_Sortech.Repository;

namespace Task_Sortech.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class LogsController(ILogRepository logRepository):ControllerBase
{
    [HttpGet("blocked-attempts")]
    public ActionResult<IEnumerable<BlockAttemptLog>> GetBlockedAttempts([FromQuery]Params param)
    {
        var data = logRepository.GetBlockAttemptLogs(param);
        return Ok(new
        {
            PageIndex=data.CurrantPage,
            PageSize=data.PageSize,
            totalCount=data.TotalCount,
            TotalPages=data.TotalPages,
            Data=data
        });
    }
}