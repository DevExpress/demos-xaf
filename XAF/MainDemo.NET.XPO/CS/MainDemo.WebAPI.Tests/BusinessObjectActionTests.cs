using System.Net;
using MainDemo.WebAPI.TestInfrastructure;
using Xunit;

namespace MainDemo.WebAPI.Tests;
public class BusinessObjectActionTests : BaseWebApiTest {
    public BusinessObjectActionTests(SharedTestHostHolder fixture) : base(fixture) { }

    [Fact]
    public async System.Threading.Tasks.Task Invoke_business_object_action() {
        await WebApiClient.AuthenticateAsync("Sam", "");

        var today = DateTime.Now.Date;
        var tomorrow = today.AddDays(1);
        var afterTomorrow = today.AddDays(2);

        DTO.DemoTask demoTask = new DTO.DemoTask() {
            Description = "Test demo task",
            Subject = "Do something",
            ActualWorkHours = 1,
            EstimatedWorkHours = 2,
            StartDate = today,
            DueDate = tomorrow,
            Status = MainDemo.Module.BusinessObjects.TaskStatus.NotStarted.ToString()
        };

        try {
            demoTask = await WebApiClient.PostAsync(demoTask);
            Assert.NotNull(demoTask);

            var uri = WebApiClient.GetTypeUri<DTO.DemoTask>(demoTask.Oid.ToString()) + "/Postpone";
            using var response = await WebApiClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, uri));
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            demoTask = await WebApiClient.GetByKeyAsync<DTO.DemoTask>(demoTask.Oid.ToString());
            Assert.NotNull(demoTask);
            Assert.Equal(afterTomorrow, demoTask.DueDate);
        }
        finally {
            _ = await WebApiClient.DeleteAsync<DTO.DemoTask>(demoTask.Oid.ToString());
        }
    }
}
