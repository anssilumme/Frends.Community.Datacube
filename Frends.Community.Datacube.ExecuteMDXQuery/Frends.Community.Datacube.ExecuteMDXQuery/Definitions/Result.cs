using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Definitions
{
    public class Result
    {
        /// <summary>
        /// Successfully executed the MDX query.
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// DataTable result of MDX query.
        /// </summary>
        public DataTable Table { get; set; }

        /// <summary>
        /// JToken result of MDX query.
        /// </summary>
        public JToken Json { get; set; }

        /// <summary>
        /// Message providing additional information about the query execution result.
        /// </summary>
        public string Message { get; set; }
    }
}
