using Confluent.Kafka;
using IrongridConsumer.Data;
using IrongridConsumer.Models;
using IrongridConsumer.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace IrongridConsumer;

public class Program
{
    public async static Task Main()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();


        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(configuration["ConnectionStrings:db"], ServerVersion
        .AutoDetect(configuration["ConnectionStrings:db"])));

        services.AddScoped<RegisterToDbService>();


        var serviceProvider = services.BuildServiceProvider();

        using (var scope = serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (db.Database.EnsureCreated())
                Console.WriteLine("database doesnt exist");
        }
        var config = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            GroupId = configuration["Kafka:GruopId"],
            AutoOffsetReset = AutoOffsetReset.Earliest
        };
        var topics = new[] { configuration["Kafka:Topics:UAV"], configuration["Kafka:Topics:PerimeterSensor"] };

        using (var consumer = new ConsumerBuilder<Null, string>(config).Build())
        {
            consumer.Subscribe(topics);

            using (var scope = serviceProvider.CreateScope())
            {
                var RegistryService = scope.ServiceProvider.GetRequiredService<RegisterToDbService>();

                while (true)
                {
                    var incommingData = consumer.Consume();
                    if (incommingData == null || incommingData.Message.Value == null)
                    {
                        continue;
                    }
                    Console.WriteLine(incommingData.Message.Value);
                    var fieldReport = JsonSerializer.Deserialize<FieldReport>(incommingData.Message.Value);
                    
                    if (fieldReport == null)
                    {
                        continue;
                    }
                    Console.WriteLine(fieldReport.AssetType);
                    var success = await RegistryService.AddOrUpdateLiveStatusAsync(fieldReport);
                }
            }
        }
    }
}