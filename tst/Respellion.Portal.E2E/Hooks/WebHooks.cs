using Reqnroll;
using Respellion.Portal.E2E.Drivers;

namespace Respellion.Portal.E2E.Hooks
{
    public class WebHooks
    {
        private readonly PortalWebDriver _driver;

        public WebHooks(PortalWebDriver driverSupport)
        {
            _driver = driverSupport;
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            // You could add logic here if needed (maximize window, etc.)
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _driver.Dispose();
        }
    }
}
