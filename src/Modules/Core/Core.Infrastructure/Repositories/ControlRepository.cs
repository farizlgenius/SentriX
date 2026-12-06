using Core.Application.Interfaces;
using Core.Contract.DTOs;
using Core.Contract.DTOs.Output;
using Core.Domain.Entities;
using Core.Infrastructure.Persistences;
using Core.Infrastructure.Projections;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;

namespace Core.Infrastructure.Repositories;

public sealed class ControlRepository(CoreDbContext context) : BaseRepository<Persistences.Entities.Control, Domain.Entities.Control, ControlDto>(
  context,
  d => new Persistences.Entities.Control(d),
  (en, dom) =>
  {
    en.name = dom.Name;
    en.slot_no = dom.SlotNo;
    en.metadata = dom.Metadata;
    en.location_id = dom.LocationId;
    en.device_module_id = dom.DeviceModuleId;
    en.updated_at = DateTime.UtcNow;
  },
  OutputProjections.ToDto,
  OutputProjections.ToCommand
  ), IControlRepository
{
      public async Task<IEnumerable<ControlDto>> GetByDeviceAsync(Guid guid, CancellationToken ct = default)
      {
            return await Context.Outputs
                  .AsNoTracking()
                  .Where(x => x.device_module.device.guid == guid)
                  .Select(OutputProjections.ToDto)
                  .ToArrayAsync(ct);
      }

      public async Task<short> GetFreeExeternalIdByMacAsync(string mac,int max, IEnumerable<short>? exception = null, CancellationToken ct = default)
      {
            var outputIds = Context.Outputs
                  .AsNoTracking()
                  .Where(x => x.device_module.device.mac == mac)
                  .Select(x => x.external_id!.Value);

            var buzzerIds = Context.Buzzers
                  .AsNoTracking()
                  .Where(x => x.device_module.device.mac == mac)
                  .Select(x => x.external_id!.Value);

            var existingIds = await outputIds.Union(buzzerIds).ToListAsync(ct);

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

            throw new ExceedException(typeof(Persistences.Entities.Control).Name);
      }

      public async Task<string> GetNameByExternalIdAndMacAndVendorAsync(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
            return await Context.Outputs
              .AsNoTracking()
              .Where(x => x.external_id == externalId && x.device_module.device.mac == mac && x.device_module.device.vendor == vendor)
              .Select(x => x.name)
              .FirstOrDefaultAsync(ct) ?? "Unknown";
      }

      public async Task<IEnumerable<OptionDto>> GetOptionByDeviceAsync(Guid guid, CancellationToken ct = default)
      {
           return await Context.Outputs
              .AsNoTracking()
              .Where(x => x.device_module.device.guid == guid)
              .Select(x => new OptionDto(
                x.name,
                x.guid,
                x.device_module.device.mac
              ))
              .ToArrayAsync(ct);
      }

      public async Task<Pagination<ControlDto>> GetPaginationAsync(PaginationParams param, CancellationToken ct = default)
    {
      return await base.GetPaginationAsync(
        param,
        param.locationGuid != new Guid("3a9c9947-d5ca-4bb2-b525-0499a340f1d6") ?  x => x.location.guid == param.locationGuid : null,
        [x => x.name],
        ct
      );
    }

  public async Task<bool> IsAnyRelatedEntitiesAsync(Guid guid, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }

      public async Task<Guid> OutputGuidByExternalIdAndMacAndVendorAsync(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
            return await Context.Outputs
              .AsNoTracking()
              .Where(x => x.external_id == externalId && x.device_module.device.mac == mac && x.device_module.device.vendor == vendor)
              .Select(x => x.guid)
              .FirstOrDefaultAsync(ct);
      }
}