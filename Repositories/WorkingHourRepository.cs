
using System.Net;
using Microsoft.EntityFrameworkCore;

public class WorkingHourRepository : IWorkingHourRepository
{
    private readonly AppDbContext _context;

    public WorkingHourRepository(AppDbContext context) => _context = context;

    public async Task<WorkingHour> CreateWorkingHour(WorkingHour workingHour)
    {
        _context.WorkingHours.Add(workingHour);
        await _context.SaveChangesAsync();
        return workingHour;
    }

    public async Task DeleteWorkingHour(int id)
    {
        WorkingHour? workingHour = await _context.WorkingHours.FindAsync(id);
        if (workingHour != null)
        {
            _context.WorkingHours.Remove(workingHour);
            await _context.SaveChangesAsync();
        }
        else
        {
            throw new Exception(message: "Workinghour not found");
        }
    }

    public Task<List<WorkingHour>> GetAllWorkingHours()
    {
        return _context.WorkingHours.ToListAsync();
    }

    public async Task<WorkingHour> GetWorkingHour(int id)
    {
        WorkingHour? workingHour = await _context.WorkingHours.FindAsync(id);
        if (workingHour != null)
        {
            return workingHour;
        }
        else
        {
            throw new Exception(message: "Workoinghour not found");
        }
    }


    public async Task<WorkingHour> UpdateWorkingHour(WorkingHour workingHour)
    {
        _context.WorkingHours.Update(workingHour);
        await _context.SaveChangesAsync();
        return workingHour;
    }
}