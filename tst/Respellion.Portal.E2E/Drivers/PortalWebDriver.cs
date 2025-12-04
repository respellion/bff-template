using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Respellion.Portal.E2E.Drivers;

[Binding] // Makes this visible to Reqnroll's DI container
public class PortalWebDriver : IDisposable
{
    public IWebDriver Driver { get; private set; }

    public PortalWebDriver()
    {
        var options = new ChromeOptions();
        options.AddArgument("--incognito");
        Driver = new ChromeDriver(options);
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }
}
