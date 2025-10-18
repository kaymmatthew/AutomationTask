using AutomationTask.BaseHooks;
using AutomationTask.Config;
using AutomationTask.Drivers;
using Microsoft.Playwright;
using Reqnroll.BoDi;

namespace AutomationTask.Pages
{
    public class ServicePage(IPage page)
    {
        private readonly IPage? _page = page;

        private const string BookButtonSelector = "//button[text()='Book a meeting']";

        private const string ScheduleEvent = "//button[@type='submit'][.='Schedule Event']";

        ILocator BookButtonLocator => _page!.Locator(BookButtonSelector);
        ILocator ScheduleEventLocator => _page!.Locator(ScheduleEvent);


        public async Task ClickBookButtonCta(string bMeeting)
        {
            await _page!.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            switch (bMeeting.ToLowerInvariant())
            {
                case "book a meeting":
                    var bookMeetingBtn = BookButtonLocator;
                    await _page.WaitForSelectorAsync(BookButtonSelector);
                    await bookMeetingBtn.ClickAsync();
                    break;

                case "schedule event":
                    var scheduleEventBtn = ScheduleEventLocator;
                    await scheduleEventBtn.ClickAsync();
                    break;

                default:
                    throw new ArgumentException($"Unknown meeting type: {bMeeting}");
            }
        }

        public async Task NavigateToPage() => await _page!.GotoAsync(GetDataFromJson.GetTestDevLabUrl);
    }
}