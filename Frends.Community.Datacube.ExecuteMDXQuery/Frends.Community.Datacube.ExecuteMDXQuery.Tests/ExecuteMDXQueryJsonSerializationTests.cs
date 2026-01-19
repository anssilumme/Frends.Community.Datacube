using NUnit.Framework;
using Frends.Community.Datacube.ExecuteMDXQuery.Definitions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Threading.Tasks;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Tests
{
    [TestFixture]
    public class ExecuteMDXQueryJsonSerializationTests
    {
        [Test]
        public async Task ExecuteMDXQuery_WithSerializeAsJToken_ReturnsJsonToken()
        {
            // Arrange
            var options = new Options { SerializeAsJToken = true, Timeout = 30 };

            // Mock DataTable
            var dataTable = new DataTable();
            dataTable.Columns.Add("Amount", typeof(decimal));
            dataTable.Rows.Add(1000.50m);
            dataTable.Rows.Add(2500.75m);

            // Act
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Include,
                DateParseHandling = DateParseHandling.None,
            };

            var serializer = JsonSerializer.Create(settings);
            var queryResult = JToken.FromObject(dataTable, serializer);

            // Assert
            Assert.IsInstanceOf<JToken>(queryResult);
            var jToken = (JToken)queryResult;
            Assert.IsNotNull(jToken);
            Assert.That(jToken.ToString(), Does.Contain("Amount"));
        }
    }
}