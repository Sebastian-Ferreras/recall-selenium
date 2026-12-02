using Recall.Application.DTOs;
using Recall.Application.Interfaces;
using Recall.Application.Mappings;
using Recall.Domain.Entities;

namespace Recall.Application.Services;

public class CardService(ICardRepository cards, IDeckRepository decks) : ICardService
{
    public async Task<IReadOnlyList<CardDto>?> GetByDeckAsync(int deckId, int userId, CancellationToken ct = default)
    {
        if (!await decks.ExistsAsync(deckId, userId, ct))
        {
            return null;
        }

        var list = await cards.GetByDeckIdAsync(deckId, ct);
        return list.Select(c => c.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<CardDto>?> GetStudyCardsAsync(int deckId, int userId, CancellationToken ct = default)
    {
        var list = await GetByDeckAsync(deckId, userId, ct);
        if (list is null)
        {
            return null;
        }

        // se baraja en memoria y no con ORDER BY RANDOM() para no atar la consulta a SQLite
        var shuffled = list.ToArray();
        Random.Shared.Shuffle(shuffled);
        return shuffled;
    }

    public async Task<CardDto?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
    {
        var card = await cards.GetByIdAsync(id, userId, ct);
        return card?.ToDto();
    }

    public async Task<CardDto?> CreateAsync(int deckId, CreateCardRequest request, int userId, CancellationToken ct = default)
    {
        if (!await decks.ExistsAsync(deckId, userId, ct))
        {
            return null;
        }

        var card = new Card
        {
            DeckId = deckId,
            Question = request.Question.Trim(),
            Answer = request.Answer.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await cards.AddAsync(card, ct);
        return card.ToDto();
    }

    public async Task<CardDto?> UpdateAsync(int id, UpdateCardRequest request, int userId, CancellationToken ct = default)
    {
        var card = await cards.GetByIdAsync(id, userId, ct);
        if (card is null)
        {
            return null;
        }

        card.Question = request.Question.Trim();
        card.Answer = request.Answer.Trim();

        await cards.UpdateAsync(card, ct);
        return card.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default)
    {
        var card = await cards.GetByIdAsync(id, userId, ct);
        if (card is null)
        {
            return false;
        }

        await cards.DeleteAsync(card, ct);
        return true;
    }
}
