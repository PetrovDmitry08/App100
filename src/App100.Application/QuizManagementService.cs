using App100.Application.Commands;
using App100.Application.Dtos;
using App100.Domain;
using System.Collections.Concurrent;

namespace App100.Application;

public class QuizManagementService : IQuizManagementService
{
    private readonly ConcurrentDictionary<Guid, Quiz> _store;

    public QuizManagementService(ConcurrentDictionary<Guid, Quiz> store) => _store = store;

    public Task<IReadOnlyList<QuizDto>> GetAllAsync(CancellationToken ct = default)
    {
        IReadOnlyList<QuizDto> result = _store.Values
            .Select(q => new QuizDto(q.Id, q.Title))
            .ToList();
        return Task.FromResult(result);
    }

    public Task<QuizDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(id, out var quiz))
            return Task.FromResult<QuizDto?>(null);

        return Task.FromResult<QuizDto?>(new QuizDto(quiz.Id, quiz.Title));
    }

    public Task<QuizDto> CreateAsync(string title, CancellationToken ct = default)
    {
        var quiz = new Quiz(Guid.NewGuid(), title);
        _store[quiz.Id] = quiz;
        return Task.FromResult(new QuizDto(quiz.Id, quiz.Title));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_store.TryRemove(id, out _));

    public Task<QuizDto?> UpdateAsync(UpdateQuizCommand command, CancellationToken ct = default)
    {
        if (!_store.TryGetValue(command.Id, out var existing))
            return Task.FromResult<QuizDto?>(null);

        // Quiz неизменяем (Id и Title только для чтения), поэтому создаём новый
        var updated = new Quiz(existing.Id, command.Title);
        _store[updated.Id] = updated;
        return Task.FromResult<QuizDto?>(new QuizDto(updated.Id, updated.Title));
    }
}