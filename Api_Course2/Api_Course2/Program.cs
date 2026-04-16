using Api_Course2.Data;
using Api_Course2.Data.Models;
using Api_Course2.Extentions;
using Api_Course2.Repositry;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api_Course2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Fix Logging Error
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            // DbContext
            builder.Services.AddDbContext<AppDnContext>(op =>
            {
                op.UseLazyLoadingProxies()
                  .UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });

            // Identity
            builder.Services.AddIdentity<AppUser, IdentityRole>()
                .AddEntityFrameworkStores<AppDnContext>();

            // Controllers
            builder.Services.AddControllers()
                .AddNewtonsoftJson();

            // Repository
            builder.Services.AddScoped<ICategortyRepo, CategoryRepo>();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGenJwtAurh();// دى مكان التانيه اللى هىDefult

            // JWT
            builder.Services.AddCustomJwtAuth(builder.Configuration);

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Policy1", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // Middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseCors("Policy1");

            // مهم جدا الترتيب ده
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}