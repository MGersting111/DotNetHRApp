using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRApp.Controllers;

[Authorize]
[ApiController]
[Route("api/employee")]
public class EmployeeController : ControllerBase
{
    private readonly ILogger<EmployeeController> _logger;
    private readonly IEmployeeService _empService;

    public EmployeeController(ILogger<EmployeeController> logger, IEmployeeService empService)
    {
        _empService = empService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _empService.GetEmployeesAsync());
    }

    [HttpGet("{empId}")]
    public async Task<IActionResult> GetAllEmployees(int empId)
    {
        return Ok(await _empService.GetEmployee(empId));
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(Employee employee)
    {
        await _empService.CreateEmployee(employee);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateEmployee(Employee employee)
    {
        await _empService.UpdateEmployee(employee);
        return Ok();
    }

    [HttpDelete("{empId}")]
    public async Task<IActionResult> DeleteEmployee(int empId)
    {
        await _empService.DeleteEmployee(empId);
        return Ok();
    }

}