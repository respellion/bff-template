using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using Respellion.Portal.E2E.Drivers;
using Respellion.Portal.E2E.Factories;
using SeleniumExtras.WaitHelpers;
using Shouldly;

namespace Respellion.Portal.E2E.Steps.Usecases.Authentication
{
    [Binding]
    public sealed class LoginSteps
    {
        private readonly IWebDriver _driver;

        public LoginSteps(PortalWebDriver driver)
        {
            _driver = driver.Driver;
        }

        [When("I open the homepage")]
        public void WhenIOpenTheHomepage()
        {
            _driver.Navigate().GoToUrl("http://localhost:5182");
        }


        [Then("I should be redirected to the login page")]
        public void ThenIShouldBeRedirectedToTheLoginpage()
        {
            var wait = new WaitFactory(_driver).Build();

            bool redirected = wait.Until(d => d.Url.Contains("demo.duendesoftware.com/Account/Login", StringComparison.OrdinalIgnoreCase));

            redirected.ShouldBeTrue(string.Format("Expected to be redirected to the login page, but wasn't. Actual URL: {0}", _driver.Url));
        }

        [Then("when I enter the username {string} and password {string}")]
        public void ThenWhenIEnterTheUsernameAndPassword(string username, string password)
        {
            var wait = new WaitFactory(_driver).Build();

            var usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#Input_Username")));
            var passwordField = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("#Input_Password")));

            usernameField.SendKeys(username);
            passwordField.SendKeys(password);
        }

        [Then("I click the login button")]
        public void ThenIClickTheLoginButton()
        {
            var wait = new WaitFactory(_driver).Build();

            var loginButton = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("body > div > div > div.row > div:nth-child(1) > div > div.card-body > form > button.btn.btn-primary")));
            loginButton.Click();
        }

        [Then("I should be redirected back to the application")]
        public void ThenIShouldBeRedirectedBackToTheApplication()
        {
            var wait = new WaitFactory(_driver).Build();
            bool redirected = wait.Until(d => d.Url.Contains("http://localhost:5182", StringComparison.OrdinalIgnoreCase));
        }

    }
}
