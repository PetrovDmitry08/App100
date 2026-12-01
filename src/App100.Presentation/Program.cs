using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        // Аналог проверки IncludeExceptionDetails для Development
        if (builder.Environment.IsDevelopment())
        {
            var exceptionFeature = context.HttpContext.Features.Get<IExceptionHandlerFeature>();
            if (exceptionFeature?.Error is { } exception)
            {
                context.ProblemDetails.Detail = exception.Message;
                context.ProblemDetails.Extensions["stackTrace"] = exception.StackTrace;
                context.ProblemDetails.Extensions["exceptionType"] = exception.GetType().Name;
            }
        }
    };
});

builder.Services.AddSingleton<ConcurrentDictionary<Guid, Quiz>>();

var app = builder.Build();

app.UseStatusCodePages();
app.UseExceptionHandler();

var quizGroup = app.MapGroup("/api/quizzes");

quizGroup.MapGet("/", (ConcurrentDictionary<Guid, Quiz> store) =>
    TypedResults.Ok(store.Values.ToList()));

quizGroup.MapGet("/{id:guid}", Results<Ok<Quiz>, NotFound> (Guid id, ConcurrentDictionary<Guid, Quiz> store) =>
    store.TryGetValue(id, out var quiz)
        ? TypedResults.Ok(quiz)
        : TypedResults.NotFound());

quizGroup.MapPost("/", (CreateQuizRequest request, ConcurrentDictionary<Guid, Quiz> store) =>
{
    var quiz = new Quiz(Guid.NewGuid(), request.Title);
    store[quiz.Id] = quiz;
    return TypedResults.Created($"/api/quizzes/{quiz.Id}", quiz);
});

quizGroup.MapDelete("/{id:guid}", Results<NoContent, NotFound> (Guid id, ConcurrentDictionary<Guid, Quiz> store) =>
    store.TryRemove(id, out _)
        ? TypedResults.NoContent()
        : TypedResults.NotFound());

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" }));
app.Run();

public record Quiz(Guid Id, string Title);
public record CreateQuizRequest(string Title);