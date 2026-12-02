using CleanArchitecture.Application;
using CleanArchitecture.Infrastructure;
using CleanArchitecture.Web;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services
        .AddProblemDetails()
        .AddPresentation()
        .AddInfrastructure(builder.Configuration)
        .AddApplication();
}

var app = builder.Build();
{
    // First in the pipeline, so it handles exceptions from all middleware after it.
    // BadHttpRequestException (invalid JSON, unknown enum value) keeps its 400. Other exceptions are 500.
    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        StatusCodeSelector = exception => exception is BadHttpRequestException badRequest
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError,
    });

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.MapControllers();

    app.Run();
}

