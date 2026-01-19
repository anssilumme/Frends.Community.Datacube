using Frends.Community.Datacube.ExecuteMDXQuery.Definitions;
using Microsoft.AnalysisServices.AdomdClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frends.Community.Datacube
{
    /// <summary>
    /// Contains extension and helper methods.
    /// </summary>
    internal class Extensions
    {
        /// <summary>
        /// Provides a mapping of provider types to validation functions for connection strings.
        /// </summary>
        /// <remarks>Each entry associates a <see cref="ProviderType"/> with a function that validates the
        /// format of a connection string for that provider. The validation function returns <see langword="null"/> if
        /// the connection string is valid, or an error message describing the issue if invalid. This dictionary can be
        /// extended to support additional providers by adding new entries.</remarks>
        public static readonly Dictionary<ProviderType, Func<string, string>> ProviderValidators = new Dictionary<ProviderType, Func<string, string>>
        {
            { 
                ProviderType.SSAS, (connectionString) =>
                {
                    if (!connectionString.Contains("Provider=MSOLAP") || !connectionString.Contains("Data Source"))
                    {
                        return "Connection string is invalid for SSAS. Expected format: 'Provider=MSOLAP;Data Source=<server>;Initial Catalog=<cube>;'.";
                    }
                    return null; //I.e. No error.
                }
            }

            //Add new providers here e.g. { ProviderType.SAPBW, (connectionString) => { ... } }
        };

        /// <summary>
        /// Converts the specified CellSet to a DataTable, mapping axes and cell values to table columns and rows.
        /// </summary>
        /// <remarks>The first axis of the CellSet is used to define the DataTable columns. If a second
        /// axis is present, its positions are mapped to rows. Cell values are assigned to the corresponding DataTable
        /// cells. If the CellSet contains only one axis, a single row is created.</remarks>
        /// <param name="cellSet">The CellSet to convert. Must contain at least one axis and one cell.</param>
        /// <returns>A DataTable representing the contents of the CellSet, with columns and rows corresponding to the axes and
        /// cell values.</returns>
        public static DataTable CellSetToDataTable(CellSet cellSet)
        {
            DataTable dataTable = new();

            var columnAxis = cellSet.Axes[0];

            foreach (var position in columnAxis.Positions)
            {
                var columnName = string.Join(" - ", position.Members.Cast<Member>().Select(m => m.Caption));
                dataTable.Columns.Add(columnName);
            }

            var rowAxis = cellSet.Axes.Count > 1 ? cellSet.Axes[1] : null;
            int rowIndex = 0;

            if(rowAxis != null)
            {
                foreach (var rowPosition in rowAxis.Positions)
                {
                    var row = dataTable.NewRow();
                    var rowName = string.Join(" - ", rowPosition.Members.Cast<Member>().Select(m => m.Caption));

                    if (dataTable.Columns.Count > 0)
                    {
                        row[0] = rowName;
                    }

                    for (int col = 0; col < columnAxis.Set.Tuples.Count; col++)
                    {
                        var cell = cellSet.Cells[col, rowIndex];
                        row[col] = cell.Value ?? DBNull.Value;
                    }

                    dataTable.Rows.Add(row);
                    rowIndex++;
                }
            }
            else
            {
                var row = dataTable.NewRow();
                row[0] = cellSet.Cells[0].Value ?? DBNull.Value;
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }
    }
}