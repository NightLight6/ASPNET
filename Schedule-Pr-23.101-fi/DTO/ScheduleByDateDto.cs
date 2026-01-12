namespace Schedule_Pr_23._101_fi.DTO
{
    public class ScheduleByDateDto
    {
        public DateTime LessonDate { get; set; }
        public string Weekday { get; set; } = null!;
        public List<LessonDto> Lessons { get; set; } = new();
    }
}
