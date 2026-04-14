using MarsAutomation.Base;
using MarsAutomation.Pages;
using NUnit.Framework;

namespace MarsAutomation.Tests
{
    [TestFixture]
    [Category("Education")]
    public class EducationTests : BaseTest
    {
        private LoginPage     _loginPage     = null!;
        private ProfilePage   _profilePage   = null!;
        private EducationPage _educationPage = null!;

        [SetUp]
        public void SetUp()
        {
            base.Initdriver();
            _loginPage     = new LoginPage(Driver);
            _profilePage   = new ProfilePage(Driver);
            _educationPage = new EducationPage(Driver);
            _loginPage.Login(TestData.Credentials.Email , TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickEducationTab();
        }
        [Test]
        [Description("TC_101: Navigation to Education tab with valid credentials")]
        public void TC101_NavigateToEducationTab_ShouldDisplayCorrectContent()
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    _educationPage.GetPageHeader(),
                    Is.EqualTo("Education"),
                    "Header should read 'Education'");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Did you attend a college or university?"),
                    "Sub-header 1 missing");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Describe your educational background"),
                    "Sub-header 2 missing");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Add New"),
                    "'Add New' button should be present");
            });
        }

        [Test]
        [Description("TC_201: Clicking Add New button shows the education entry form")]
        public void TC201_ClickAddNew_ShouldShowEducationForm()
        {
            _educationPage.ClickAddNew();

            Assert.That(
                _educationPage.IsFormDisplayed(),
                Is.True,
                "Education form should appear after clicking Add New");
        }

        [Test]
        [Description("TC_202: Clicking Add New again collapses / hides the form")]
        public void TC202_ClickAddNewTwice_ShouldToggleFormOff()
        {
            _educationPage.ClickAddNew();   
            _educationPage.ClickAddNew();   

            Assert.That(
                _educationPage.IsFormDisplayed(),
                Is.False,
                "Education form should disappear after clicking Add New a second time");
        }

        [Test]
        [Description("TC_203: Clicking Add with all fields empty shows validation alert")]
        public void TC203_ClickAddWithNoFields_ShouldShowValidationAlert()
        {
            _educationPage.ClickAddNew();
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields));
        }

        [Test]
        [Description("TC_205: Clicking Add with only University name shows validation alert")]
        public void TC205_ClickAddWithOnlyUniversity_ShouldShowValidationAlert()
        {
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                TestData.Education.Valid.University, "", "", "", "");
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields));
        }

        [Test]
        [Category("Regression")]
        [Description("TC_206: Clicking Add with only one field filled at a time shows validation alert")]
        public void TC206_ClickAddOneFieldAtATime_ShouldAlwaysShowValidationAlert()
        {
            var ed = TestData.Education.Valid;
            _educationPage.ClickAddNew();

            _educationPage.FillEducationForm("", ed.Country, "", "", "");
            _educationPage.ClickAdd();
            Assert.That(_educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields),
                "Country only — should still require all fields");

            _educationPage.FillEducationForm("", "", ed.Title, "", "");
            _educationPage.ClickAdd();
            Assert.That(_educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields),
                "Title only — should still require all fields");

            _educationPage.FillEducationForm("", "", "", ed.Degree, "");
            _educationPage.ClickAdd();
            Assert.That(_educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields),
                "Degree only — should still require all fields");

            _educationPage.FillEducationForm("", "", "", "", ed.Year);
            _educationPage.ClickAdd();
            Assert.That(_educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterAllFields),
                "Year only — should still require all fields");
        }

        [Test]
        [Description("TC_207: Add new Education with all valid fields shows success alert")]
        public void TC207_AddEducationWithAllValidFields_ShouldShowSuccessAlert()
        {
            var ed = TestData.Education.Valid;
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationAdded));
        }

        [Test]
        [Description("TC_208: Added Education record persists after signing in again")]
        public void TC208_AddedEducation_ShouldPersistAfterReLogin()
        {
            var ed = TestData.Education.Valid;
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickAdd();

    
            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickEducationTab();

            Assert.That(
                _educationPage.IsRecordVisible(ed.University),
                Is.True,
                "Education record should still be visible after re-login");
        }

        [Test]
        [Description("TC_210: Adding a duplicate Education entry shows already-exists alert")]
        public void TC210_AddDuplicateEducation_ShouldShowAlreadyExistsAlert()
        {
            var ed = TestData.Education.Valid;

            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickAdd();

            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationAlreadyExists));
        }

        [Test]
        [Description("TC_211: Same university name but different country is accepted as new entry")]
        public void TC211_SameUniversityDifferentCountry_ShouldBeAccepted()
        {
            var ed = TestData.Education.ValidAlt;
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationAdded));
        }

        [Test]
        [Description("TC_212: [KNOWN BUG] Special character input should be rejected but is accepted")]
        public void TC212_InvalidSpecialCharInput_KnownBug_CurrentlyAccepted()
        {
            var inv = TestData.Education.Invalid;
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                inv.University, inv.Country, inv.Title, inv.Degree, inv.Year);
            _educationPage.ClickAdd();

            var alert = _educationPage.GetAlertMessage();

            // This is a documented bug — system accepts invalid input
            Assert.Warn($"[BUG TC_212] Expected a validation error but system responded: '{alert}'");
        }

        [Test]
        [Description("TC_213: Clicking Cancel discards changes and hides the form")]
        public void TC213_CancelAdd_ShouldDiscardChangesAndHideForm()
        {
            var ed = TestData.Education.ValidAlt;
            _educationPage.ClickAddNew();
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickCancel();

            Assert.That(
                _educationPage.IsFormDisplayed(),
                Is.False,
                "Form should be hidden after Cancel");
        }

        [Test]
        [Description("TC_214: Add button changes colour to green after clicking with empty fields")]
        public void TC214_AddButton_ShouldTurnGreenWhenClickedWithEmptyFields()
        {
            _educationPage.ClickAddNew();
            _educationPage.ClickAdd();

            Assert.That(
                _educationPage.IsAddButtonColourGreen(),
                Is.True,
                "Add button background should turn green");
        }

   

        [Test]
        [Description("TC_301: Clicking the edit button shows the pre-populated edit form")]
        public void TC301_ClickEdit_ShouldShowEditForm()
        {
            _educationPage.ClickEditOnRow(0);

            Assert.That(
                _educationPage.IsFormDisplayed(),
                Is.True,
                "Edit form should be visible after clicking the edit icon");
        }

        [Test]
        [Description("TC_302: Editing an existing Education record shows the updated alert")]
        public void TC302_EditEducation_ShouldShowUpdatedAlert()
        {
            _educationPage.ClickEditOnRow(0);
            _educationPage.UpdateUniversity(TestData.Education.EditedUniversity);
            _educationPage.ClickUpdate();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationUpdated));
        }

        [Test]
        [Description("TC_303: Edited Education record is visible after signing in again")]
        public void TC303_EditedEducation_ShouldPersistAfterReLogin()
        {
            _educationPage.ClickEditOnRow(0);
            _educationPage.UpdateUniversity(TestData.Education.EditedUniversity);
            _educationPage.ClickUpdate();

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickEducationTab();

            Assert.That(
                _educationPage.IsRecordVisible(TestData.Education.EditedUniversity),
                Is.True,
                "Edited university name should persist after re-login");
        }

        [Test]
        [Description("TC_304: Clicking Cancel on the edit form discards changes")]
        public void TC304_CancelEdit_ShouldDiscardChanges()
        {
            _educationPage.ClickEditOnRow(0);
            _educationPage.UpdateUniversity(TestData.Education.CancelUniversity);
            _educationPage.ClickCancel();

            Assert.Multiple(() =>
            {
                Assert.That(
                    _educationPage.IsFormDisplayed(),
                    Is.False,
                    "Form should be dismissed after Cancel");

                Assert.That(
                    _educationPage.IsRecordVisible(TestData.Education.CancelUniversity),
                    Is.False,
                    "Cancelled change should not appear in the table");
            });
        }

        [Test]
        [Description("TC_305: Editing a record to match an existing one shows already-exists alert")]
        public void TC305_EditRecordToDuplicate_ShouldShowAlreadyExistsAlert()
        {
            var ed = TestData.Education.Valid;
            _educationPage.ClickEditOnRow(0);
            _educationPage.FillEducationForm(
                ed.University, ed.Country, ed.Title, ed.Degree, ed.Year);
            _educationPage.ClickUpdate();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationAlreadyExists));
        }

        [Test]
        [Description("TC_306: Editing same university with a different Title shows updated alert")]
        public void TC306_EditWithDifferentTitle_ShouldShowUpdatedAlert()
        {
            var ed = TestData.Education.ValidAlt;
            _educationPage.ClickEditOnRow(0);
            _educationPage.FillEducationForm(
                ed.University, ed.Country, TestData.Education.EditedTitle,
                ed.Degree, ed.Year);
            _educationPage.ClickUpdate();

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationUpdated));
        }

        [Test]
        [Description("TC_307: Update button turns green when clicked with the University field cleared")]
        public void TC307_UpdateButton_ShouldTurnGreenWhenUniversityCleared()
        {
            _educationPage.ClickEditOnRow(0);
            _educationPage.UpdateUniversity("");   
            _educationPage.ClickUpdate();

            Assert.That(
                _educationPage.IsAddButtonColourGreen(),
                Is.True,
                "Update button should turn green when a required field is empty");
        }

        [Test]
        [Description("TC_401: Deleting an Education record shows the removed alert")]
        public void TC401_DeleteEducation_ShouldShowDeletedAlert()
        {
            _educationPage.ClickDeleteOnRow(0);

            Assert.That(
                _educationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.EducationDeleted));
        }

        [Test]
        [Description("TC_402: Deleted Education record is not visible after browser refresh")]
        public void TC402_DeletedEducation_ShouldNotAppearAfterRefresh()
        {
            var university = TestData.Education.Valid.University;
            _educationPage.ClickDeleteOnRow(0);

            Driver.Navigate().Refresh();
            _profilePage.ClickEducationTab();

            Assert.That(
                _educationPage.IsRecordVisible(university),
                Is.False,
                "Deleted record should not be visible after page refresh");
        }

        [Test]
        [Description("TC_403: Deleted Education record is not visible after signing in again")]
        public void TC403_DeletedEducation_ShouldNotAppearAfterReLogin()
        {
            var university = TestData.Education.Valid.University;
            _educationPage.ClickDeleteOnRow(0);

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickEducationTab();

            Assert.That(
                _educationPage.IsRecordVisible(university),
                Is.False,
                "Deleted record should not be visible after re-login");
        }
    }
}
