

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllEmployees();
    Task<Employee> GetEmployee(int empId);

    Task<Employee> CreateEmployee(Employee employee);

    Task<Employee> UpdateEmployee(Employee employee);
    Task DeleteEmployee(int empId);

}