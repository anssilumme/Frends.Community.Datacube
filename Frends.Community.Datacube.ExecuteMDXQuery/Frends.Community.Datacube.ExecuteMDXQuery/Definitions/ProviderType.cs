using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Frends.Community.Datacube.ExecuteMDXQuery.Definitions
{
    /// <summary>
    /// Supported datacube providers.
    /// </summary>
    public enum ProviderType
    {
        [Display(Name = "SQL Server Analysis Services")]
        SSAS
        // Future providers can be added here. E.g. Power BI, SAPBW, etc.
    }
}
