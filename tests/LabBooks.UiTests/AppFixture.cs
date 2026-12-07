using System.Diagnostics;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace LabBooks.UiTests;

// Запускає веб-застосунок на чистій базі та відкриває Chrome один раз для всіх UI-тестів
public class AppFixture : IDisposable
{
    public const string BaseUrl = "http://127.0.0.1:5090";

    private readonly Process _app;
    public IWebDriver Driver { get; }

    public AppFixture()
    {
        var webDir = FindWebProjectDir();
        var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name; // Debug або Release
        var dll = Path.Combine(webDir, "bin", configuration, "net10.0", "LabBooks.Web.dll");

        // кожен запуск тестів починається з нової бази з початковими даними
        var dbPath = Path.Combine(AppContext.BaseDirectory, "labbooks-uitests.db");
        File.Delete(dbPath);

        var start = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = webDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.ArgumentList.Add(dll);
        start.ArgumentList.Add("--urls");
        start.ArgumentList.Add(BaseUrl);
        start.Environment["ASPNETCORE_ENVIRONMENT"] = "Testing";
        start.Environment["ConnectionStrings__Default"] = $"Data Source={dbPath}";

        _app = Process.Start(start)!;
        _app.OutputDataReceived += (_, _) => { };
        _app.ErrorDataReceived += (_, _) => { };
        _app.BeginOutputReadLine();
        _app.BeginErrorReadLine();
        WaitUntilAppStarts();

        var options = new ChromeOptions();
        if (Environment.GetEnvironmentVariable("UI_HEADLESS") != "false")
            options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1280,900");
        options.AddArgument("--lang=uk");
        Driver = new ChromeDriver(options);
    }

    private void WaitUntilAppStarts()
    {
        using var http = new HttpClient();
        for (int i = 0; i < 60; i++)
        {
            try
            {
                if (http.GetAsync(BaseUrl).Result.IsSuccessStatusCode)
                    return;
            }
            catch (AggregateException)
            {
                // сервер ще не слухає порт
            }
            Thread.Sleep(500);
        }
        throw new Exception("Застосунок не запустився за 30 секунд");
    }

    private static string FindWebProjectDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "LabBooks.sln")))
            dir = dir.Parent;
        if (dir == null)
            throw new Exception("Не знайдено LabBooks.sln");
        return Path.Combine(dir.FullName, "src", "LabBooks.Web");
    }

    public void Dispose()
    {
        Driver.Quit();
        if (!_app.HasExited)
            _app.Kill(true);
        _app.Dispose();
    }
}

[CollectionDefinition("Web app")]
public class WebAppCollection : ICollectionFixture<AppFixture>
{
}
