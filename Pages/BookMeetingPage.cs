using Microsoft.Playwright;

namespace AutomationTask.Pages
{
    public class BookMeetingPage(IPage? page)
    {
        private IPage? _page = page;
  
        private const string selectActiveDate = "//button//parent::td[@aria-selected='false']";

        private const string TimeSlotSelector = "//button[@data-container='time-button']";

        private const string NextButtonSelector = "//button[contains(@aria-label, 'Next')]";

        ILocator ClickActiveDateSlector => _page!.Locator(selectActiveDate);

        ILocator SelectTimeSlot => _page!.Locator(TimeSlotSelector);

        ILocator ClickNextButton => _page!.Locator(NextButtonSelector);


        public async Task SwitchToBookingPageUrl()
        {
            await _page!.WaitForTimeoutAsync(1000);
            var pages = _page!.Context.Pages;
            _page = pages.Last();
            //_page = pages[pages.Count - 1];
        }

        public async Task ClickActiveDateTimeAndNext()
        {
            await _page!.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await ClickActiveDateSlector.Nth(1).ClickAsync();
            await SelectTimeSlot.Nth(5).ClickAsync();
            await ClickNextButton.ClickAsync();
        }
    }
}