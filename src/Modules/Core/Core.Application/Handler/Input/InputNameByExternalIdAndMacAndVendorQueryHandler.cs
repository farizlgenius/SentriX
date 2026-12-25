using Core.Application.Interfaces;
using Core.Contract.Queries.Input;
using SharedKernel.Constants;
using SharedKernel.Messaging;

namespace Core.Application.Handler.Input;

public sealed class InputNameByExternalIdAndMacAndVendorQueryHandler(
      IMonitorRepository monitor,
      IDoorRepository door) : IQueryHandler<InputNameByExternalIdAndMacAndVendorQuery, string>
{
      public async Task<string> HandleAsync(InputNameByExternalIdAndMacAndVendorQuery query, CancellationToken ct)
      {
            var mon = await monitor.GetNameByExternalIdAndMacAndVendorAsync(query.externalId,query.mac,query.vendor,ct);
            if(mon == MessageConstant.UNKNOWN)
                  mon = await door.GetBreakGlassNameByExternalIdAndMacAndVendorQuery(query.externalId,query.mac,query.vendor,ct);

            return mon;
      }
}