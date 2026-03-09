using CsvHelper;
using System.Globalization;
using TestEtlProject.Models;

//string connectionString = "Server=LAPTOP-UVAUHJMP;Database=TestEtl;Trusted_Connection=True;TrustServerCertificate=True;";
string csvPath = "D:\\developing\\test\\TestEtlProject\\sample-cab-data.csv";

using var reader = new StreamReader(csvPath);
using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

var records = csv.GetRecords<TaxiTrip>();

foreach (var record in records)
{
    Console.WriteLine($"Пікап: {record.PickupDatetime}, Дистанція: {record.TripDistance}");
    break; 
}