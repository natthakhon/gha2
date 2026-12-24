using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace githubaction_one.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IConfiguration configuration) : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("GetData")]
        public async Task<string> GetData()
        {
            string? userId = configuration["DbCredentials:UserId"];
            string? password = configuration["DbCredentials:Password"];
            var csBuilder = new SqlConnectionStringBuilder(configuration.GetConnectionString("DefaultConnection"))
            {
                UserID = userId,
                Password = password
            };
            var connectionString = csBuilder.ConnectionString;
            var dataManager = new datamanager();
            return await dataManager.GetData(connectionString);
        }
        [HttpGet("test")]
        public string test()
        {
            return "test";
        }
    }
}
