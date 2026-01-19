using Frends.Community.Datacube.ExecuteMDXQuery.Definitions;
using Microsoft.AnalysisServices.AdomdClient;
using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


#pragma warning disable 1591

namespace Frends.Community.Datacube.ExecuteMDXQuery
{
    public static class ExecuteMDXQueries
    {
        /// <summary>
        /// Executes an MDX query against a datacube and returns the result as a DataTable or JToken.
        /// </summary>
        /// <param name="input">The MDX query to execute.</param>
        /// <param name="connectionInfo">Connection details for the datacube provider.</param>
        /// <param name="options">Query execution options including timeout and serialization format.</param>
        /// <param name="cancellationToken">Cancellation token for the operation.</param>
        /// <returns>A Result object containing the query results and success status. The Result object has the following properties:
        /// - IsSuccess: Indicates if the query was executed successfully.
        /// - Table: The DataTable containing the query results (null if serialized as JToken).
        /// - Json: The JToken containing the query results (null if not serialized as JToken).
        /// - Message: A message providing additional information about the query execution result.
        /// Example JSON representation:
        /// {
        ///   "IsSuccess": true,
        ///   "Table": null,
        ///   "Json": { ... },
        ///   "Message": "MDX query executed successfully."
        /// }</returns>
        public static Task<Result> ExecuteMDXQuery([PropertyTab] Input input, [PropertyTab] Connection connectionInfo, [PropertyTab] Options options, CancellationToken cancellationToken)
        {
            try
            {
                if (!Extensions.ProviderValidators.TryGetValue(connectionInfo.Provider, out var validator))
                {
                    return Task.FromResult(new Result
                    {
                        IsSuccess = false,
                        Table = null,
                        Json = null,
                        Message = $"Unsupported provider type: {connectionInfo.Provider}"
                    });
                }

                var validationError = validator(connectionInfo.ConnectionString);
                if (validationError != null)
                {
                    return Task.FromResult(new Result
                    {
                        IsSuccess = false,
                        Table = null,
                        Json = null,
                        Message = validationError
                    });
                }

                using (var connection = new AdomdConnection(connectionInfo.ConnectionString))
                {
                    connection.Open();

                    using (var command = new AdomdCommand(input.MdxQuery, connection))
                    {
                        command.CommandTimeout = options.TimeoutInSeconds;

                        var cellSet = command.ExecuteCellSet();

                        //Convert CellSet to DataTable.
                        var dataTable = Extensions.CellSetToDataTable(cellSet);

                        object queryResult;
                        if (options.SerializeAsJtoken)
                        {
                            var settings = new JsonSerializerSettings
                            {
                                NullValueHandling = NullValueHandling.Include,
                                DateParseHandling = DateParseHandling.None,
                            };

                            var serializer = JsonSerializer.Create(settings);
                       
                            return Task.FromResult(new Result
                            {
                                IsSuccess = true,
                                Table = null,
                                Json = (JToken)JToken.FromObject(dataTable, serializer),
                                Message = "MDX query executed successfully."
                            });
                        }
                        else
                        {
                            queryResult = dataTable;
                            return Task.FromResult(new Result
                            {
                                IsSuccess = true,
                                Table = dataTable,
                                Json = null,
                                Message = "MDX query executed successfully."
                            });
                        }

                    }
                }
            }
            catch (AdomdConnectionException ex)
            {
                return Task.FromResult(new Result
                {
                    IsSuccess = false,
                    Table = null,
                    Json = null,
                    Message = $"Failed to connect to the datacube: {ex.Message}"
                });
            }
            catch (AdomdErrorResponseException ex)
            {
                return Task.FromResult(new Result
                {
                    IsSuccess = false,
                    Table = null,
                    Json = null,
                    Message = $"MDX query execution failed: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new Result
                {
                    IsSuccess = false,
                    Table = null,
                    Json = null,
                    Message = $"An unexpected error occurred while executing the MDX query: {ex.Message}"
                });
            }
        }
    }
}
