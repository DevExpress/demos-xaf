#nullable enable
using System.Diagnostics;
using System.IO;
using DevExpress.EasyTest.Framework;
using OpenQA.Selenium;
using Xunit;

[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]

// Refer to the following article for more information: https://docs.devexpress.com/eXpressAppFramework/403852/

namespace OutlookInspiredDemo.E2E.Tests;
public class OutlookInspiredDemoTests : IDisposable {
    const string BlazorAppName = "OutlookInspiredDemoBlazor";
    const string WinAppName = "OutlookInspiredDemoWin";
    const string HostDbName = "OutlookInspiredDemo";
    const string Tenant1DbName = "OutlookInspiredDemo_company1";
    const string Tenant2DbName = "OutlookInspiredDemo_company2";
    EasyTestFixtureContext FixtureContext { get; } = new EasyTestFixtureContext();

    public OutlookInspiredDemoTests() {
        FixtureContext.RegisterApplications(
            new BlazorApplicationOptions(BlazorAppName, BlazorAppPath, browser: "Chrome"),
            new WinApplicationOptions(WinAppName, WinAppPath)
        );
        FixtureContext.RegisterDatabases(new DatabaseOptions(HostDbName, HostDbName, server: "(localdb)\\mssqllocaldb"));
    }
    public void Dispose() {
        try {
            FixtureContext.CloseRunningApplications();
            // Temporary fix for VS2022 17.14 because it doesn't execute Application.ApplicationExited event after process.CloseMainWindow()
            // and so we cannot stop the MiddleTier server after the test. The problem is reproduced only with xUnit.v3 and Microsoft.Testing.Platform.
            Process? existProc = Process.GetProcessesByName("OutlookInspiredDemo.MiddleTier").FirstOrDefault();
            if(existProc != null) {
                existProc.Kill();
                existProc.WaitForExit();
            }
        }
        finally {
            // the logs are copied and the context stops listening to the harness events (one context per test)
            // also when an application could not be closed
            try {
                CopyApplicationLogs();
            }
            finally {
                ((IDisposable)FixtureContext).Dispose();
            }
        }
    }
    // The application's eXpressAppFramework.log explains a failed start, but the CI job uploads OUTPUT_DIRECTORY
    // only, and this class is not a BaseFixture, which copies the logs itself. Copied after the applications are
    // closed, so the log is complete.
    void CopyApplicationLogs() {
        string? outputDirectory = Environment.GetEnvironmentVariable("OUTPUT_DIRECTORY");
        if(string.IsNullOrEmpty(outputDirectory)) {
            return;
        }
        string testName = TestContext.Current.Test?.TestDisplayName ?? "test";
        foreach(char invalid in Path.GetInvalidFileNameChars()) {
            testName = testName.Replace(invalid, '_');
        }
        foreach((string application, string folder) in new[] { (BlazorAppName, Path.Combine(BlazorAppPath, "bin", "EasyTest")), (WinAppName, Path.GetDirectoryName(WinAppPath) ?? "") }) {
            if(!Directory.Exists(folder)) {
                continue;
            }
            foreach(string log in Directory.GetFiles(folder, "eXpressAppFramework*.log")) {
                try {
                    Directory.CreateDirectory(outputDirectory);
                    File.Copy(log, Path.Combine(outputDirectory, $"{testName}.{application}.{Path.GetFileName(log)}"), true);
                }
                catch(IOException) {
                }
            }
        }
    }

    [Theory]
    [InlineData(BlazorAppName)]
    [InlineData(WinAppName)]
    public void SwitchBetweenTenants(string applicationName) {
        FixtureContext.DropDB(HostDbName);
        FixtureContext.DropDB(Tenant1DbName);
        FixtureContext.DropDB(Tenant2DbName);

        var appContext = FixtureContext.CreateApplicationContext(applicationName);
        appContext.RunApplication();

        appContext.GetForm().FillForm(("User Name", "Admin"));
        appContext.GetAction("Log In").Execute();
        Assert.True(appContext.Navigate("Users"));
        Assert.True(appContext.GetGrid().RowExists(("User Name", "Admin")));
        appContext.GetAction("Log Off").Execute();

        appContext.GetForm().FillForm(("User Name", "Admin@company1.com"));
        appContext.GetAction("Log In").Execute();
        Assert.True(appContext.Navigate("Admin Portal.Users"));
        appContext.GetAction("Filter by Text").Execute("Admin");
        Assert.True(appContext.GetGrid().RowExists(("User Name", "Admin@company1.com")));
        appContext.GetAction("Log Off").Execute();

        appContext.GetForm().FillForm(("User Name", "Admin@company2.com"));
        appContext.GetAction("Log In").Execute();
        Assert.True(appContext.Navigate("Admin Portal.Users"));
        appContext.GetAction("Filter by Text").Execute("Admin");
        Assert.True(appContext.GetGrid().RowExists(("User Name", "Admin@company2.com")));
        appContext.GetAction("Log Off").Execute();
    }

    [Theory]
    [InlineData(BlazorAppName)]
    [InlineData(WinAppName)]
    public void CheckListViewsInHostUI(string applicationName) {
        FixtureContext.DropDB(HostDbName);
        var appContext = FixtureContext.CreateApplicationContext(applicationName);
        appContext.RunApplication();

        appContext.GetForm().FillForm(("User Name", "Admin"));
        appContext.GetAction("Log In").Execute();
        Assert.True(appContext.Navigate("Users"));
        Assert.True(appContext.GetGrid().RowExists(("User Name", "Admin")));
        Assert.True(appContext.Navigate("Tenants"));
        Assert.True(appContext.GetGrid().RowExists(("Name", "company1.com")));
        Assert.True(appContext.GetGrid().RowExists(("Name", "company2.com")));
        Assert.True(appContext.Navigate("TaxRate"));
        Assert.True(appContext.GetGrid().GetRowCount() > 0);
        appContext.Navigate("Welcome");
    }

    [Theory]
    [InlineData(BlazorAppName)]
    [InlineData(WinAppName)]
    public void CheckListViewsInTenantUI(string applicationName) {
        FixtureContext.DropDB(HostDbName);
        FixtureContext.DropDB(Tenant1DbName);
        var appContext = FixtureContext.CreateApplicationContext(applicationName);
        appContext.RunApplication();

        appContext.GetForm().FillForm(("User Name", "Admin"));
        appContext.GetAction("Log In").Execute();
        appContext.GetAction("Log Off").Execute();
        appContext.GetForm().FillForm(("User Name", "Admin@company1.com"));
        appContext.GetAction("Log In").Execute();
        Assert.True(appContext.Navigate("Default.My Details"));
        Assert.Equal("Admin@company1.com", appContext.GetForm().GetPropertyValue("User Name"));
        Assert.True(appContext.GetGrid("Roles").GetRowCount() > 0);

        Assert.True(appContext.Navigate("Welcome"));

        Assert.True(appContext.Navigate("Admin Portal.Users"));
        Assert.True(appContext.GetGrid().GetRowCount() > 0);

        Assert.True(appContext.Navigate("Admin Portal.Role"));
        Assert.True(appContext.GetGrid().GetRowCount() > 0);

        Assert.True(appContext.Navigate("Employee"));
        Assert.True(appContext.GetGrid("Employee").GetRowCount() > 0);

        Assert.True(appContext.Navigate("Evaluation"));
        Assert.True(appContext.GetGrid().GetRowCount() > 0);

        Assert.True(appContext.Navigate("Customer"));
        //custom control - cannot check content

        Assert.True(appContext.Navigate("Order"));
        Assert.True(appContext.GetGrid("Order").GetRowCount() > 0);

        Assert.True(appContext.Navigate("Product"));
        Assert.True(appContext.GetGrid("Product").GetRowCount() > 0);

        Assert.True(appContext.Navigate("Opportunities"));
        //dashboard view - cannot check content

        Assert.True(appContext.Navigate("Reports.Report"));
        Assert.True(appContext.GetGrid("").GetRowCount() > 0);

        Assert.True(appContext.Navigate("Reports.Mail Merge Template"));
        Assert.True(appContext.GetGrid("").GetRowCount() > 0);
    }


    string BlazorAppPath {
        get {
            return @$"{Environment.CurrentDirectory}\..\..\..\..\OutlookInspiredDemo.Blazor.Server";
        }
    }

    string WinAppPath {
        get {
            return @$"{Environment.CurrentDirectory}\..\..\..\..\OutlookInspiredDemo.Win\bin\EasyTest\OutlookInspiredDemo.Win.exe";
        }
    }
}
#nullable restore
