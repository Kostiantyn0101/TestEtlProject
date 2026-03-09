using System.Data;
using Microsoft.Data.SqlClient;
using TestEtlProject.Models;

namespace TestEtlProject.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString) => _connectionString = connectionString;

        public void BulkInsert(List<TaxiTrip> trips)
        {
            var table = new DataTable();
            table.Columns.Add("tpep_pickup_datetime", typeof(DateTime));
            table.Columns.Add("tpep_dropoff_datetime", typeof(DateTime));
            table.Columns.Add("passenger_count", typeof(int));
            table.Columns.Add("trip_distance", typeof(decimal));
            table.Columns.Add("store_and_fwd_flag", typeof(string));
            table.Columns.Add("PULocationID", typeof(int));
            table.Columns.Add("DOLocationID", typeof(int));
            table.Columns.Add("fare_amount", typeof(decimal));
            table.Columns.Add("tip_amount", typeof(decimal));

            foreach (var t in trips)
            {
                table.Rows.Add(t.PickupDatetimeUtc, t.DropoffDatetimeUtc, t.PassengerCount ?? (object)DBNull.Value,
                               (decimal)t.TripDistance, t.StoreAndFwdFlag, t.PULocationId, t.DOLocationId,
                               t.FareAmount, t.TipAmount);
            }

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var bulkCopy = new SqlBulkCopy(connection);
            bulkCopy.DestinationTableName = "TaxiTrips";

            foreach (DataColumn col in table.Columns)
                bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

            bulkCopy.WriteToServer(table);
        }
    }
}