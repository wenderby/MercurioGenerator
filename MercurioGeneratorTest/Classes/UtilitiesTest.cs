using Microsoft.VisualStudio.TestTools.UnitTesting;
using Classes.Utilities;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class UtilitiesTest
    {
        [TestMethod]
        public void SendMail()
        {
            string from = ""; 
            string to = ""; 
            string subject = ""; 
            string message = "";
            var result = Utilities.SendMail(from, to, subject, message);
            Assert.IsFalse(result);
        }
    }
}
