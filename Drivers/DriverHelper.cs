using Microsoft.Playwright;
using Reqnroll.BoDi;

namespace AutomationTask.Drivers
{
    public class DriverHelper
    {
        public static IBrowser? _browser { get; private set; }
        public  IPage? _page { get; private set; }
        public static IPlaywright? _playwrightInstance { get; private set; }

        public IObjectContainer? objectContainer;
    }
}