using AutomationTask.Config;
using AutomationTask.Pages;
using ExecuteAutomation.Reqnroll.Dynamics;
using Microsoft.Playwright;
using Reqnroll.BoDi;
using System;
using System.Threading.Tasks;

namespace AutomationTask.StepDefinitions
{
    [Binding]
    public class MeetingSchedulingStepDef
    {
         IPage? _page;
        GetDataFromJson? getDataFromJson;
        ServicePage? servicePage;
        BookMeetingPage? bookMeetingPage;
        EnterDetailsPage? enterDetailsPage;

        public MeetingSchedulingStepDef(IObjectContainer _container)
        {
            this.getDataFromJson = _container.Resolve<GetDataFromJson>();
            this.servicePage = _container.Resolve<ServicePage>();
            this.bookMeetingPage = _container.Resolve<BookMeetingPage>();
            this.enterDetailsPage = _container.Resolve<EnterDetailsPage>();
            this._page = _container.Resolve<IPage>();
        }

        [Given("I am on the TestDevLab Test Automation service page")]
        public void GivenIAmOnTheTestDevLabTestAutomationServicePage() => servicePage?.NavigateToPage();

        [When("I click the {string} button")]
        public async Task WhenIClickTheButton(string value) => await servicePage!.ClickBookButtonCta(value);

        [When("I switch to the meeting scheduler tab")]
        public async Task WhenISwitchToTheMeetingSchedulerTab() => await bookMeetingPage!.SwitchToBookingPageUrl();

        [When("I select an active date and time")]
        public async Task WhenISelectAnActiveDateAndTime() => await bookMeetingPage!.ClickActiveDateTimeAndNext();

        [When("I fill the scheduling form with valid details:")]
        public async Task WhenIFillTheSchedulingFormWithValidDetails(DataTable dataTable)
        {
            dynamic enterDetails = dataTable.CreateDynamicInstance();
            await enterDetailsPage!.EnterFormDetails(
                enterDetails.Name, enterDetails.Email, enterDetails.Company, enterDetails.TopicDescription);
        }

        [Then("I should see the meeting confirmation message")]
        public void ThenIShouldSeeTheMeetingConfirmationMessage()
        {
           
        }
    }
}