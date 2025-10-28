using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayliteNG
{

    [Ignore("Login is used only as a base check, not for execution.")]
    internal class LoginTests: Tests

    {
        [Test]
        public void Test_Login()
        {
            Assert.That(page.Url, Does.Contain("dashboard"));
            Console.WriteLine("✅ Login successful, Dashboard opened");
        }
    }
}
