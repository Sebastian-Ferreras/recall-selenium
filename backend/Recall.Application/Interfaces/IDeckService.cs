using Recall.Application.DTOs;

namespace Recall.Application.Interfaces;

public interface IDeckService
{
    Task<IReadOnlyList<DeckDto>> GetAllAsync(int userId, CancellationToken ct = default);
    Task<DeckDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
    Task<DeckDto> CreateAsync(CreateDeckRequest request, int userId, CancellationToken ct = default);
    Task<DeckDto?> UpdateAsync(int id, UpdateDeckRequest request, int userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default);
}
