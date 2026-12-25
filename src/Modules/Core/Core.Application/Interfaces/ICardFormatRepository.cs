using Core.Contract.DTOs.CardFormat;
using Core.Domain.Entities;

namespace Core.Application.Interfaces;

public interface ICardFormatRepository : IRepository<CardFormatDto,CardFormat>
{
      Task<IEnumerable<CardFormatDto>> GetAllAsync(CancellationToken ct = default);
      Task<bool> IsAnyAsync(CardFormat domain,CancellationToken ct = default);
}