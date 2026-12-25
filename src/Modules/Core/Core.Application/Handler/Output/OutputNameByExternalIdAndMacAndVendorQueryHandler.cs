using Core.Application.Interfaces;
using Core.Contract.Queries.Output;
using SharedKernel.Constants;
using SharedKernel.Messaging;

namespace Core.Application.Handler.Output;

public sealed class OutputNameByExternalIdAndMacAndVendorQueryHandler(IControlRepository control,IDoorRepository door) : IQueryHandler<OutputNameByExternalIdAndMacAndVendorQuery, string>
{
      public async Task<string> HandleAsync(OutputNameByExternalIdAndMacAndVendorQuery query, CancellationToken ct)
      {
           var mon = await control.GetNameByExternalIdAndMacAndVendorAsync(query.externalId,query.mac,query.vendor,ct);
            if(mon == MessageConstant.UNKNOWN)
                  mon = await door.GetBuzzerNameByExternalIdAndMacAndVendorQuery(query.externalId,query.mac,query.vendor,ct);

            return mon;
      }
}