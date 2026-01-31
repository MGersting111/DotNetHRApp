public interface IWorkingHoursService
{
    Task<IEnumerable<WorkingHour>> GetAllWorkingHours();
    Task<WorkingHour> GetWorkingHour(int id);

    Task<WorkingHour> CreateWorkingHour(WorkingHour workingHour);

    Task<WorkingHour> UpdateWorkingHour(WorkingHour workingHour);
    Task DeleteWorkingHour(int id);
}