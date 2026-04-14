using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace MarsAutomation.Pages
{
    public class EducationPage
    {
        private readonly IWebDriver driver;
        public EducationPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement AddNewButton => driver.FindElement(By.CssSelector("div[class='ui bottom attached tab segment tooltip-target active'] div[class='ui teal button ']"));
        private IWebElement UniversityInput => driver.FindElement(By.XPath("//input[@placeholder='College/University Name']"));
        private IWebElement CountryDropdown => driver.FindElement(By.CssSelector("select[name='country']"));
        private IWebElement TitleDropdown => driver.FindElement(By.XPath("//select[@name='title']"));
        private IWebElement DegreeInput => driver.FindElement(By.CssSelector("input[placeholder='Degree']"));
        private IWebElement GraduationYearDropdown => driver.FindElement(By.XPath("//select[@name='yearOfGraduation']"));


        private IWebElement AddButton => driver.FindElement(By.CssSelector("input[value='Add']"));

        private IWebElement UpdateButton => driver.FindElement(By.CssSelector("input[value='Update']"));

        private IWebElement CancelButton => driver.FindElement(By.CssSelector("input[value='Cancel']"));
        private IWebElement AlertMessage => driver.FindElement(By.XPath("//div[@class='ns-box-inner']"));

        private static void SelectByText(IWebElement dropdown, string text) => new SelectElement(dropdown).SelectByText(text);

        public void ClickAddNew() => AddNewButton.Click();

        public void FillEducationForm(string university, string country, string title, string degree, string year)
        {
            if (!string.IsNullOrEmpty(university))
            {
                UniversityInput.Clear();
                UniversityInput.SendKeys(university);
            }
            if (!string.IsNullOrEmpty(country))
                SelectByText(CountryDropdown, country);

            if (!string.IsNullOrEmpty(title))
                SelectByText(TitleDropdown, title);

            if (!string.IsNullOrEmpty(degree))
            {
                DegreeInput.Clear();
                DegreeInput.SendKeys(degree);
            }
            if (!string.IsNullOrEmpty(year))
                SelectByText(GraduationYearDropdown, year);
        }
        public void ClickAdd() => AddButton.Click();
        public void ClickUpdate() => UpdateButton.Click();
        public void ClickCancel() => CancelButton.Click();

        public void UpdateUniversity(string university)
        {
            UniversityInput.Clear();
            if (!string.IsNullOrEmpty(university))
                UniversityInput.SendKeys(university);
        }

        public void ClickEditOnRow(int rowIndex = 0)
        {
            var editIcons = driver.FindElements(By.XPath("//tbody[1]/tr[1]/td[6]/span[1]/i[1]"));
            editIcons[rowIndex].Click();
        }

        public void ClickDeleteOnRow(int rowIndex = 0)
        {
            var deleteIcons = driver.FindElements(By.XPath("/html[1]/body[1]/div[1]/div[1]/section[2]/div[1]/div[1]/div[1]/div[3]/form[1]/div[4]/div[1]/div[2]/div[1]/table[1]/tbody[1]/tr[1]/td[6]/span[2]/i[1]"));
            deleteIcons[rowIndex].Click();
        }

        public string GetAlertMessage()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => AlertMessage.Displayed);
            return AlertMessage.Text;
        }

        public string GetPageHeader() => driver.FindElement(By.XPath("//h3[normalize-space()='Education']")).Text;

        public bool IsFormDisplayed()
        {
            try
            {
                return UniversityInput.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsRecordVisible(string university) => driver.FindElements(By.XPath($"//td[normalize-space()='{university}']")).Count > 0;

        public bool IsAddButtonColourGreen()
        {
            var bgColor = AddButton.GetCssValue("background-color");
            return bgColor.Contains("0, 128, 0") ||
                   bgColor.Contains("0,128,0") ||
                   bgColor.ToLower().Contains("green");
        }

    }
}

