

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
[ApiController]
[Route("api/workinghour")]
public class WorkingHourController : ControllerBase
{
    private readonly ILogger<WorkingHourController> _logger;
    private readonly IWorkingHoursService _service;

    public WorkingHourController(ILogger<WorkingHourController> logger, IWorkingHoursService workingHoursService)
    {
        _logger = logger;
        _service = workingHoursService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllWorkingHours());
    }

    [HttpGet("{whId}")]
    public async Task<IActionResult> GetAllWorkingHours(int whId)
    {
        return Ok(await _service.GetWorkingHour(whId));
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorkingHour(WorkingHour workingHour)
    {
        await _service.CreateWorkingHour(workingHour);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateWorkingHour(WorkingHour workingHour)
    {
        await _service.UpdateWorkingHour(workingHour);
        return Ok();
    }

    [HttpDelete("{whId}")]
    public async Task<IActionResult> DeleteEmployee(int whId)
    {
        await _service.DeleteWorkingHour(whId);
        return Ok();
    }


}