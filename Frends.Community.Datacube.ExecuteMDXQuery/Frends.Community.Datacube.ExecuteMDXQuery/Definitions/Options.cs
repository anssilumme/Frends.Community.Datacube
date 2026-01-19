using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Definitions
{
    /// <summary>
    /// Task options.
    /// </summary>
    public class Options
    {
        /// <summary>
        /// Request timeout in seconds
        /// </summary>
        [DefaultValue("30")]
        public int TimeoutInSeconds { get; set; } = 30;

        [DefaultValue("false")]
        public bool SerializeAsJtoken { get; set; } = false;
    }
}
