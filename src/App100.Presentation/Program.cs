using App100.Application;
using App100.Application.Commands;
using App100.Application.Dtos;
using App100.Presentation.Contracts;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options =>
{
    /*options.IncludeExceptionDetails = (ctx, ex) =>
        ctx.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment();*/
});

builder.Services.AddSingleton<ConcurrentDictionary<Guid, App100.Domain.Quiz>>();
builder.Services.AddScoped<IQuizManagementService, QuizManagementService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

var quizGroup = app.MapGroup("/api/quizzes");

quizGroup.MapGet("/", async (IQuizManagementService svc) =>
    TypedResults.Ok(await svc.GetAllAsync()));

quizGroup.MapGet("/{id:guid}", async Task<Results<Ok<QuizDto>, NotFound>> (Guid id, IQuizManagementService svc) =>
{
    var quiz = await svc.GetByIdAsync(id);
    return quiz is null ? TypedResults.NotFound() : TypedResults.Ok(quiz);
});

quizGroup.MapPost("/", async (CreateQuizRequest request, IQuizManagementService svc) =>
{
    var quiz = await svc.CreateAsync(request.Title);
    return TypedResults.Created($"/api/quizzes/{quiz.Id}", quiz);
});

quizGroup.MapDelete("/{id:guid}", async Task<Results<NoContent, NotFound>> (Guid id, IQuizManagementService svc) =>
    await svc.DeleteAsync(id) ? TypedResults.NoContent() : TypedResults.NotFound());

quizGroup.MapPut("/{id:guid}", async Task<Results<Ok<QuizDto>, NotFound>> (
    Guid id, UpdateQuizRequest request, IQuizManagementService svc) =>
{
    var command = new UpdateQuizCommand(id, request.Title);
    var result = await svc.UpdateAsync(command);
    return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
});

app.MapGet("/health", () => TypedResults.Ok(new { status = "ok" }));

app.Run();