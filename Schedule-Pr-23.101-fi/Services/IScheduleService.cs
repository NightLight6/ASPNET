using Schedule_Pr_23._101_fi.DTO;

namespace Schedule_Pr_23._101_fi.Services
{
    public interface IScheduleService
    {
        Task<List<ScheduleByDateDto>> GetScheduleForGroup(string groupName, DateTime startDate, DateTime endDate);
        Task<List<string>> GetAllGroupNames();
    }
}
