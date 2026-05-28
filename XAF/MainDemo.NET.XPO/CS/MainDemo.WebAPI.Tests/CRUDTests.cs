using Xunit;
using MainDemo.WebAPI.TestInfrastructure;
using System.Net;
using MainDemo.Module.BusinessObjects;
using DevExpress.ExpressApp.Security;
using System.Text;
using DevExpress.ExpressApp;
using Microsoft.Extensions.DependencyInjection;
using Task = System.Threading.Tasks.Task;

namespace MainDemo.WebAPI.Tests;

public class CRUDTests : BaseWebApiTest {
    public CRUDTests(SharedTestHostHolder fixture) : base(fixture) { }

    [Fact]
    public async System.Threading.Tasks.Task CheckUnauthorizedAccess() {
        try {
            await WebApiClient.GetAllAsync(typeof(DTO.ApplicationUser), true);
            Assert.Fail("The HttpRequestException is expected : Unauthorized");
        }
        catch(HttpRequestException e) {
            Assert.Equal(HttpStatusCode.Unauthorized, e.StatusCode);
        }
    }

    [Theory]
    [InlineData(typeof(DTO.ApplicationUser))]
    public async System.Threading.Tasks.Task GetBasic(Type boType) {
        await WebApiClient.AuthenticateAsync("John", "");
        var items = await WebApiClient.GetAllAsync(boType);
        Assert.True(items.Length > 0);
    }


    [Fact]
    public async System.Threading.Tasks.Task CreateApplicationUser() {
        await WebApiClient.AuthenticateAsync("Sam", "");
        DTO.ApplicationUser newUser = null;
        try {
            newUser = await WebApiClient.PostAsync(new DTO.ApplicationUser() {
                UserName = "<TestUser>"
            });

            Assert.NotNull(newUser);
            Assert.Equal("<TestUser>", newUser.UserName);

            var newUser_Loaded = await WebApiClient.GetByKeyAsync<DTO.ApplicationUser>(newUser.Oid.ToString());
            Assert.Equal(newUser.UserName, newUser_Loaded.UserName);
            Assert.Equal(newUser.Oid, newUser_Loaded.Oid);
        }
        finally {
            if(newUser != null) {
                var deletedObjectKey = (await WebApiClient.DeleteAsync<DTO.ApplicationUser>(newUser.Oid.ToString())).Oid;
                Assert.Equal(newUser.Oid, deletedObjectKey);
            }
        }
    }

    [Fact]
    public async System.Threading.Tasks.Task GetApplicationUserWithRef() {
        await WebApiClient.AuthenticateAsync("Sam", "");

        var results = await WebApiClient.GetAllAsync<DTO.ApplicationUser>(nameof(ApplicationUser.LoginInfo));
        var admin = results.First(x => x.UserName == "Sam");
        Assert.Equal(SecurityDefaults.PasswordAuthentication, admin.LoginInfo![0].LoginProviderName);
    }

    [Fact]
    public async System.Threading.Tasks.Task Assign_an_object_to_a_reference_property() {
        await WebApiClient.AuthenticateAsync("Sam", "");

        DTO.Employee _newEmployee = null;

        try {
            _newEmployee = await WebApiClient.PostAsync(new DTO.Employee() {
                FirstName = "Test",
                LastName = "Test",
                Email= "Test@com.com",
            });

            var newEmployee = await WebApiClient.GetByKeyAsync<DTO.Employee>(_newEmployee.Oid.ToString(), nameof(Employee.Department));
            Assert.NotNull(newEmployee);
            Assert.Null(newEmployee.Department);


            var departments = await WebApiClient.GetAllAsync<DTO.Department>();
            var department = departments.First();
            Assert.NotNull(department);

            await WebApiClient.CreateRefAsync<DTO.Employee, DTO.Department>(newEmployee.Oid.ToString(), nameof(Employee.Department), department.Oid.ToString());

            newEmployee = await WebApiClient.GetByKeyAsync<DTO.Employee>(newEmployee.Oid.ToString(), nameof(Employee.Department));
            Assert.NotNull(newEmployee);
            Assert.NotNull(newEmployee.Department);
            Assert.Equal(newEmployee.Department.Oid, department.Oid);
        }
        finally {
            if(_newEmployee != null) {
                var deletedObjectKey = (await WebApiClient.DeleteAsync<DTO.Employee>(_newEmployee.Oid.ToString())).Oid;
                Assert.Equal(_newEmployee.Oid, deletedObjectKey);
            }
        }
    }

    [Fact]
    public async System.Threading.Tasks.Task Add_an_object_to_a_collection() {
        await WebApiClient.AuthenticateAsync("Sam", "");

        DTO.DemoTask _newTask = null;

        try {
            _newTask = await WebApiClient.PostAsync(new DTO.DemoTask() {
                Subject = "123",
                Status = Module.BusinessObjects.TaskStatus.NotStarted.ToString()
            });;

            var newTask = await WebApiClient.GetByKeyAsync<DTO.DemoTask>(_newTask.Oid.ToString(), nameof(DemoTask.Employees));
            Assert.NotNull(newTask);
            Assert.Empty(newTask.Employees!);


            var employees = await WebApiClient.GetAllAsync<DTO.Employee>();
            var employee = employees.First();
            Assert.NotNull(employee);
            if(employee.Tasks != null) {
                Assert.Null(employee.Tasks.FirstOrDefault(r => r.Oid == newTask.Oid));
            }

            await WebApiClient.CreateRefAsync<DTO.Employee, DTO.DemoTask>(employee.Oid.ToString(), nameof(Employee.Tasks), newTask.Oid.ToString());

            employee = await WebApiClient.GetByKeyAsync<DTO.Employee>(employee.Oid.ToString(), nameof(employee.Tasks));
            Assert.NotNull(employee);
            Assert.NotNull(employee.Tasks.FirstOrDefault(r => r.Oid == newTask.Oid));

            newTask = await WebApiClient.GetByKeyAsync<DTO.DemoTask>(newTask.Oid.ToString(), nameof(DTO.DemoTask.Employees));
            Assert.NotNull(newTask.Employees.FirstOrDefault(r => r.Oid == employee.Oid));
        }
        finally {
            if(_newTask != null) {
                var deletedObjectKey = (await WebApiClient.DeleteAsync<DTO.DemoTask>(_newTask.Oid.ToString())).Oid;
                Assert.Equal(_newTask.Oid, deletedObjectKey);
            }
        }
    }

    public override ValueTask InitializeAsync() {
        ClearTestData();
        return base.InitializeAsync();
    }
    public override ValueTask DisposeAsync() {
        ClearTestData();
        return base.DisposeAsync();
    }
    private void ClearTestData() {
        using var scope = fixture.Host.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
        var osFactory = scope.ServiceProvider.GetRequiredService<INonSecuredObjectSpaceFactory>();
        using var os = osFactory.CreateNonSecuredObjectSpace<Employee>();

        var usersToDelete = os.GetObjectsQuery<ApplicationUser>().Where(e => e.UserName == "New User").ToArray();
        foreach(var toDelete in usersToDelete) {
            os.Delete(toDelete);
        }
        os.CommitChanges();

        var employeesToDelete = os.GetObjectsQuery<Employee>().Where(e => e.Email == "Test@com.com").ToArray();
        foreach(var toDelete in employeesToDelete) {
            os.Delete(toDelete);
        }
        os.CommitChanges();
    }
}
