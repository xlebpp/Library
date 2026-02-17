using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Services.Services;
using Services.Services.Interfaces;

namespace Services
{
    public static class Extensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile(new MappingProfile());
            });
            services.AddScoped<ILoansService, LoansService>();
            services.AddScoped<IBooksService, BooksService>();
            services.AddScoped<IGenresService, GenresService>();    
            services.AddScoped<IAuthorsService, AuthorsService>();
            return services;
            
        }
    }
}
