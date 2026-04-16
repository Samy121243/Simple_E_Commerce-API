using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
namespace Api_Course2.Extentions
{
    public static class CustomJwtAuthExtentions
    {
        public static void AddCustomJwtAuth(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JWT:Issuer"],

                    ValidateAudience = true,
                    ValidAudience = configuration["JWT:Audience"],

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"])
                    ),

                    ValidateLifetime = true
                };
            });
        }



        public static void AddSwaggerGenJwtAurh(this IServiceCollection services)
{
    services.AddSwaggerGen(op =>
    {
        op.SwaggerDoc("v1", new OpenApiInfo()
        {

            Version = "v1",
            Title = "v1",
            Description = "This Is Description",
            Contact = new OpenApiContact()
            {
                Name = "Samy",
                Email = "sa@gmail.com",
                Url = new Uri("https://Mydomain.com")  // دى شويه معلومات خاصيه بيك
            }

        });
        op.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter The JWT Key"
        });
        //op.AddSecurityRequirement(new OpenApiSecurityRequirement()
        //{
        //    {
        //        new OpenApiSecurityScheme()
        //        {
        //           Reference = new OpenApiReference()
        //           {
        //               Type = ReferenceType.SecurityScheme,
        //               Id = "Bearer"
        //           },
        //           Name = "Bearer",
        //           In = ParameterLocation.Header
        //        },
        //        new List<string>()
        //    }

        //});

    });
}
    }
}