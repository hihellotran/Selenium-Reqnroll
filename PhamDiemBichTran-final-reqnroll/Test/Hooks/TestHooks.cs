using Microsoft.Extensions.Configuration;
using Reqnroll;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Core.Utilities;
using Core.UI;

namespace Test.Hooks;

[Binding]
public class TestHooks
{
    private static IConfiguration _configuration;
    public static ExtentReports Extent;
    
    public static ExtentTest TestLog;

    static TestHooks()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile(
                Path.Combine("Configurations", "appsettings.json"),
                optional: false,
                reloadOnChange: true);

        _configuration = builder.Build();
    }

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        string projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
        string reportPath = Path.Combine(projectRoot, "reports", "ExtentReport.html");
        
        string reportFolder = Path.Combine(projectRoot, "reports");
        if (!Directory.Exists(reportFolder)) Directory.CreateDirectory(reportFolder);

        var sparkReporter = new ExtentSparkReporter(reportPath);
        
        Extent = new ExtentReports();
        Extent.AttachReporter(sparkReporter);
        Extent.AddSystemInfo("Host Name", "TMS Automation");
        Extent.AddSystemInfo("Environment", "Test Environment");
    }

    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {

        string scenarioName = scenarioContext.ScenarioInfo.Title;
        TestLog = Extent.CreateTest(scenarioName);

        string browser = _configuration["AppSettings:Browser"] ?? "chrome";
        string url = _configuration["AppSettings:BaseUrl"];

        BrowserFactory.InitializeDriver(browser);
        var driver = BrowserFactory.GetWebDriver();
        
        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl(url);
        
        TestLog.Log(Status.Pass, $"Open URL: {url}");
    }

    [AfterStep]
    public void AfterStep(ScenarioContext scenarioContext)
    {
        var stepText = scenarioContext.StepContext.StepInfo.Text;

        if (scenarioContext.TestError == null)
        {
            TestLog.Log(Status.Pass, stepText);
        }
        else
        {
            var errorMessage = scenarioContext.TestError.Message;
            TestLog.Log(Status.Fail, $"{stepText} <br> ❌ Detail Error: {errorMessage}");
        }
    }

    [AfterScenario]
    public void AfterScenario(ScenarioContext scenarioContext)
    {
        var status = TestContext.CurrentContext.Result.Outcome.Status;
        string testName = TestContext.CurrentContext.Test.Name;

        if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            string stacktrace = TestContext.CurrentContext.Result.StackTrace;
            TestLog.Log(Status.Fail, $"#Test Name: {testName} #Status: Fail <br> {stacktrace}");
        }
        else
        {
            TestLog.Log(Status.Pass, $"#Test Name: {testName} #Status: Pass");
        }

        BrowserFactory.CleanUpWebDriver();
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Extent.Flush();
    }
}