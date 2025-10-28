using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
namespace PayliteNG
{
    public class Tests
    {
        protected IPlaywright pw;
        protected IBrowser browser;
        protected IPage page;

         [SetUp]
       // [Test]
        public async Task Setup()
        {
            pw = await Playwright.CreateAsync();
            browser = await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Channel = "chrome",
                Headless = false
            });

            var context = await browser.NewContextAsync();
            page = await context.NewPageAsync();


            await page.GotoAsync("https://dev.paylitehr.com/Identity/Account/Login");
            await page.WaitForTimeoutAsync(3000);
            await page.FillAsync("input[data-val-id='floatingInput']", "biswajit131@yopmail.com");
            await page.WaitForTimeoutAsync(3000);
            await page.FillAsync("input[data-val-id='floatingPassword']", "Pass@123");
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("button[type='submit']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);

            await page.WaitForURLAsync("https://dev.paylitehr.com/dashboard");
        }


        public async Task TearDown()
        {
            await browser.CloseAsync();
            pw.Dispose();
        }
    }
}