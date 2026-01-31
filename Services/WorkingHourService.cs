
class WorkingHourService : IWorkingHoursService
{
    private readonly IWorkingHourRepository _repo;

    public WorkingHourService(IWorkingHourRepository repo)
    {
        _repo = repo;
    }

    public async Task<WorkingHour> CreateWorkingHour(WorkingHour workingHour)
    {
        return await _repo.CreateWorkingHour(workingHour);
    }

    public async Task DeleteWorkingHour(int id)
    {
        await _repo.DeleteWorkingHour(id);
    }

    public async Task<IEnumerable<WorkingHour>> GetAllWorkingHours()
    {
        return await _repo.GetAllWorkingHours();
    }

    public async Task<WorkingHour> GetWorkingHour(int id)
    {
        return await _repo.GetWorkingHour(id);
    }

    public async Task<WorkingHour> UpdateWorkingHour(WorkingHour workingHour)
    {
        return await _repo.UpdateWorkingHour(workingHour);
    }
}