using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MarsAutomation.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private IWebElement SignInLink =>
            _driver.FindElement(By.XPath("//a[normalize-space()='Sign In']"));

        private IWebElement EmailField =>
            _driver.FindElement(By.XPath("//input[@placeholder='Email address']"));

        private IWebElement PasswordField =>
            _driver.FindElement(By.CssSelector("input[placeholder='Password']"));

        private IWebElement LoginButton =>
            _driver.FindElement(By.CssSelector(".ui.teal.fluid.button"));

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }


        public void Login(string email, string password)
        {
            SignInLink.Click();
            _wait.Until(d => EmailField.Displayed);
            EmailField.Clear();
            EmailField.SendKeys(email);
            PasswordField.Clear();
            PasswordField.SendKeys(password);
            LoginButton.Click();

        }

        public bool IsLoggedIn()
        {
            try
            {
                _wait.Until(d =>
                    d.FindElement(By.XPath("//a[contains(@href,'profile')]")).Displayed);
                return true;
            }
            catch { return false; }

        }
    }
}
