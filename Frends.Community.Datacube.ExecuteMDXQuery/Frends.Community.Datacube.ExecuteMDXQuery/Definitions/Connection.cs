using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Definitions
{
    /// <summary>
    /// Connection details.
    /// </summary>
    public class Connection
    {
        /// <summary>
        /// Datacube provider type.
        /// </summary>
        [DefaultValue(ProviderType.SSAS)]
        public ProviderType Provider { get; set; }

        /// <summary>
        /// Gets or sets the connection string used to establish a connection to the database.
        /// </summary>
        [PasswordPropertyText]
        [DisplayFormat(DataFormatString = "Text")]
        [DefaultValue("\"Provider=MSOLAP;Data Source=localhost;Initial Catalog=AdventureWorks;\"")]
        [Required]
        public string ConnectionString { get; set; }
    }
}
