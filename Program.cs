using Microsoft.EntityFrameworkCore;
using SDCoursesAPI.Data;

namespace SDCoursesAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Service Container

            builder.Services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling =
                    Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<SDDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration
                        .GetConnectionString("APIone"));
            });

            #endregion

            var app = builder.Build();

            #region HTTP Request Pipeline

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.MapControllers();

            #endregion

            app.Run();
        }
    }
}