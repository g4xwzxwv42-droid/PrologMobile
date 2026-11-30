
namespace PrologMobile
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            var apiKey = Environment.GetEnvironmentVariable("APIKey");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("The APIKey environment variable must be configured.");
            }

            builder.Services.AddHttpClient<PrologMobile.Services.IRecordsService, PrologMobile.Services.RecordsService>(client =>
            {
                var baseAddress = builder.Configuration["RecordsApi:BaseUrl"];
                if (!string.IsNullOrWhiteSpace(baseAddress))
                {
                    client.BaseAddress = new Uri(baseAddress, UriKind.Absolute);
                }

                client.DefaultRequestHeaders.Add("x-api-key", apiKey);
            });
            builder.Services.AddScoped<PrologMobile.Services.IRecordsProvider, PrologMobile.Services.RecordsProvider>();
            builder.Services.AddScoped<PrologMobile.Services.IInventoryAggregationService, PrologMobile.Services.InventoryAggregationService>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
