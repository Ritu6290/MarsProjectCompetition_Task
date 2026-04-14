using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MarsAutomation.Pages
{
  
    public class ProfilePage
    {
        private readonly IWebDriver    _driver;
        private readonly WebDriverWait _wait;

        private IWebElement ProfileLink =>
            _driver.FindElement(By.XPath("//a[normalize-space()='Profile']"));

        private IWebElement EducationTab =>
            _driver.FindElement(By.XPath("//a[normalize-space()='Education']"));

        private IWebElement CertificationTab =>
            _driver.FindElement(By.XPath("//a[normalize-space()='Certifications']"));

        public ProfilePage(IWebDriver driver)
        {
            _driver = driver;
            _wait   = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void GoToProfile()
        {
            ProfileLink.Click();
            _wait.Until(d => EducationTab.Displayed);
        }
        public void ClickEducationTab()
        {
            EducationTab.Click();
            _wait.Until(d =>
                d.FindElement(By.XPath("//h3[text()='Education']")).Displayed);
        }
        public void ClickCertificationTab()
        {
            CertificationTab.Click();
            _wait.Until(d =>
                d.FindElement(By.XPath("//a[normalize-space()='Certifications']")).Displayed);
        }
    }
}
