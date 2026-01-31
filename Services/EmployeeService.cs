

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo)
    {
        _repo = repo;
    }

    public async Task CreateEmployee(Employee employee)
    {
        await _repo.CreateEmployee(employee);
    }

    public async Task DeleteEmployee(int empId)
    {
        await _repo.DeleteEmployee(empId);
    }

    public async Task<Employee> GetEmployee(int empId)
    {
        return await _repo.GetEmployee(empId);
    }

    public async Task<IEnumerable<Employee>> GetEmployeesAsync()
    {
        return await _repo.GetAllEmployees();
    }

    public async Task UpdateEmployee(Employee employee)
    {
        await _repo.UpdateEmployee(employee);
    }
}