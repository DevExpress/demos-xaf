namespace MainDemo.WebAPI.Tests.Dto {
    public class Department {
        public Guid Oid { get; set; }
        public string Title { get; set; }
        public string Office { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Position> Positions { get; set; }
        public Employee DepartmentHead { get; set; }
    }
}
