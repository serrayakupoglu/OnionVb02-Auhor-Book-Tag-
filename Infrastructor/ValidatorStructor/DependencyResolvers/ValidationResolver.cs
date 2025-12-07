using Microsoft.Extensions.DependencyInjection;
using OnionVb02.ValidatorStructor.Validators;

namespace OnionVb02.ValidatorStructor.DependencyResolvers
{
    public static class ValidationResolver
    {
        public static void AddValidationService(this IServiceCollection services)
        {
            services.AddScoped<CategoryValidator>();
            services.AddScoped<AuthorValidator>();
            services.AddScoped<BookValidator>();
            services.AddScoped<TagValidator>();
        }
    }
}
