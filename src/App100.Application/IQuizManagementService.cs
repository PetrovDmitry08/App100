using App100.Application.Commands;
using App100.Application.Dtos;

namespace App100.Application;

public interface IQuizManagementService
{
    Task<IReadOnlyList<QuizDto>> GetAllAsync(CancellationToken ct = default);
    Task<QuizDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<QuizDto> CreateAsync(string title, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<QuizDto?> UpdateAsync(UpdateQuizCommand command, CancellationToken ct = default);
}