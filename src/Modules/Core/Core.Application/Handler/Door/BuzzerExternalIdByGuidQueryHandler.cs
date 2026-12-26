using Core.Application.Interfaces;
using Core.Contract.Queries.Output;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Messaging;

namespace Core.Application.Handler.Door;

public sealed class BuzzerExternalIdByGuidQueryHandler(IDoorRepository repo) : IQueryHandler<BuzzerExternalIdByGuidQuery, short>
{
      public async Task<short> HandleAsync(BuzzerExternalIdByGuidQuery query, CancellationToken ct)
      {
            return await repo.GetBuzzerExternalIdByGuidAsync(query.guid,ct) ?? throw new NotFoundException("Buzzer",query.guid.ToString());;
      }
}