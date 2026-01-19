using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Definitions
{
    /// <summary>
    /// Input parameters.
    /// </summary>
    public class Input
    {
        /// <summary>
        /// MDX Query.
        /// </summary>
        [DisplayFormat(DataFormatString = "Expression")]
        [Required]
        [DefaultValue("\"SELECT [Measures].[Sales Amount] ON COLUMNS FROM [Adventure Works]\"")]
        public string MdxQuery { get; set; }
    }
}
