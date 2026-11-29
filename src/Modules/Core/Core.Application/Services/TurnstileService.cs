using Core.Application.Interfaces;
using Core.Contract.DTOs.Turnstile;
using Core.Contract.Interfaces;
using Core.Contract.Queries;
using Core.Domain.Entities;
using SharedKernel.Constants;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Messaging;

namespace Core.Application.Services;

public sealed class TurnstileService(
  IMessageBus bus,
  ITurnstileRepository repo,
  IDeviceModuleRepository deviceModule
  ) : ITurnstile
{
  public async Task<Guid> CreateAsync(CreateTurnstileDto dto, CancellationToken ct = default)
  {
    var locationId = await bus.QueryAsync(new LocationIdByGuidQuery(dto.LocationGuid), ct);

    if (await repo.IsAnyByNameAndLocationGuidAsync(dto.Name, dto.LocationGuid,ct))
      throw new DuplicateException(nameof(dto.Name), dto.Name);

    //var readerDeviceModuleIdMap = await bus.QueryAsync(new DeviceModuleIdsMapGuidsByGuidsQuery(dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModuleGuid))));
    //var sensorDeviceModuleIdMap = await bus.QueryAsync(new DeviceModuleIdsMapGuidsByGuidsQuery(dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModuleGuid)));

    foreach (var guid in dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModule.Guid ?? Guid.Empty)))
    {
      if (!await repo.IsAnyGuidAsync(guid, ct))
        throw new NotFoundException(EntityType.DEVICE_MODULE.ToString(), guid.ToString());
    }

    var readerDeviceModuleIdMap = await deviceModule.GetDeviceModuleIdsMapGuidsByGuidsAsync(dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModule.Guid ?? Guid.Empty)), ct);

    foreach (var guid in dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModule.Guid ?? Guid.Empty))
    {
      if (!await repo.IsAnyGuidAsync(guid, ct))
        throw new NotFoundException(EntityType.DEVICE_MODULE.ToString(), guid.ToString());
    }

    var sensorDeviceModuleIdMap = await deviceModule.GetDeviceModuleIdsMapGuidsByGuidsAsync(dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModule.Guid ?? Guid.Empty), ct);


    var d = new Turnstile(
      dto.Name,
      dto.Lanes.Select(x => new Lane(
        x.LaneNo,
        x.Readers.Select(r => new Reader(
          r.SlotNo,
          r.Mode,
          r.Metadata,
          r.ReaderDirection,
          readerDeviceModuleIdMap[r.DeviceModule.Guid ?? Guid.Empty]
        )).ToList(),
        x.Sensor == null ? null : new Sensor(
          x.Sensor.SlotNo,
          x.Sensor.Metadata,
          sensorDeviceModuleIdMap[x.Sensor.DeviceModule.Guid ?? Guid.Empty]
          )
      )).ToList(),
      locationId
    );

    await repo.AddAsync(d, ct);

    return d.Guid;
  }

  public async Task<bool> DeleteByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    if (!await repo.IsAnyGuidAsync(guid, ct))
      throw new NotFoundException(EntityType.TURNSTILE.ToString(), guid.ToString());

    // Check Relation

    await repo.DeleteAsync(guid, ct);

    return true;
  }

  public async Task<IEnumerable<Guid>> DeleteListAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }

  public async Task<bool> DisabledAsync(Guid guid, CancellationToken ct = default)
  {
    // Check is any location with guid
    if (!await repo.IsAnyGuidAsync(guid, ct))
      throw new NotFoundException(EntityType.DOOR.ToString(), guid.ToString());

    return await repo.DisableAsync(guid, ct);
  }

  public async Task<bool> EnabledAsync(Guid guid, CancellationToken ct = default)
  {
    // Check is any location with guid
    if (!await repo.IsAnyGuidAsync(guid, ct))
      throw new NotFoundException(EntityType.DOOR.ToString(), guid.ToString());

    return await repo.EnableAsync(guid, ct);
  }

  public async Task<TurnstileDto> GetByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    return await repo.GetAsync(guid, ct);
  }

  public async Task<IEnumerable<TurnstileDto>> GetByLocationAsync(Guid guid, CancellationToken ct = default)
  {
    return await repo.GetByLocationAsync(guid, ct);
  }

  public async Task<Pagination<TurnstileDto>> GetPaginationAsync(PaginationParams param, CancellationToken ct = default)
  {
    return await repo.GetPaginationAsync(param, ct);
  }

  public async Task<Guid> UpdateAsync(UpdateTurnstileDto dto, CancellationToken ct = default)
  {
    // Check is any location with guid
    if (!await repo.IsAnyGuidAsync(dto.Guid, ct))
      throw new NotFoundException(EntityType.TURNSTILE.ToString(), dto.Guid.ToString());

    var locationId = await bus.QueryAsync(new LocationIdByGuidQuery(dto.LocationGuid));

    if (await repo.IsAnyByNameAndLocationGuidAsync(dto.Name, dto.LocationGuid,ct))
      throw new DuplicateException(nameof(dto.Name), dto.Name);

    //var readerDeviceModuleIdMap = await bus.QueryAsync(new DeviceModuleIdsMapGuidsByGuidsQuery(dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModuleGuid))));
    //var sensorDeviceModuleIdMap = await bus.QueryAsync(new DeviceModuleIdsMapGuidsByGuidsQuery(dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModuleGuid)));

    foreach (var guid in dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModule.Guid ?? Guid.Empty)))
    {
      if (!await repo.IsAnyGuidAsync(guid, ct))
        throw new NotFoundException(EntityType.DEVICE_MODULE.ToString(), guid.ToString());
    }

    var readerDeviceModuleIdMap = await deviceModule.GetDeviceModuleIdsMapGuidsByGuidsAsync(dto.Lanes.SelectMany(x => x.Readers.Select(r => r.DeviceModule.Guid ?? Guid.Empty)), ct);

    foreach (var guid in dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModule.Guid ?? Guid.Empty))
    {
      if (!await repo.IsAnyGuidAsync(guid, ct))
        throw new NotFoundException(EntityType.DEVICE_MODULE.ToString(), guid.ToString());
    }

    var sensorDeviceModuleIdMap = await deviceModule.GetDeviceModuleIdsMapGuidsByGuidsAsync(dto.Lanes.Where(x => x.Sensor != null).Select(x => x.Sensor.DeviceModule.Guid ?? Guid.Empty), ct);

    var d = new Turnstile(
      dto.Guid,
      dto.Name,
      dto.Lanes.Select(x => new Lane(
        x.Guid,
        x.LaneNo,
        x.Readers.Select(r => new Reader(
          r.SlotNo,
          r.Mode,
          r.Metadata,
          r.ReaderDirection,
          readerDeviceModuleIdMap[r.DeviceModule.Guid ?? Guid.Empty]
        )).ToList(),
        x.Sensor == null ? null : new Sensor(
          x.Sensor.SlotNo,
          x.Sensor.Metadata,
          sensorDeviceModuleIdMap[x.Sensor.DeviceModule.Guid ?? Guid.Empty]
          )
      )).ToList(),
      locationId
    );

    await repo.UpdateAsync(d, ct);

    return d.Guid;

  }

      public Task UploadAsync(CancellationToken ct = default)
      {
            throw new NotImplementedException();
      }
}