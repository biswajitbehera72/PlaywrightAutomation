using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayliteNG
{
    internal class AirTicketTests : Tests
    {

        public static IEnumerable<object[]> GetAirTicketData()
        {
            // Choose one:
            return TestDataReader.GetDataFromCsv("TestData/AirTicketData.csv");
           // return TestDataReader.GetDataFromExcel("TestData/AirTicketData.csv");
        }
        [Test,TestCaseSource(nameof(GetAirTicketData))]
        public async Task Test_AddAirTicket(string sector, string alias, string country)
        {
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//a[contains(text(),'Air Ticket')]").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//button[@id='addNewJSClick']//span[contains(@class,'k-button-text')]").ClickAsync();

            await page.WaitForTimeoutAsync(4000);
            await page.FillAsync("//input[@id='CTGSECT0_LANG_Description']", sector);
            await page.WaitForTimeoutAsync(3000);
            await page.FillAsync("//input[@id='CTGSECT0_LANG_Description_Alias']", alias);
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("#CTGSECT0_Country_selectId").ClickAsync();

            await page.Locator($"//li[normalize-space()='{country}']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            // await page.Locator("//span[@class='k-input-value-text'][normalize-space()='--Please Select--'='America']").ClickAsync();
            //await page.WaitForTimeoutAsync(3000);
            /// await page.FillAsync("//span[contains(@class,'k-input-value-text')][normalize-space()='--Please Select--']", "America");
            //await page.SelectOptionAsync(Selector, new SelectOptionValue { Value = "America" });
            //await page.WaitForTimeoutAsync(3000);
            await page.Locator("//button[@id='SaveFrom']//span[@class='k-button-text']").ClickAsync();
            await page.WaitForTimeoutAsync(4000);
            // var errorMessage = page.Locator("p:has-text('Record already exist')");
            var errorMessage = page.Locator("//p[normalize-space()='Record already exist!!']");
            if (await errorMessage.IsVisibleAsync())
            {
                Console.WriteLine("Record already exists. Handling error popup...");

                // Option 1: Close the popup by clicking X button
                await page.Locator("//button[contains(@title,'Close')]//span[contains(@class,'telerik-blazor k-button-icon k-icon k-svg-icon k-svg-i-x')]//*[name()='svg']").ClickAsync();


            }
            else
            {
                await page.Locator("//button[contains(@title,'Close')]//span[contains(@class,'telerik-blazor k-button-icon k-icon k-svg-icon k-svg-i-x')]//*[name()='svg']").ClickAsync();
            }

        }
    }
}