using Core.Application.Interfaces;
using Core.Contract.DTOs.Area;
using Core.Contract.DTOs.Door;
using Core.Domain.Entities;
using Core.Infrastructure.Persistences;
using Core.Infrastructure.Projections;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Constants;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;

namespace Core.Infrastructure.Repositories;

public sealed class DoorRepository(CoreDbContext context) : BaseRepository<Persistences.Entities.Door, Domain.Entities.Door, DoorDto>(
  context,
  d => new Persistences.Entities.Door(d),
  (en, dom) =>
  {
    en.name = dom.Name;
    en.type = dom.Type;
    en.metadata = dom.Metadata;
    en.sensor = dom.Sensor == null ? null : new Persistences.Entities.Sensor(dom.Sensor);
    en.relay = dom.Relay == null ? null : new Persistences.Entities.Relay(dom.Relay);
    en.buzzer = dom.Buzzer == null ? null : new Persistences.Entities.Buzzer(dom.Buzzer);
    en.altr_external_id = dom.AltrExternalId;
    en.external_id = dom.ExternalId;

    // 1 : N Handler

    context.Readers.RemoveRange(en.readers);
    en.readers.Clear();

    foreach (var reader in dom.Readers)
    {
      en.readers.Add(
        new Persistences.Entities.Reader(reader)
      );
    }

    context.Rexes.RemoveRange(en.rexes);
    en.rexes.Clear();

    foreach (var rex in dom.Rexes)
    {
      en.rexes.Add(
        new Persistences.Entities.Rex(rex)
      );
    }
  },
  DoorProjections.ToDto,
  DoorProjections.ToCommand
), IDoorRepository
{

  public async Task<Guid> GetGuidByExternalIdAndMacAndVendorAsync(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
  {
    return await Context.Doors
     .AsNoTracking()
     .Where(x => x.external_id == externalId && x.device.mac == mac && x.device.vendor == vendor)
     .Select(x => x.guid)
     .FirstOrDefaultAsync(ct);
  }


  public async Task<bool> CheckRelationAsync(Guid guid, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }

  public async Task<string> GetNameByExternalIdAndMacAndVendorQuery(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
  {
    return await Context.Doors
     .AsNoTracking()
     .Where(x => x.external_id == externalId && x.device.mac == mac && x.device.vendor == vendor)
     .Select(x => x.name)
     .FirstOrDefaultAsync(ct) ?? MessageConstant.UNKNOWN;
  }

  public async Task<IEnumerable<DoorDto>> GetByMacAsync(string mac, CancellationToken ct = default)
  {
    return await Context.Doors
      .AsNoTracking()
      .Where(x => x.device.mac == mac)
      .Select(DoorProjections.ToDto).ToArrayAsync(ct);
  }

  public async Task<IEnumerable<(Guid guid, int id, string mac, string ip, Vendor vendor, short external_id)>> GetDetailsByGuidAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
  {
    var res = await Context.Doors
      .AsNoTracking()
      .Where(x => guids.Contains(x.guid))
      .Select(x => new
      {
        x.guid,
        x.id,
        x.device.mac,
        x.device.ip,
        x.device.vendor,
        x.device.external_id
      }).ToArrayAsync(cancellationToken: ct);

    return [.. res.Select(x => (x.guid, x.id, x.mac, x.ip, x.vendor, x.external_id ?? -1))];
  }

  public async Task<Dictionary<Guid, int>> GetDoorIdsMapGuidsAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
  {
    return await Context.Doors
      .AsNoTracking()
      .Where(x => guids.Contains(x.guid))
      .ToDictionaryAsync(x => x.guid, x => x.id, ct);
  }

  public async Task<IEnumerable<short>> GetExternalIdRangeByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    var result = await Context.Doors
        .AsNoTracking()
        .Where(x => x.guid == guid)
        .Select(x => new { x.external_id, x.altr_external_id })
        .FirstOrDefaultAsync(ct);

    return result is not null
            ? new[] { result.external_id!.Value, result.altr_external_id!.Value }
            : Array.Empty<short>(); // Replace string with your column's data type
  }

  public async Task<short> GetFreeExeternalIdByMacAsync(string mac, int max, IEnumerable<short>? exception = null, CancellationToken ct = default)
  {
    var existingIds = await Context.Doors
          .AsNoTracking()
          .Where(x => x.device.mac == mac)
          .Select(x => new
          {
            First = x.external_id,
            Second = x.altr_external_id
          })
          .ToArrayAsync(ct);

    short[] existingIdss = existingIds
        .SelectMany(x => new[] { x.First ?? 0, x.Second ?? 0 })
        .ToArray();

    var existIdsHash = existingIdss.ToHashSet();

    if (exception != null)
    {
      existIdsHash.UnionWith(exception);
    }

    for (short id = 1; id < max; id++)
    {
      if (!existIdsHash.Contains(id))
        return id;
    }

    throw new ExceedException(typeof(Persistences.Entities.Door).Name);
  }

  public async Task<IEnumerable<int>> GetIdsByGuidsAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
  {
    return await Context.Doors
     .AsNoTracking()
     .Where(x => guids.Contains(x.guid))
     .Select(x => x.id)
     .ToArrayAsync(cancellationToken: ct);
  }


  public async Task<Pagination<DoorDto>> GetPaginationAsync(PaginationParams param, CancellationToken ct = default)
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

  public async Task UpdateAreaAndAntipassbackAsync(DoorAreaDto dto, int toArea, int fromArea, CancellationToken ct = default)
  {
    // var en = await Context.Doors
    //   .Where(x => x.guid == dto.DoorGuid)
    //   .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(EntityType.DOOR.ToString(),dto.DoorGuid.ToString());

    // en.antipassback_in = dto.Antipassback;
    // en.antipassback_out = dto.AntipassbackOut;
    // en.to_area_id = toArea;
    // en.from_area_id = fromArea;

    // Context.Doors.Update(en);

    // await Context.SaveChangesAsync(ct);
    throw new NotImplementedException();
  }

  public async Task<IEnumerable<OptionDto>> GetOptionByDeviceAsync(Guid guid, CancellationToken ct = default)
  {
    return await Context.Doors
      .AsNoTracking()
      .Where(x => x.device.guid == guid)
      .Select(x => new OptionDto(
          x.name,
          x.guid,
          x.device.mac
      )).ToArrayAsync(ct);
  }

  public async Task AddAsync(Door domain, IEnumerable<Trigger> trigger, CancellationToken ct = default)
  {
    await Context.Doors.AddAsync(
      new Persistences.Entities.Door(domain, trigger), ct
    );

    await Context.SaveChangesAsync(ct);
  }

  public async Task<(short? BuzzerExternalId, short? BuzzerOnTriggerExternalId, short? BuzzerOnProcedureExternalId, short? BuzzerOffTriggerExternalId, short? BuzzerOffProcedureExternalId)> GetBuzzerByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    var res = await Context.Buzzers
      .AsNoTracking()
      .Where(x => x.guid == guid)
      .Select(x => new
      {
        x.external_id,
        x.buzzer_on_trigger_externalId,
        x.buzzer_on_procedure_externalId,
        x.buzzer_off_trigger_externalId,
        x.buzzer_off_procedure_externalId
      }).FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Buzzer detail not found");

    return (
      BuzzerExternalId: res.external_id,
      BuzzerOnTriggerExternalId: res.buzzer_on_trigger_externalId,
      BuzzerOnProcedureExternalId: res.buzzer_on_procedure_externalId,
      BuzzerOffTriggerExternalId: res.buzzer_off_trigger_externalId,
      BuzzerOffProcedureExternalId: res.buzzer_off_procedure_externalId
      );
  }

  public async Task<short?> GetBgExternalIdByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    var res = await Context.BreakGlasses
      .AsNoTracking()
      .Where(x => x.guid == guid)
      .Select(x => x.external_id)
      .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("BreakGlass", guid.ToString());

    return res;
  }

  public async Task<short?> GetBuzzerExternalIdByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    var res = await Context.Buzzers
      .AsNoTracking()
      .Where(x => x.guid == guid)
      .Select(x => x.external_id)
      .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Buzzer", guid.ToString());

    return res;
  }

  public override async Task UpdateAsync(Door dom, CancellationToken ct = default)
  {
    var hasOuterTx = Context.Database.CurrentTransaction is not null;
    await using var tx = hasOuterTx
        ? null
        : await Context.Database.BeginTransactionAsync(ct);

    try
    {
      var en = await Context.Doors
          .Include(x => x.sensor)
          .Include(x => x.relay)
          .Include(x => x.buzzer)
          .Include(x => x.readers)
          .Include(x => x.rexes)
          .FirstOrDefaultAsync(x => x.guid == dom.Guid, ct)
          ?? throw new NotFoundException(EntityType.DOOR.ToString(), dom.Guid.ToString());

      en.name = dom.Name;
      en.type = dom.Type;
      en.metadata = dom.Metadata;
      en.altr_external_id = dom.AltrExternalId;
      en.external_id = dom.ExternalId;

      SyncSensor(en, dom.Sensor);
      SyncRelay(en, dom.Relay);
      SyncBuzzer(en, dom.Buzzer);

      await Context.Readers.Where(r => r.door_id == en.id).ExecuteDeleteAsync(ct);
      await Context.Rexes.Where(r => r.door_id == en.id).ExecuteDeleteAsync(ct);

      foreach (var reader in dom.Readers ?? [])
      {
        en.readers.Add(new Persistences.Entities.Reader(reader));
      }

      foreach (var rex in dom.Rexes ?? [])
      {
        en.rexes.Add(new Persistences.Entities.Rex(rex));
      }

      await Context.SaveChangesAsync(ct);

      if (tx is not null)
      {
        await tx.CommitAsync(ct);
      }
    }
    catch
    {
      if (tx is not null)
      {
        await tx.RollbackAsync(ct);
      }
      throw;
    }
  }

  private void SyncSensor(Persistences.Entities.Door en, Sensor? domSensor)
{
    if (domSensor is null)
    {
        if (en.sensor is not null)
        {
            Context.Sensors.Remove(en.sensor);
            en.sensor = null;
        }
        return;
    }

    if (en.sensor is null)
    {
        en.sensor = new Persistences.Entities.Sensor(domSensor);
        return;
    }

    // Mutate tracked entity in-place -> generates a targeted SQL UPDATE
    //en.sensor.UpdateFrom(domSensor); // Map properties here (e.g., en.sensor.name = domSensor.Name;)
    en.sensor.slot_no = domSensor.SlotNo;
    en.sensor.metadata = domSensor.Metadata;
    en.sensor.device_module_id = domSensor.DeviceModuleId;
}

private void SyncRelay(Persistences.Entities.Door en, Relay? domRelay)
{
    if (domRelay is null)
    {
        if (en.relay is not null)
        {
            Context.Relays.Remove(en.relay);
            en.relay = null;
        }
        return;
    }

    if (en.relay is null)
    {
        en.relay = new Persistences.Entities.Relay(domRelay);
        return;
    }

    //en.relay.UpdateFrom(domRelay);
    en.relay.slot_no = domRelay.SlotNo;
    en.relay.metadata = domRelay.Metadata;
    en.relay.device_module_id = domRelay.DeviceModuleId;
}

  private void SyncBuzzer(Persistences.Entities.Door en, Buzzer? domBuzzer)
  {
    if (domBuzzer is null)
    {
      if (en.buzzer is not null)
      {
        Context.Buzzers.Remove(en.buzzer);
        en.buzzer = null;
      }
      return;
    }

    if (en.buzzer is null)
    {
      en.buzzer = new Persistences.Entities.Buzzer(domBuzzer);
      return;
    }

    //en.buzzer.UpdateFrom(domBuzzer);
    en.buzzer.name = domBuzzer.Name;
    en.buzzer.slot_no = domBuzzer.SlotNo;
    en.buzzer.metadata = domBuzzer.Metadata;
    en.buzzer.device_module_id = domBuzzer.DeviceModuleId;
    en.buzzer.timezone_id = domBuzzer.TimeZoneId;
    en.buzzer.buzzer_off_procedure_externalId = domBuzzer.BuzzerOffProcedureExternalId;
    en.buzzer.buzzer_off_trigger_externalId = domBuzzer.BuzzerOffTriggerExternalId;
    en.buzzer.buzzer_on_procedure_externalId = domBuzzer.BuzzerOnProcedureExternalId;
    en.buzzer.buzzer_on_trigger_externalId = domBuzzer.BuzzerOnTriggerExternalId;
  }

      public async Task<string> GetBreakGlassNameByExternalIdAndMacAndVendorQuery(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
          return await Context.BreakGlasses
            .AsNoTracking()
            .Where(x => x.external_id == externalId && x.door.device.mac == mac && x.door.device.vendor == vendor)
            .Select(x => x.name)
            .FirstOrDefaultAsync(ct) ?? MessageConstant.UNKNOWN;
      }

      public async Task<string> GetBuzzerNameByExternalIdAndMacAndVendorQuery(short externalId, string mac, Vendor vendor, CancellationToken ct = default)
      {
          return await Context.Buzzers
            .AsNoTracking()
            .Where(x => x.external_id == externalId && x.door.device.mac == mac && x.door.device.vendor == vendor)
            .Select(x => x.name)
            .FirstOrDefaultAsync(ct) ?? MessageConstant.UNKNOWN;
      }
}
