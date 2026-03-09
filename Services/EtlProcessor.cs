using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestEtlProject.Models;

namespace TestEtlProject.Services
{
    public class EtlProcessor
    {
        private readonly DataTransformer _transformer;
        private readonly DatabaseService _dbService;

        public EtlProcessor(string connectionString)
        {
            _transformer = new DataTransformer();
            _dbService = new DatabaseService(connectionString);
        }

        public void Run(string inputPath, string duplicatesPath)
        {
            var validRecords = new List<TaxiTrip>();
            var duplicates = new List<TaxiTrip>();
            var seenKeys = new HashSet<(DateTime pickup, DateTime dropoff, int? passengers)>();

            Console.WriteLine("Reading and transforming data...");

            using (var reader = new StreamReader(inputPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                foreach (var record in csv.GetRecords<TaxiTrip>())
                {
                    _transformer.Transform(record);

                    var key = (record.PickupDatetime, record.DropoffDatetime, record.PassengerCount);

                    if (!seenKeys.Add(key))
                    {
                        duplicates.Add(record);
                    }
                    else
                    {
                        validRecords.Add(record);
                    }
                }
            }

            if (duplicates.Any())
            {
                Console.WriteLine($"Saving {duplicates.Count} duplicates to file...");
                using var writer = new StreamWriter(duplicatesPath);
                using var csvW = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csvW.WriteRecords(duplicates);
            }

            if (validRecords.Any())
            {
                Console.WriteLine($"Bulk inserting {validRecords.Count} records to SQL Server...");
                _dbService.BulkInsert(validRecords);
            }

            Console.WriteLine("ETL Process finished successfully!");
            Console.WriteLine($"Total processed: {validRecords.Count + duplicates.Count}");
            Console.WriteLine($"Valid: {validRecords.Count}, Duplicates: {duplicates.Count}");
        }
    }
}
