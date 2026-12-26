using Core.Application.Interfaces;
using Core.Contract.Queries.Output;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Messaging;

namespace Core.Application.Handler.Door;

public sealed class BreakGlassExternalIdByGuidQueryHandler(IDoorRepository repo) : IQueryHandler<BreakGlassExternalIdByGuidQuery, short>
{
      public async Task<short> HandleAsync(BreakGlassExternalIdByGuidQuery query, CancellationToken ct)
      {
            return await repo.GetBgExternalIdByGuidAsync(query.guid,ct) ?? throw new NotFoundException("Break Glass",query.guid.ToString());;
      }
}