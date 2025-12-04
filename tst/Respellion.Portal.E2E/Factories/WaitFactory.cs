using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Respellion.Portal.E2E.Factories
{
    internal class WaitFactory
    {
        private readonly IWebDriver _driver;

        public WaitFactory(IWebDriver driver)
        {
            _driver = driver;
        }

        public WebDriverWait Build(int timeoutSeconds = 15, int intervalSeconds = 1)
        {
            return new WebDriverWait(new SystemClock(), _driver, TimeSpan.FromSeconds(timeoutSeconds), TimeSpan.FromSeconds(intervalSeconds));
        }
    }
}
