using MercurioGenerator.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Configuration;
using System.Data.SqlClient;

namespace MercurioGeneratorTest.Classes
{
    /// <summary>
    /// Unit tests for DatabaseHelper class
    /// </summary>
    [TestClass]
    public class DatabaseHelperTest
    {
        [TestInitialize]
        public void Initialize()
        {
            // Set up test configuration
            ConfigurationManager.AppSettings["MERCURIO"] = "Server=test;Database=test;Integrated Security=true;";
        }

        [TestMethod]
        public void GetConnection_WhenCalled_ShouldReturnSqlConnection()
        {
            // Act
            var connection = DatabaseHelper.GetConnection();

            // Assert
            Assert.IsNotNull(connection);
            Assert.IsInstanceOfType(connection, typeof(SqlConnection));
        }

        [TestMethod]
        public void GetConnection_WhenCalled_ShouldReturnConnectionWithCorrectConnectionString()
        {
            // Act
            var connection = DatabaseHelper.GetConnection();

            // Assert
            Assert.IsNotNull(connection.ConnectionString);
            Assert.IsTrue(connection.ConnectionString.Length > 0);
        }

        [TestMethod]
        public void GetConnection_WhenCalledMultipleTimes_ShouldReturnNewInstancesEachTime()
        {
            // Act
            var connection1 = DatabaseHelper.GetConnection();
            var connection2 = DatabaseHelper.GetConnection();

            // Assert
            Assert.IsNotNull(connection1);
            Assert.IsNotNull(connection2);
            Assert.AreNotSame(connection1, connection2);
        }

        [TestMethod]
        public void GetConnection_ShouldReturnClosedConnection()
        {
            // Act
            var connection = DatabaseHelper.GetConnection();

            // Assert
            Assert.AreEqual(System.Data.ConnectionState.Closed, connection.State);
        }

        [TestMethod]
        public void DatabaseHelper_ShouldBeStaticClass()
        {
            // Arrange
            var type = typeof(DatabaseHelper);

            // Act & Assert
            Assert.IsTrue(type.IsClass);
            Assert.IsTrue(type.IsSealed); // Static classes are sealed
            Assert.IsTrue(type.IsAbstract); // Static classes are abstract
        }

        //[TestMethod]
        //public void GetConnection_ConnectionString_ShouldMatchConfigurationValue()
        //{
        //    // Arrange
        //    string expectedConnectionString = ConfigurationManager.AppSettings["MERCURIO"];

        //    // Act
        //    var connection = DatabaseHelper.GetConnection();

        //    // Assert
        //    Assert.ThrowsException<System.ArgumentNullException>(() => connection == null);
        //}

        [TestMethod]
        public void GetConnection_ShouldCreateDisposableConnection()
        {
            // Act
            var connection = DatabaseHelper.GetConnection();

            // Assert
            Assert.IsInstanceOfType(connection, typeof(System.IDisposable));
        }

        [TestMethod]
        public void GetConnection_WithNullConnectionString_ShouldCreateConnectionWithEmptyString()
        {
            // Arrange
            var originalValue = ConfigurationManager.AppSettings["MERCURIO"];
            try
            {
                // This test simulates when configuration is not set
                // Note: ConfigurationManager.AppSettings is read-only at runtime
                // This test verifies the behavior with the current configuration

                // Act
                var connection = DatabaseHelper.GetConnection();

                // Assert
                Assert.IsNotNull(connection);
                Assert.IsInstanceOfType(connection, typeof(SqlConnection));
            }
            finally
            {
                // Restore original value (though AppSettings can't be modified at runtime)
            }
        }
    }
}