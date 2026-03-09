using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TestEtlProject.Models;
using TestEtlProject.Services;

string connectionString = "Server=LAPTOP-UVAUHJMP;Database=TestEtl;Trusted_Connection=True;TrustServerCertificate=True;";
string csvPath = "D:\\developing\\test\\TestEtlProject";
string readFile = "sample-cab-data.csv";
string writeFile = "duplicates.csv";

Console.WriteLine("Start processing data...");

var transformer = new DataTransformer();
var dbService = new DatabaseService(connectionString);
var seenKeys = new HashSet<(DateTime, DateTime, int?)>();
var validRecords = new List<TaxiTrip>();
var duplicates = new List<TaxiTrip>();

using var reader = new StreamReader(Path.Combine(csvPath, readFile));
using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
{
    foreach (var record in csv.GetRecords<TaxiTrip>())
    {
        transformer.Transform(record);
        var key = (record.PickupDatetime, record.DropoffDatetime, record.PassengerCount);

        if (!seenKeys.Add(key)) duplicates.Add(record);
        else validRecords.Add(record);
    }
}

if (duplicates.Any())
{
    using var writer = new StreamWriter(Path.Combine(csvPath, writeFile));
    using var csvW = new CsvWriter(writer, CultureInfo.InvariantCulture);
    csvW.WriteRecords(duplicates);
}

dbService.BulkInsert(validRecords);
Console.WriteLine($"Sucsess! Add: {validRecords.Count}, Dublicates: {duplicates.Count}");