using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MarsAutomation.Pages
{
    public class CertificationPage
    {
        private readonly IWebDriver    _driver;
        private readonly WebDriverWait _wait;

        private IWebElement AddNewButton => _driver.FindElement(By.CssSelector("div[class='ui bottom attached tab segment tooltip-target active'] div[class='ui teal button ']"));

        private IWebElement CertNameInput => _driver.FindElement(By.CssSelector("input[placeholder='Certificate or Award']"));

        private IWebElement CertFromInput => _driver.FindElement(By.CssSelector("input[placeholder='Certified From (e.g. Adobe)']"));

        private IWebElement YearDropdown => _driver.FindElement(By.XPath("//select[@name='certificationYear']"));

        private IWebElement AddButton => _driver.FindElement(By.XPath("//input[@value='Add']"));

        private IWebElement UpdateButton => _driver.FindElement(By.XPath("//input[@value='Update']"));

        private IWebElement CancelButton =>_driver.FindElement(By.XPath("//input[@value='Cancel']"));

        private IWebElement AlertMessage => _driver.FindElement(By.XPath( "//div[@class='ns-box-inner']"));

        public CertificationPage(IWebDriver driver)
        {
            _driver = driver;
            _wait   = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }


        public void ClickAddNew() => AddNewButton.Click();

        public void FillCertificationForm(string name, string from, string year)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                CertNameInput.Clear();
                CertNameInput.SendKeys(name);
            }
            if (!string.IsNullOrWhiteSpace(from))
            {
                CertFromInput.Clear();
                CertFromInput.SendKeys(from);
            }
            if (!string.IsNullOrWhiteSpace(year))
                new SelectElement(YearDropdown).SelectByText(year);
        }

        public void ClickAdd()    => AddButton.Click();
        public void ClickUpdate() => UpdateButton.Click();
        public void ClickCancel() => CancelButton.Click();

        public void UpdateCertName(string name)
        {
            CertNameInput.Clear();
            if (!string.IsNullOrEmpty(name))
                CertNameInput.SendKeys(name);
        }

        public void ClickEditOnRow(int rowIndex = 0)
        {
            var editIcons = _driver.FindElements(By.XPath("//body[1]/div[1]/div[1]/section[2]/div[1]/div[1]/div[1]/div[3]/form[1]/div[5]/div[1]/div[2]/div[1]/table[1]/tbody[1]/tr[1]/td[4]/span[1]/i[1]"));
            editIcons[rowIndex].Click();
        }

        public void ClickDeleteOnRow(int rowIndex = 0)
        {
            var deleteIcons = _driver.FindElements(By.XPath("//body[1]/div[1]/div[1]/section[2]/div[1]/div[1]/div[1]/div[3]/form[1]/div[5]/div[1]/div[2]/div[1]/table[1]/tbody[1]/tr[1]/td[4]/span[2]/i[1]"));
            deleteIcons[rowIndex].Click();
        }

        public string GetAlertMessage()
        {
            _wait.Until(d => AlertMessage.Displayed);
            return AlertMessage.Text;
        }

        public string GetPageHeader() =>
            _driver.FindElement(By.XPath("//h3[normalize-space()='Certification']")).Text;

        public bool IsFormDisplayed()
        {
            try   { return CertNameInput.Displayed; }
            catch (NoSuchElementException) { return false; }
        }

        public bool IsRecordVisible(string certName) =>
            _driver.FindElements(By.XPath(
                $"//section[.//h3[text()='Certifications']]//td[text()='{certName}']"))
            .Count > 0;

        public string GetCertInputBackgroundColour() =>
            CertNameInput.GetCssValue("background-color");

        public bool IsAddButtonColourGreen()
        {
            var bgColor = AddButton.GetCssValue("background-color");
            return bgColor.Contains("0, 128, 0")  ||
                   bgColor.Contains("0,128,0")    ||
                   bgColor.ToLower().Contains("green");
        }
    }
}
