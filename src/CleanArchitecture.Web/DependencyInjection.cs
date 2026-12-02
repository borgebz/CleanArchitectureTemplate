using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace CleanArchitecture.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });

        services.AddControllers(UseOnlyJson)
            .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

        // Controllers use the options above. The OpenAPI document reads the schema from these options.
        services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));

        services.AddOpenApi();

        return services;
    }

    /// <summary>Keeps the OpenAPI contract, and so the generated client, to application/json only.</summary>
    private static void UseOnlyJson(MvcOptions options)
    {
        options.OutputFormatters.RemoveType<StringOutputFormatter>();
        options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>().Single().SupportedMediaTypes.Remove("text/json");

        MediaTypeCollection input = options.InputFormatters.OfType<SystemTextJsonInputFormatter>().Single().SupportedMediaTypes;
        input.Remove("text/json");
        input.Remove("application/*+json");
    }

    private static void ConfigureJson(JsonSerializerOptions options)
    {
        // Keeps numbers as plain integers in the OpenAPI contract and the generated client.
        options.NumberHandling = JsonNumberHandling.Strict;
        options.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    }
}