using Recall.Application.DTOs;

namespace Recall.Application.Interfaces;

public interface ICardService
{
    Task<IReadOnlyList<CardDto>?> GetByDeckAsync(int deckId, int userId, CancellationToken ct = default);
    Task<IReadOnlyList<CardDto>?> GetStudyCardsAsync(int deckId, int userId, CancellationToken ct = default);
    Task<CardDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    Task<CardDto?> CreateAsync(int deckId, CreateCardRequest request, int userId, CancellationToken ct = default);
    Task<CardDto?> UpdateAsync(int id, UpdateCardRequest request, int userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default);
}
