using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayliteNG
{
    internal class CoreHRTests: Tests
    {

        [Test]
        public async Task Test_EditCoreHR()
        {
            await page.Locator("//a[normalize-space()='Core HR']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//a[normalize-space()='Active Employees']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);


            await page.Locator("//button[@id='addNewJSClick']//span[@class='k-button-text']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//span[contains(@class,'telerik-blazor k-button-icon k-icon k-svg-icon k-svg-i-x')]//*[name()='svg']//*[name()='path' and contains(@d,'M416 141.3')]").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//body[1]/div[2]/main[1]/article[1]/div[1]/div[4]/div[1]/div[2]/div[2]/div[1]/div[1]/table[1]/tbody[1]/tr[2]/td[6]/span[1]/button[1]/span[1]/img[1]").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//button[@id='SaveFrom']//span[contains(@class,'k-button-text')]").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//span[contains(@class,'telerik-blazor k-button-icon k-icon k-svg-icon k-svg-i-x')]//*[name()='svg']//*[name()='path' and contains(@d,'M416 141.3')]").ClickAsync();
            await page.WaitForTimeoutAsync(3000);

            Console.WriteLine("✅ Core HR edit test executed");
        }

        }
}
