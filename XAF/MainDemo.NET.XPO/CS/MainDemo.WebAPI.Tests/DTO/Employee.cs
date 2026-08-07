namespace MainDemo.WebAPI.Tests.Dto {
    public class Employee {
        public Guid Oid { get; set; }
        public List<DemoTask> Tasks { get; set; }
        public Department Department { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
