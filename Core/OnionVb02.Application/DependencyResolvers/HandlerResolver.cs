using Microsoft.Extensions.DependencyInjection;
using MediatR;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Authors;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Books;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Categories;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Modify.Tags;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Authors;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Books;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Categories;
using OnionVb02.Application.CqrsAndMediatr.CQRS.Handlers.Read.Tags;

namespace OnionVb02.Application.DependencyResolvers
{
    public static class HandlerResolver
    {
        public static void AddHandlerService(this IServiceCollection services)
        {
            services.AddScoped<GetCategoryQueryHandler>();
            services.AddScoped<GetCategoryByIdQueryHandler>();
            services.AddScoped<CreateCategoryCommandHandler>();
            services.AddScoped<UpdateCategoryCommandHandler>();
            services.AddScoped<RemoveCategoryCommandHandler>();

            services.AddScoped<GetAuthorQueryHandler>();
            services.AddScoped<GetAuthorByIdQueryHandler>();
            services.AddScoped<CreateAuthorCommandHandler>();
            services.AddScoped<UpdateAuthorCommandHandler>();
            services.AddScoped<RemoveAuthorCommandHandler>();

            services.AddScoped<GetBookQueryHandler>();
            services.AddScoped<GetBookByIdQueryHandler>();
            services.AddScoped<CreateBookCommandHandler>();
            services.AddScoped<UpdateBookCommandHandler>();
            services.AddScoped<RemoveBookCommandHandler>();

            services.AddScoped<GetTagQueryHandler>();
            services.AddScoped<GetTagByIdQueryHandler>();
            services.AddScoped<CreateTagCommandHandler>();
            services.AddScoped<UpdateTagCommandHandler>();
            services.AddScoped<RemoveTagCommandHandler>();

            services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(GetCategoryQueryHandler).Assembly));
        }
    }
}
