using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MercurioGeneratorTest.Models.Elumen
{
    [TestClass]
    public class TokenTest
    {
        [TestMethod]
        public void Token_Properties_SetCorrectly()
        {
            // Arrange
            var token = new Token.Token
            {
                data = new DataElumen.DataElumen
                {
                    token = "abc123",
                    id = "id_456"
                },
                metadata = new MetaData.MetaData
                {
                    context = new ContextElumen.ContextElumen
                    {
                        originSystem = "System1",
                        timestamp = "2024-12-10T12:00:00",
                        traceId = "trace_123"
                    }
                }
            };

            // Act & Assert
            Assert.AreEqual("abc123", token.data.token);
            Assert.AreEqual("id_456", token.data.id);
            Assert.AreEqual("System1", token.metadata.context.originSystem);
            Assert.AreEqual("2024-12-10T12:00:00", token.metadata.context.timestamp);
            Assert.AreEqual("trace_123", token.metadata.context.traceId);
        }

        [TestMethod]
        public void Token_Properties_DefaultInitialization()
        {
            // Arrange
            var token = new Token.Token();

            // Act & Assert
            Assert.IsNull(token.data);
            Assert.IsNull(token.metadata);
        }
    }
}
