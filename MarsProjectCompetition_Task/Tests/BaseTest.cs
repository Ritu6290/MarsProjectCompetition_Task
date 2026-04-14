using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using MarsAutomation.Utilities;
using NUnit.Framework;

namespace MarsAutomation.Base
{
    public class BaseTest
    {
        protected IWebDriver    Driver   { get; private set; } = null!;
        protected TestDataModel TestData { get; private set; } = null!;

       
        public void Initdriver()
        {

            TestData = JsonReader.Load();
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

           
            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Driver.Manage().Timeouts().PageLoad     = TimeSpan.FromSeconds(30);

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
         
        }

        [TearDown]
        public void TearDown()
        {
           Driver.Quit();
            Driver.Dispose();
        }
    }
}
