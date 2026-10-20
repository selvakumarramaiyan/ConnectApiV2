using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class ProductionUploadRepository(DapperContext dapperContext, ILogger<ProductionUploadRepository> logger)
        : IProductionUploadRepository
    {
        public async Task<int> BulkInsertAsync(List<ProductionUploadRowDto> rows, int clientId, 
            string createdBy, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(rows);

            if (rows.Count == 0)
                throw new ArgumentException("No production records supplied.", nameof(rows));

            logger.LogInformation("STEP:[1] | BulkInsertAsync | Preparing TVP. " +
                "ClientId: {ClientId}, Rows: {RowCount}", clientId, rows.Count);

            DataTable dataTable = CreateDataTable(rows);

            var parameters = new DynamicParameters();
            parameters.Add("@ClientId", clientId, DbType.Int32);
            parameters.Add("@CreatedBy", createdBy, DbType.String, size: 200);
            parameters.Add("@ProductionRows", dataTable.AsTableValuedParameter(StoredProcedureNames.ProductionUpload.UDT_ProductionUpload_Dig));

            logger.LogInformation("STEP:[2] | BulkInsertAsync | Executing SQL bulk stored procedure.");

            // Reuse your existing DapperContext.
            int insertedCount = await dapperContext
                .ExecuteStoredProcedureSingleAsync<int>(StoredProcedureNames.ProductionUpload.sp_BulkUploadProduction_Dig,
                    parameters, cancellationToken);

            if (insertedCount != rows.Count)
            {
                throw new DataException($"Bulk insert count mismatch. " +
                    $"Expected {rows.Count}, actual {insertedCount}.");
            }

            logger.LogInformation("STEP:[3] | BulkInsertAsync | SQL bulk insert completed. " +
                "InsertedCount: {InsertedCount}", insertedCount);

            return insertedCount;
        }

        private static DataTable CreateDataTable(List<ProductionUploadRowDto> rows)
        {
            var table = new DataTable();

            // MUST match SQL UDT column order exactly.
            table.Columns.Add("RowNumber", typeof(int));
            table.Columns.Add("Received_date", typeof(DateTime));
            table.Columns.Add("Processed_date", typeof(DateTime));
            table.Columns.Add("Process", typeof(string));
            table.Columns.Add("SubProcess", typeof(string));
            table.Columns.Add("EE_Name", typeof(string));
            table.Columns.Add("Client_Name_Email_Subject", typeof(string));
            table.Columns.Add("Count", typeof(int));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Start_Time", typeof(string));
            table.Columns.Add("End_Time", typeof(string));
            table.Columns.Add("Process_time", typeof(string));
            table.Columns.Add("Processed_By", typeof(string));
            table.Columns.Add("Process_Comments", typeof(string));
            table.Columns.Add("Activity_ID", typeof(string));
            table.Columns.Add("Process_Min", typeof(int));
            table.Columns.Add("Process_Min_Decimal", typeof(decimal));

            foreach (var row in rows)
            {
                table.Rows.Add(
                    row.RowNumber,
                    row.ReceivedDate,
                    row.ProcessedDate,
                    row.Process,
                    row.SubProcess,
                    DbValue(row.ClientName),
                    DbValue(row.EmailSubject),
                    row.Count,
                    DbValue(row.Status),
                    row.StartTime,
                    row.EndTime,
                    row.ProcessTime,
                    row.ProcessedBy,
                    DbValue(row.ProcessComments),
                    row.ActivityId,
                    row.ProcessMin,
                    row.ProcessMinDecimal);
            }

            return table;
        }

        private static object DbValue(string? value)
        {
            return value == null ? DBNull.Value : value;
        }
    }
}
