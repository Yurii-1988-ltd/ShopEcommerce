using Admin.API.Settings;


using Microsoft.AspNetCore.Authentication.JwtBearer;


namespace Admin.API.Extensions
{
    public static class RegisterApiExtensions
    {
        public static IServiceCollection AddAdminApi(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            services.Configure<CatalogApiSettings>(configuration.GetSection("CatalogApi"));
        


            //jwt settings
            var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.Authority = jwtSettings.Authority;
                options.Audience = jwtSettings.Audience;
                options.RequireHttpsMetadata = false; // Set to true in production
            });

            return services;
        }
    }
}
