using Core.Application.Interfaces;
using Core.Contract.DTOs.Monitor;
using Core.Infrastructure.Persistences;
using Core.Infrastructure.Projections;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;

namespace Core.Infrastructure.Repositories;

public sealed class MonitorRepository(CoreDbContext context) : BaseRepository<Persistences.Entities.Monitor, Domain.Entities.Monitor, MonitorDto>(
  context,
  d => new Persistences.Entities.Monitor(d),
  (en, dom) =>
  {
        en.name = dom.Name;
        en.slot_no = dom.SlotNo;
        en.metadata = dom.Metadata;
        en.location_id = dom.LocationId;
        en.device_module_id = dom.DeviceModuleId;
        en.updated_at = DateTime.UtcNow;
  },
  InputProjections.ToDto,
  InputProjections.ToCommand
  ), IMonitorRepository
{
      public async Task<Pagination<MonitorDto>> GetPaginationAsync(PaginationParams param, CancellationToken ct = default)
      {
            return await base.GetPaginationAsync(
      param,
      param.locationGuid != new Guid("3a9c9947-d5ca-4bb2-b525-0499a340f1d6") ? x => x.location.guid == param.locationGuid : null,
      [x => x.name],
      ct
    );
      }

      public async Task<bool> IsAnyRelatedEntitiesAsync(Guid guid, CancellationToken ct = default)
      {
           return false;
      }

      public async Task<short> GetFreeExeternalIdByMacAsync(string mac, int max, IEnumerable<short>? exception = null, CancellationToken ct = default)
      {
            var inputIds = Context.Inputs
                  .AsNoTracking()
                  .Where(x => x.device_module.device.mac == mac)
                  .Select(x => x.external_id!.Value);

            var bgIds = Context.BreakGlasses
                  .AsNoTracking()
                  .Where(x => x.device_module.device.mac == mac)
                  .Select(x => x.external_id!.Value);

            var existingIds = await inputIds.Union(bgIds).ToListAsync(ct);

            var existIdsHash = existingIds.ToHashSet();

            if (exception != null)
            {
                  existIdsHash.UnionWith(exception);
            }

            for (short id = 1; id < max; id++)
            {
                  if (!existIdsHash.Contains(id))
                        return id;
            }

            throw new ExceedException(typeof(Persistences.Entities.Monitor).Name);
      }

      public async Task<string> GetNameByExternalIdAndMacAndVendorAsync(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
            var res = await Context.Inputs
                  .AsNoTracking()
                  .Where(x => x.external_id == externalId && x.device_module.device.mac == mac && x.device_module.device.vendor == vendor)
                  .Select(x => x.name)
                  .FirstOrDefaultAsync(ct) ?? "Unknown";

            return res;
      }

      public async Task<Guid> GuidByExternalIdAndMacAndVendorAsync(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
            var res = await Context.Inputs
                  .AsNoTracking()
                  .Where(x => x.external_id == externalId && x.device_module.device.mac == mac && x.device_module.device.vendor == vendor)
                  .Select(x => x.guid)
                  .FirstOrDefaultAsync(ct);

            return res;
      }

      public async Task<IEnumerable<OptionDto>> GetOptionByDeviceAsync(Guid guid, CancellationToken ct = default)
      {
            return await Context.Inputs
                  .AsNoTracking()
                  .Where(x => x.device_module.device.guid == guid)
                  .Select(x => new OptionDto(
                        x.name,
                        x.guid,
                        x.device_module.device.mac
                  ))
                  .ToArrayAsync(ct);
      }

      public async Task<IEnumerable<MonitorDto>> GetByDeviceAsync(Guid guid, CancellationToken ct = default)
      {
            return await Context.Inputs
                  .AsNoTracking()
                  .Where(x => x.device_module.device.guid == guid)
                  .Select(InputProjections.ToDto)
                  .ToArrayAsync(ct);
      }
}