using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TestEtlProject.Models;
using TestEtlProject.Services;

//string connectionString = "Server=LAPTOP-UVAUHJMP;Database=TestEtl;Trusted_Connection=True;TrustServerCertificate=True;";
string csvPath = "D:\\developing\\test\\TestEtlProject\\sample-cab-data.csv";

Console.WriteLine("Розпочинаю обробку файлу...");

using var reader = new StreamReader(csvPath);
using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

var records = csv.GetRecords<TaxiTrip>();

var _transformer = new DataTransformer();

foreach (var record in records)
{
    _transformer.Transform(record);
    Console.WriteLine($"Pickup: {record.PickupDatetime}, " +
        $"PickupUtc: {record.PickupDatetimeUtc}, " +
        $"Distance: {record.TripDistance}, " + 
        $"Flag: {record.StoreAndFwdFlag}"
        ); 
    break; 
}