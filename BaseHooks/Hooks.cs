using Microsoft.Playwright;
using Reqnroll.BoDi;

namespace AutomationTask.BaseHooks
{
    [Binding]
    public class Hooks 
    {
         IObjectContainer _container;
        public IBrowser? _browser { get; private set; }
        public IPage? _page { get; private set; }
        public IPlaywright? _playwrightInstance { get; private set; }

        public Hooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario]
        public async Task InitializeAsync()
        {
            _playwrightInstance = await Playwright.CreateAsync();
            _browser = await _playwrightInstance.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions 
                { 
                    Headless = false,
                    SlowMo = 1000,
                    Channel = "chrome",
                });
            _page = await _browser.NewPageAsync(
                new BrowserNewPageOptions 
                { 
                    ViewportSize = new ViewportSize
                    {
                        Height = 1000,
                        Width = 1980,
                    }
                });
           _container.RegisterInstanceAs<IPage>(_page);
        }


        [AfterScenario]
        public async Task AfterScenario()
        {
           await _browser!.CloseAsync();
            await _page!.CloseAsync();
            _playwrightInstance?.Dispose();
        }
    }
}