
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class EmployeeRepository : IEmployeeRepository
{

    private readonly AppDbContext _context;
    public EmployeeRepository(AppDbContext context) => _context = context;

    public async Task<Employee> CreateEmployee(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task DeleteEmployee(int empId)
    {
        Employee? empToDelete = await _context.Employees.FindAsync(empId);
        if (empToDelete != null)
        {
            _context.Employees.Remove(empToDelete);
            await _context.SaveChangesAsync();
        }
        else
        {
            throw new Exception(message: "User not found");
        }
        
    }

    public Task<List<Employee>> GetAllEmployees()
    {
        return _context.Employees.Include(e => e.WorkingHours).ToListAsync();
    }

    public async Task<Employee> GetEmployee(int empId)
    {
        Employee? emp = await _context.Employees.FirstOrDefaultAsync(e => e.EmpId == empId);
        if (emp != null) {
            return emp;
        } else {
            throw new Exception(message: "User not found");   
        } 
    }

    public async Task<Employee> UpdateEmployee(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
        return employee;
    }
}