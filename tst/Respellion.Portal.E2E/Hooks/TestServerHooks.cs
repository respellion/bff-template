using Reqnroll;
using System.Diagnostics;

namespace Respellion.Portal.E2E.Hooks
{
    [Binding]
    public static class TestServerHooks
    {
        private static Process? _appProcess;
        private static string _baseUrl = "http://localhost:5182";

        [BeforeTestRun(Order = 0)]
        public static void StartApp()
        {
            // Start your app (dotnet run or executable)
            _appProcess = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    Arguments = "run --project ../../../../../misc/aspire/Respellion.Bff.Aspire/Respellion.Bff.Aspire.csproj",
                    RedirectStandardOutput = true,
                    UseShellExecute = false
                }
            };
            _appProcess.Start();

            // Wait until it’s responding
            WaitUntilAppIsReady(_baseUrl);
        }

        [AfterTestRun]
        public static void StopApp()
        {
            if (_appProcess != null && !_appProcess.HasExited)
            {
                _appProcess.Kill(entireProcessTree: true);
                _appProcess.Dispose();
            }
        }

        private static void WaitUntilAppIsReady(string url, int timeoutSeconds = 30)
        {
            using var http = new HttpClient();
            var timeout = DateTime.Now.AddSeconds(timeoutSeconds);

            while (DateTime.Now < timeout)
            {
                try
                {
                    var resp = http.GetAsync(url).GetAwaiter().GetResult();
                    if (resp.IsSuccessStatusCode)
                        return;
                }
                catch
                {
                    Thread.Sleep(500);
                }
            }

            throw new Exception($"App did not respond at {url} within {timeoutSeconds}s");
        }
    }
}
