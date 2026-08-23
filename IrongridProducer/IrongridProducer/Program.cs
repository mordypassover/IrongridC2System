using Confluent.Kafka;
using IrongridProducer.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace IrongridProducer;

public class Program
{
    public static void Main()
    {
        var configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

        var jsonString = File.ReadAllText("field_reports.json");

        var reports = JsonSerializer.Deserialize<FieldReport[]>(jsonString);

        var config = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"]
        };

        using (var producer = new ProducerBuilder<Null, string>(config).Build())
        {


            foreach (FieldReport report in reports)
            {
                var topic = report.AssetType.ToLower();

                var serializedReport = JsonSerializer.Serialize(report);


                producer.Produce(topic, new Message<Null, string> { Value = serializedReport });
            }
            producer.Flush(TimeSpan.FromSeconds(10));
        }
    }
}