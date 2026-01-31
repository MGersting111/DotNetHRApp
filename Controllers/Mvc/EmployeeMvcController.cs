using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRApp.Controllers.Mvc;

//[Authorize] 
public class EmployeeMvcController : Controller 
{
    private readonly IEmployeeService _empService;

    public EmployeeMvcController(IEmployeeService empService)
    {
        _empService = empService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var employees = await _empService.GetEmployeesAsync();
        return View(employees); 
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var employee = await _empService.GetEmployee(id);
        if (employee == null) return NotFound();
        return View(employee);
    }
}