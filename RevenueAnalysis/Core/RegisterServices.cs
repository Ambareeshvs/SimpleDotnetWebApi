using Data.Core;
using Data.Interfaces;
using Data.Services;
using Microsoft.EntityFrameworkCore;
using RevenueAnalysis.Core.Interfaces;
using RevenueAnalysis.Core.Services;

namespace RevenueAnalysis.Core
{
    public static class RegisterServices
    {
        public static void ConfigureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddHttpClient();

            builder.Services.AddScoped<ICsvDataService, CsvDataService>();
            builder.Services.AddScoped<IUpdateDataService, UpdateDataService>();
        }
    }
}
