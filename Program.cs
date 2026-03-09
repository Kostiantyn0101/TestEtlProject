using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using TestEtlProject.Models;
using TestEtlProject.Services;

string connectionString = "Server=LAPTOP-UVAUHJMP;Database=TestEtl;Trusted_Connection=True;TrustServerCertificate=True;";
string csvPath = "D:\\developing\\test\\TestEtlProject";
string readFile = "sample-cab-data.csv";
string writeFile = "duplicates.csv";

try
{
    var processor = new EtlProcessor(connectionString);
    processor.Run(Path.Combine(csvPath, readFile), Path.Combine(csvPath, writeFile));
}
catch (Exception ex)
{
    Console.WriteLine($"An error occurred: {ex.Message}");
}