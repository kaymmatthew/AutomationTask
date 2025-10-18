using AutomationTask.BaseHooks;
using AutomationTask.Config;
using AutomationTask.Drivers;
using Microsoft.Playwright;
using Reqnroll.BoDi;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AutomationTask.Pages
{
    public class EnterDetailsPage(IPage page)
    {
        private IPage? _page = page;

        private const string NameLocator = "//input[@id='full_name_input']";
        //private const string NameLocator = "input[name='full_name']";

        private const string EmailLocator = "//input[@id='email_input']";
        //private const string EmailLocator = "input[name='email']";

        private const string CompanyLocator = "//input[@autocomplete='chrome-off']";
        //private const string CompanyLocator = "input[name='question_0']";

        private const string TopicDescriptionLocator = "//textarea[@type='textarea']";
        //private const string TopicDescriptionLocator = "textarea[name='question_1']";

        //    private const string ScheduleButtonSelector
        //= "//span[text()='Schedule Event']//parent::button";

        private const string ConfirmationMessageSelector = "text='You are scheduled'";

        ILocator NameInput => _page!.Locator(NameLocator);
        //ILocator NameInput => _page!.GetByRole(AriaRole.Textbox, new() { Name = "Name *" } );

         ILocator EmailInput => _page!.Locator(EmailLocator);
        //ILocator EmailInput => _page!.GetByRole(AriaRole.Textbox, new() { Name = "Email *" });

        ILocator CompanyInput => _page!.Locator(CompanyLocator);
        //ILocator CompanyInput => _page!.GetByRole(AriaRole.Textbox, new() { Name = "Company *" });

        ILocator TopicInput => _page!.Locator(TopicDescriptionLocator);
        //ILocator TopicInput => _page!.GetByRole(AriaRole.Textbox, new() { Name = "Topic description" });

        //ILocator ScheduleButton => _page!.Locator(ScheduleButtonSelector);

        ILocator ComfirmationMessage => _page!.Locator(ConfirmationMessageSelector);
        public async Task EnterFormDetails(string name, string email, string company, string topicDescription)
        { 
            var fName = NameInput;
            await fName.FillAsync(name);

            var uEmail = EmailInput;
            await uEmail.FillAsync(email);

            var uCompany = CompanyInput;
            await uCompany.FillAsync(company);

            var topicDescript = TopicInput;
            await topicDescript.FillAsync(topicDescription);
        }
    }
}