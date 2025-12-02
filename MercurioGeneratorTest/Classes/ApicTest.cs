using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MercurioGenerator.Classes;
using Classes.Apic;

namespace MercurioGeneratorTest.Classes
{
    [TestClass]
    public class ApicTest
    {
        private static Apic _apic = new Apic();

        [TestMethod]
        public void GetToken_ReturnsToken()
        {
            var meta = new Meta();
            meta.token = String.Empty;

            var token = new TokenApic();
            token.jsonapi = new object();
            token.links = new object();
            token.meta = meta;

            var result = _apic.GetToken();
            Assert.IsNotNull(result);
        }

    }
}
