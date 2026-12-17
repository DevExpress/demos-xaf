using System.ComponentModel;
using DevExpress.AIIntegration;
using DevExpress.ExpressApp.AI.Controllers;
using MainDemo.Module.BusinessObjects;

namespace MainDemo.Module.Controllers.AI;

public class CreateEmployeeDto {
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string DepartmentName { get; set; }
    public string PhoneNumber { get; set; }
}

public class EmployeeCreationAIToolsController : AIToolsControllerBase {
    [AIIntegrationTool]
    [Description("Get list of all available departments. Use this to find the correct department name before creating an employee.")]
    public string GetAllDepartments() {
        using var objectSpace = Application.CreateObjectSpace(typeof(Department));
        var departments = objectSpace.GetObjects<Department>().Select(d => d.Title).ToList();
        if(departments.Count == 0) {
            return "No departments available.";
        }
        return $"Available departments: {string.Join(", ", departments)}";
    }

    [AIIntegrationTool]
    [Description("Creates a new Employee from structured input. LLM should deserialize the user request into the CreateEmployeeDto DTO with properly typed fields: FirstName, LastName, Email, etc.")]
    public string CreateEmployee(
        [Description("Employee input with properly typed fields: FirstName, LastName, Email, etc.")]
            CreateEmployeeDto input) {
        ArgumentNullException.ThrowIfNull(input);
        if(string.IsNullOrWhiteSpace(input.FirstName)) {
            throw new ArgumentException("FirstName cannot be empty.");
        }
        if(string.IsNullOrWhiteSpace(input.LastName)) {
            throw new ArgumentException("LastName cannot be empty.");
        }

        var objectSpace = Application.CreateObjectSpace(typeof(Employee));
        var employee = objectSpace.CreateObject<Employee>();

        employee.FirstName = input.FirstName;
        employee.LastName = input.LastName;
        employee.Email = input.Email;
        if(!string.IsNullOrEmpty(input.DepartmentName)) {
            var department = objectSpace.FirstOrDefault<Department>(d => d.Title == input.DepartmentName);
            if(department != null) {
                employee.Department = department;
            } else {
                objectSpace.Dispose();
                throw new ArgumentException($"Department '{input.DepartmentName}' not found.");
            }
        }
        if(!string.IsNullOrEmpty(input.PhoneNumber)) {
            var phoneNumber = objectSpace.CreateObject<PhoneNumber>();
            phoneNumber.Number = input.PhoneNumber;
            employee.PhoneNumbers.Add(phoneNumber);
        }

        var detailView = Application.CreateDetailView(objectSpace, employee, true);
        Application.ShowViewStrategy.ShowViewFromCommonView(detailView);
        return $"Employee '{employee.FullName}' is ready for review. Save the detail view to confirm the creation.";
    }
}
