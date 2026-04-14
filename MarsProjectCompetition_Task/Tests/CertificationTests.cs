using MarsAutomation.Base;
using MarsAutomation.Pages;
using NUnit.Framework;

namespace MarsAutomation.Tests
{
 
    [TestFixture]
    [Category("Certification")]
    public class CertificationTests : BaseTest
    {
        private LoginPage _loginPage = null!;
        private ProfilePage _profilePage = null!;
        private CertificationPage _certificationPage = null!;

        [SetUp]
        public void SetUp()
        {
            base.Initdriver();
            _loginPage = new LoginPage(Driver);
            _profilePage = new ProfilePage(Driver);
            _certificationPage = new CertificationPage(Driver);

            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickCertificationTab();
        }

        [Test]
        [Description("TC_501: Navigation to Certification tab with valid credentials")]
        public void TC501_NavigateToCertificationTab_ShouldDisplayCorrectContent()
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    _certificationPage.GetPageHeader(),
                    Is.EqualTo("Certifications"),
                    "Header should read 'Certifications'");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Do you have any certifications?"),
                    "Sub-header 1 missing");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Listing your honors and awards"),
                    "Sub-header 2 missing");

                Assert.That(
                    Driver.PageSource,
                    Does.Contain("Add New"),
                    "'Add New' button should be present");
            });
        }

        [Test]
        [Description("TC_601: Clicking Add New shows the certification entry form")]
        public void TC601_ClickAddNew_ShouldShowCertificationForm()
        {
            _certificationPage.ClickAddNew();

            Assert.That(
                _certificationPage.IsFormDisplayed(),
                Is.True,
                "Certification form should appear after clicking Add New");
        }

        [Test]
        [Description("TC_602: Clicking Add New again collapses / hides the form")]
        public void TC602_ClickAddNewTwice_ShouldToggleFormOff()
        {
            _certificationPage.ClickAddNew();   
            _certificationPage.ClickAddNew();  

            Assert.That(
                _certificationPage.IsFormDisplayed(),
                Is.False,
                "Certification form should disappear after clicking Add New a second time");
        }

        [Test]
        [Description("TC_603: Clicking Add with all fields empty shows validation alert")]
        public void TC603_ClickAddWithNoFields_ShouldShowValidationAlert()
        {
            _certificationPage.ClickAddNew();
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterCertFields));
        }

        [Test]
        [Description("TC_604: Certificate text box background turns yellow when text is entered")]
        public void TC604_CertInput_ShouldTurnYellowWhenTextEntered()
        {
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(
                TestData.Certification.Valid.Name, "", "");

            var bgColor = _certificationPage.GetCertInputBackgroundColour();

            Assert.That(
                bgColor,
                Does.Contain("255, 255, 0").Or.Contain("255,255,0"),
                $"Input background should be yellow. Actual colour: {bgColor}");
        }

        [Test]
        [Description("TC_605: Clicking Add with only Name or Name+From shows validation alert")]
        public void TC605_ClickAddWithPartialFields_ShouldShowValidationAlert()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickAddNew();

            // Name only
            _certificationPage.FillCertificationForm(cert.Name, "", "");
            _certificationPage.ClickAdd();
            Assert.That(_certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterCertFields),
                "Name only — validation alert expected");

            // Name + From (no Year)
            _certificationPage.FillCertificationForm(cert.Name, cert.From, "");
            _certificationPage.ClickAdd();
            Assert.That(_certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterCertFields),
                "Name + From — validation alert expected");
        }

        [Test]
        [Description("TC_606: Clicking Add with only Year selected shows validation alert")]
        public void TC606_ClickAddWithOnlyYear_ShouldShowValidationAlert()
        {
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(
                "", "", TestData.Certification.Valid.Year);
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.PleaseEnterCertFields));
        }

        [Test]
        [Description("TC_607: Add valid Certification with all fields shows success alert")]
        public void TC607_AddValidCertification_ShouldShowSuccessAlert()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert.Name, cert.From, cert.Year);
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(cert.Name)
                    .And.Contain(TestData.ExpectedMessages.CertificationAdded));
        }

        [Test]
        [Description("TC_608: Added Certification record persists after signing in again")]
        public void TC608_AddedCertification_ShouldPersistAfterReLogin()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert.Name, cert.From, cert.Year);
            _certificationPage.ClickAdd();

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickCertificationTab();

            Assert.That(
                _certificationPage.IsRecordVisible(cert.Name),
                Is.True,
                "Certification record should persist after re-login");
        }

        [Test]
        [Description("TC_609: Adding multiple different certifications all succeed")]
        public void TC609_AddMultipleCertifications_AllShouldSucceed()
        {
            var cert1 = TestData.Certification.Valid;
            var cert2 = TestData.Certification.ValidAlt;

            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert1.Name, cert1.From, cert1.Year);
            _certificationPage.ClickAdd();
            Assert.That(_certificationPage.GetAlertMessage(),
                Does.Contain(cert1.Name).And.Contain(TestData.ExpectedMessages.CertificationAdded),
                "First certification should be added successfully");

            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert2.Name, cert2.From, cert2.Year);
            _certificationPage.ClickAdd();
            Assert.That(_certificationPage.GetAlertMessage(),
                Does.Contain(cert2.Name).And.Contain(TestData.ExpectedMessages.CertificationAdded),
                "Second certification should be added successfully");
        }

        [Test]
        [Description("TC_610: Adding an exact duplicate Certification shows already-exists alert")]
        public void TC610_AddDuplicateCertification_ShouldShowAlreadyExistsAlert()
        {
            var cert = TestData.Certification.Valid;

            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert.Name, cert.From, cert.Year);
            _certificationPage.ClickAdd();


            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert.Name, cert.From, cert.Year);
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.CertificationAlreadyExists));
        }

        [Test]
        [Description("TC_611: Same cert name and from with a different year — verifies duplicate logic")]
        public void TC611_SameCertDifferentYear_AlertShouldAppear()
        {
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(
                TestData.Certification.Valid.Name,
                TestData.Certification.Valid.From,
                TestData.Certification.EditedYearAlt);
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Is.Not.Empty,
                "An alert should appear when adding a cert with different year");
        }

        [Test]
        [Description("TC_612: [KNOWN BUG] Invalid / special character input should be rejected but is accepted")]
        public void TC612_InvalidCertificationInput_KnownBug_CurrentlyAccepted()
        {
            foreach (var inv in TestData.Certification.Invalid)
            {
                _certificationPage.ClickAddNew();
                _certificationPage.FillCertificationForm(inv.Name, inv.From, inv.Year);
                _certificationPage.ClickAdd();

                var alert = _certificationPage.GetAlertMessage();
                // Known bug — system accepts invalid values
                Assert.Warn(
                    $"[BUG TC_612] Input name='{inv.Name}' — System response: '{alert}'");
            }
        }

        [Test]
        [Description("TC_613: Clicking Cancel discards changes and hides the form")]
        public void TC613_CancelAdd_ShouldDiscardChangesAndHideForm()
        {
            var inv = TestData.Certification.Invalid[0];
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(inv.Name, inv.From, inv.Year);
            _certificationPage.ClickCancel();

            Assert.That(
                _certificationPage.IsFormDisplayed(),
                Is.False,
                "Form should be hidden after Cancel");
        }

        [Test]
        [Description("TC_614: Add button changes colour to green after clicking with empty fields")]
        public void TC614_AddButton_ShouldTurnGreenWhenClickedWithEmptyFields()
        {
            _certificationPage.ClickAddNew();
            _certificationPage.ClickAdd();

            Assert.That(
                _certificationPage.IsAddButtonColourGreen(),
                Is.True,
                "Add button background should turn green when clicked with empty fields");
        }

        [Test]
        [Description("TC_701: Clicking the edit button shows the pre-populated edit form")]
        public void TC701_ClickEdit_ShouldShowEditForm()
        {
            _certificationPage.ClickEditOnRow(0);

            Assert.That(
                _certificationPage.IsFormDisplayed(),
                Is.True,
                "Edit form should be visible after clicking the edit icon");
        }

        [Test]
        [Description("TC_702: Editing an existing Certification record shows the updated alert")]
        public void TC702_EditCertification_ShouldShowUpdatedAlert()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.FillCertificationForm("", "", TestData.Certification.EditedYear);
            _certificationPage.ClickUpdate();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(cert.Name)
                    .And.Contain(TestData.ExpectedMessages.CertificationUpdated));
        }

        [Test]
        [Description("TC_703: Edited Certification is visible after signing in again")]
        public void TC703_EditedCertification_ShouldPersistAfterReLogin()
        {
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.FillCertificationForm("", "", TestData.Certification.EditedYear);
            _certificationPage.ClickUpdate();

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickCertificationTab();

            Assert.That(
                _certificationPage.IsRecordVisible(TestData.Certification.Valid.Name),
                Is.True,
                "Updated certification should still be visible after re-login");
        }

        [Test]
        [Description("TC_704: Clicking Cancel on the edit form discards changes")]
        public void TC704_CancelEdit_ShouldDiscardChanges()
        {
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.UpdateCertName(TestData.Certification.CancelName);
            _certificationPage.ClickCancel();

            Assert.Multiple(() =>
            {
                Assert.That(
                    _certificationPage.IsFormDisplayed(),
                    Is.False,
                    "Edit form should be dismissed after Cancel");

                Assert.That(
                    _certificationPage.IsRecordVisible(TestData.Certification.CancelName),
                    Is.False,
                    "Cancelled name should not appear in the records table");
            });
        }

        [Test]
        [Description("TC_705: Editing a record to match an existing one shows already-exists alert")]
        public void TC705_EditToDuplicate_ShouldShowAlreadyExistsAlert()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.FillCertificationForm(cert.Name, cert.From, "2022");
            _certificationPage.ClickUpdate();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(TestData.ExpectedMessages.CertificationAlreadyExists));
        }

        [Test]
        [Description("TC_706: Editing same cert with a different year shows updated alert")]
        public void TC706_EditWithDifferentYear_ShouldShowUpdatedAlert()
        {
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.FillCertificationForm(
                cert.Name, cert.From, TestData.Certification.EditedYearAlt);
            _certificationPage.ClickUpdate();

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(cert.Name)
                    .And.Contain(TestData.ExpectedMessages.CertificationUpdated));
        }

        [Test]
        [Description("TC_707: Update button turns green when clicked with Certificate Name field cleared")]
        public void TC707_UpdateButton_ShouldTurnGreenWhenCertFieldCleared()
        {
            _certificationPage.ClickEditOnRow(0);
            _certificationPage.UpdateCertName("");   
            _certificationPage.ClickUpdate();

            Assert.That(
                _certificationPage.IsAddButtonColourGreen(),
                Is.True,
                "Update button should turn green when a required field is empty");
        }


        [Test]
        [Description("TC_801: Deleting a Certification record shows the removed alert")]
        public void TC801_DeleteCertification_ShouldShowDeletedAlert()
        {
            // Ensure a record exists to delete
            var cert = TestData.Certification.Valid;
            _certificationPage.ClickAddNew();
            _certificationPage.FillCertificationForm(cert.Name, cert.From, cert.Year);
            _certificationPage.ClickAdd();

            _certificationPage.ClickDeleteOnRow(0);

            Assert.That(
                _certificationPage.GetAlertMessage(),
                Does.Contain(cert.Name)
                    .And.Contain(TestData.ExpectedMessages.CertificationDeleted));
        }

        [Test]
        [Description("TC_802: Deleted Certification record is not visible after browser refresh")]
        public void TC802_DeletedCertification_ShouldNotAppearAfterRefresh()
        {
            var certName = TestData.Certification.Valid.Name;
            _certificationPage.ClickDeleteOnRow(0);

            Driver.Navigate().Refresh();
            _profilePage.ClickCertificationTab();

            Assert.That(
                _certificationPage.IsRecordVisible(certName),
                Is.False,
                "Deleted record should not be visible after page refresh");
        }

        [Test]
        [Description("TC_803: Deleted Certification record is not visible after signing in again")]
        public void TC803_DeletedCertification_ShouldNotAppearAfterReLogin()
        {
            var certName = TestData.Certification.Valid.Name;
            _certificationPage.ClickDeleteOnRow(0);

            Driver.Navigate().GoToUrl(TestData.BaseUrl);
            _loginPage.Login(TestData.Credentials.Email, TestData.Credentials.Password);
            _profilePage.GoToProfile();
            _profilePage.ClickCertificationTab();

            Assert.That(
                _certificationPage.IsRecordVisible(certName),
                Is.False,
                "Deleted record should not be visible after re-login");
        }
    }
}
