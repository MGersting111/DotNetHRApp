
public interface IEmployeeService
{
    Task<IEnumerable<Employee>> GetEmployeesAsync();
    Task<Employee> GetEmployee(int empId);
    Task CreateEmployee(Employee employee);
    Task DeleteEmployee(int empId);
    Task UpdateEmployee(Employee employee);
}