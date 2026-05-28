namespace MainDemo.WebAPI.Tests.DTO {
    public class DemoTask {
        public Guid Oid { get; set; }
        public List<Employee> Employees { get; set; }
        public string Description { get; set; }
        public string Subject { get; set; }
        public string Status { get; set; } = MainDemo.Module.BusinessObjects.TaskStatus.NotStarted.ToString();
        public int ActualWorkHours { get; set; }
        public int EstimatedWorkHours { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}
