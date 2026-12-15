using Adapter.Contract.Interfaces;
using Core.Application.Interfaces;
using Core.Contract.DTOs.Door;
using Core.Contract.Interfaces;
using Core.Contract.Queries;
using Core.Domain.Entities;
using SharedKernel.Domain;
using SharedKernel.Enums;
using SharedKernel.Exceptions;
using SharedKernel.Messaging;

namespace Core.Application.Services;

public sealed class DoorService(
  IDoorRepository repo,
  IProcedureRepository proc,
  ITriggerRepository trig,
  IDeviceRepository device,
  IDeviceModuleRepository module,
  ITimeRepository time,
  IControlRepository output,
  IMonitorRepository input,
  IAdapterFactory adapter
  ) : BaseService<DoorDto,Domain.Entities.Door>(repo), IDoor
{
  public async Task<bool> ChangeDoorModeAsync(ChangeDoorModeDto dto, CancellationToken ct = default)
  {
    
    var dev = await repo.GetCommandDetailAsync(dto.Guid, ct);

    await adapter.GetAdapter(dev.Vendor).Door.ChangeDoorModeAsync(
      dev.DeviceMac,
      dev.DeviceIp,
      dev.DeviceExternalId,
      dev.ComponentExternalId ?? -1,
      dto.Mode,
      ct
    );

    return true;
  }

  public async Task<Guid> CreateAsync(CreateDoorDto dto, CancellationToken ct = default)
  {

    #region Gather external externalid and id
    // Device Module

    var allModuleGuids = dto.Readers.Select(x => x.DeviceModule.Guid ?? Guid.Empty)
      .Concat(dto.Rexes.Select(x => x.DeviceModule.Guid ?? Guid.Empty))
      .Concat(dto.Sensor == null ? [] : new List<Guid> { dto.Sensor.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Relay == null ? [] : new List<Guid> { dto.Relay.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Buzzer == null ? [] : new List<Guid> { dto.Buzzer.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Bg == null ? [] : new List<Guid> { dto.Bg.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.InteriorPushButton == null ? [] : new List<Guid> { dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.InteriorPushButtonOutput == null ? [] : new List<Guid> { dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty }).Distinct();

    var deviceModules = await module.GetIdAndExternalIdMapGuidByGuidRangeAsync(allModuleGuids, ct);

    // TimeZone

    var allTimeZoneGuids = dto.Rexes.Where(x => x.TimeZone != null).Select(x => x.TimeZone!.Guid ?? Guid.Empty)
      .Concat(dto.Buzzer == null ? [] : new List<Guid> { dto.Buzzer.TimeZone.Guid ?? Guid.Empty })
      .Concat(dto.Rexes.Select(x => x.TimeZone == null ? Guid.Empty : x.TimeZone.Guid ?? Guid.Empty))
      .Distinct();

    var timeZones = await time.GetIdAndExternalIdMapGuidByGuidRangeAsync(allTimeZoneGuids, ct);

      
    var dev = await device.GetCommandDetailAsync(dto.Device.Guid, ct);

    #endregion

    #region Validate duplicate name inside location

    if (await repo.IsAnyByNameAndLocationGuidAsync(dto.Name, dto.Location.Guid ?? Guid.Empty, ct))
      throw new DuplicateException(nameof(dto.Name), dto.Name);

    #endregion

    #region Get Free External Id 

    // Get Component ExternalId
    var doorExternalIds = new List<short>();

    var doorId1 = await repo.GetFreeExeternalIdByMacAsync(dev.DeviceMac, 100, [], ct);
    doorExternalIds.Add(doorId1);

    if (dto.Type == DoorType.Dual)
    {
      var doorId2 = await repo.GetFreeExeternalIdByMacAsync(dev.DeviceMac, 100, [doorId1], ct);
      doorExternalIds.Add(doorId2);
    }

    short? BuzzerExternalId = null;
    short? BuzzerOnTriggerExternalId = null;
    short? BuzzerOnProcedureExternalId = null;
    short? BuzzerOffTriggerExternalId = null;
    short? BuzzerOffProcedureExternalId = null;
    short? BgExternalId = null;

    if (dto.Buzzer != null)
    {
      BuzzerExternalId = await output.GetFreeExeternalIdByMacAsync(dev.DeviceMac, 100, [], ct);
      BuzzerOnProcedureExternalId = await proc.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[],ct);
      BuzzerOffProcedureExternalId = await proc.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[BuzzerOnProcedureExternalId ?? -1],ct);

      BuzzerOnTriggerExternalId = await trig.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[],ct);
      BuzzerOffTriggerExternalId = await trig.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[BuzzerOnTriggerExternalId ?? -1],ct);
    }

    if (dto.Bg != null)
    {
      BgExternalId = await input.GetFreeExeternalIdByMacAsync(dev.DeviceMac, 100, [], ct);
    }

    #endregion

    #region Construct the Domain Entity 
  
    var d = new Door(
      dto.Name,
      dto.Type,
      dev.DeviceId,
      dto.Metadata,
      [.. dto.Readers.Select((x,i) => new Reader(
        x.SlotNo,
        x.Mode,
        x.Metadata,
        x.ReaderDirection,
        x.DeviceModule.Guid == null || x.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for reader " + (i == 0 ? "IN" : "OUT")) : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].id
      ))],
      dto.Sensor == null ? null : new Sensor(
        dto.Sensor.SlotNo,
        dto.Sensor.Metadata,
        dto.Sensor.DeviceModule.Guid == null || dto.Sensor.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for sensor") : deviceModules[dto.Sensor.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.Relay == null ? null : new Relay(
          dto.Relay.SlotNo,
          dto.Relay.Metadata,
          dto.Relay.DeviceModule.Guid == null || dto.Relay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for relay") : deviceModules[dto.Relay.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.FollowerRelay == null ? null : new FollowerRelay(
          dto.FollowerRelay.SlotNo,
          string.Empty,
          dto.FollowerRelay.DeviceModule.Guid == null || dto.FollowerRelay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for follower relay") : deviceModules[dto.FollowerRelay.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.Buzzer == null ? null : new Buzzer(
          $"{dto.Name} (Buzzer)",
          dto.Buzzer.SlotNo,
          dto.Buzzer.Metadata,
          dto.Buzzer.DeviceModule.Guid == null || dto.Buzzer.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].id,
          dto.Buzzer.TimeZone.Guid == null || dto.Buzzer.TimeZone == null ? throw new BadRequestException($"Timezone GUID is required for buzzer") : timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].id,
          BuzzerOffProcedureExternalId,
          BuzzerOnProcedureExternalId,
          BuzzerOffTriggerExternalId,
          BuzzerOnTriggerExternalId,
          BuzzerExternalId
        ),
        [.. dto.Rexes.Select(x => new Rex(
        x.SlotNo,
        x.Metadata,
        x.DeviceModule.Guid == null || x.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for rex") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].id,
        x.TimeZone == null ? (short)1 : timeZones[x.TimeZone.Guid ?? Guid.Empty].id
      ))],
        dto.Bg == null ? null : new BreakGlass(
          $"{dto.Name} (Break Glass)",
          dto.Bg.SlotNo,
          dto.Bg.Metadata,
          dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for break glass") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].id,
          BgExternalId
        ),
        dto.ExtendFeatureType,
        dto.InteriorPushButton == null ? null : new InteriorPushButton(
          dto.InteriorPushButton.SlotNo,
          dto.InteriorPushButton.Metadata,
          dto.InteriorPushButton.DeviceModule.Guid == null || dto.InteriorPushButton.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button") : deviceModules[dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.InteriorPushButtonOutput == null ? null : new InteriorPushButtonOutput(
          dto.InteriorPushButtonOutput.SlotNo,
          dto.InteriorPushButtonOutput.Metadata,
          dto.InteriorPushButtonOutput.DeviceModule.Guid == null || dto.InteriorPushButtonOutput.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button output") : deviceModules[dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dev.LocationId ?? 1,
        doorExternalIds.Count > 0 ? doorExternalIds.ElementAt(0) : (short)-1,
        doorExternalIds.Count > 1 ? doorExternalIds.ElementAt(1) : (short)-1
    );

    #endregion

    #region Send command to vendor to create door

    // Send command to controller
    var readers = new List<(short SlotNo, ReaderMode ReaderMode, ReaderDirection ReaderDirection, string Metadata, short ExternalId)>();

    foreach (var x in dto.Readers)
    {

      readers.Add((
          (short)x.SlotNo,
          x.Mode,
          x.ReaderDirection,
          x.Metadata,
          x.DeviceModule == null || x.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for reader") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].externalId
      ));
    }

    var rexes = new List<(short SlotNo, string Metadata, short ExternalId, short TzExternalId)>();

    foreach (var x in dto.Rexes)
    {
      rexes.Add((
          (short)x.SlotNo,
          x.Metadata,
          x.DeviceModule == null || x.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for rex") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].externalId,
          x.TimeZone == null || x.TimeZone.Guid == null ? (short)1 : timeZones[x.TimeZone.Guid ?? Guid.Empty].externalId
      ));
    }
  
    // Door Command 

    await adapter.GetAdapter(dev.Vendor).Door.AddDoorsAsync(
      dev.DeviceMac,
      dev.DeviceIp,
      d.Type,
      dev.DeviceExternalId,
      doorExternalIds,
      d.Metadata,
      readers,
      d.Buzzer == null || dto.Buzzer == null ?
      null :
      (
        (short)d.Buzzer.SlotNo,
        d.Buzzer.Metadata,
        dto.Buzzer.DeviceModule.Guid == null || dto.Buzzer.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].externalId,
        BuzzerExternalId ?? -1
      ),
      rexes,
      d.BG == null || dto.Bg == null ?
      null :
      (
        (short)d.BG.SlotNo,
        d.BG.Metadata,
        dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for bg") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].externalId,
        BgExternalId ?? -1
      ),
      d.Sensor == null || dto.Sensor == null ?
      null :
      (
        (short)d.Sensor.SlotNo,
        d.Sensor.Metadata,
        dto.Sensor.DeviceModule.Guid == null || dto.Sensor.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for sensor") : deviceModules[dto.Sensor.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.Relay == null || dto.Relay == null ?
      null :
      (
        (short)d.Relay.SlotNo,
        d.Relay.Metadata,
        dto.Relay.DeviceModule.Guid == null || dto.Relay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for relay") : deviceModules[dto.Relay.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.FollowerRelay == null || dto.FollowerRelay == null ? 
      null : (
        d.FollowerRelay.SlotNo,
        d.FollowerRelay.Metadata,
        dto.FollowerRelay.DeviceModule.Guid == null || dto.FollowerRelay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for follower relay") : deviceModules[dto.FollowerRelay.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.InteriorPushButton == null || dto.InteriorPushButton == null ? 
      null : (
        d.InteriorPushButton.SlotNo,
        dto.InteriorPushButton.DeviceModule.Guid == null || dto.InteriorPushButton.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button") : deviceModules[dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty].externalId,
        d.InteriorPushButton.Metadata
      ),
      d.InteriorPushButtonOutput == null || dto.InteriorPushButtonOutput == null ? 
      null : (
        d.InteriorPushButtonOutput.SlotNo,
        dto.InteriorPushButtonOutput.DeviceModule.Guid == null || dto.InteriorPushButtonOutput.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button output") : deviceModules[dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty].externalId,
        d.InteriorPushButtonOutput.Metadata
      ),
      (short)d.ExtendFeatureType,
      -1,
      1,
      AntipassBackMode.NONE,
      AntipassBackMode.NONE,
      ct
    );


    // Break Glass Command
    if (d.BG != null)
    {
      await adapter.GetAdapter(dev.Vendor).Input.MonitorPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        dto.Bg == null || dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for bg") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].externalId,
        BgExternalId ?? -1,
        d.BG.SlotNo,
        d.BG.Metadata,
        ct
      );
    }

    // Buzzer Command 
    if (d.Buzzer != null && dev.Vendor == Vendor.aero)
    {
    

      await adapter.GetAdapter(dev.Vendor).Output.CreateControlPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        dto.Buzzer == null || dto.Buzzer.DeviceModule == null || dto.Buzzer.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].externalId,
        (short)d.Buzzer.SlotNo,
        d.Buzzer.ExternalId ?? -1,
        d.Buzzer.Metadata,
        ct
      );

      // Send Command for set buzzer 
      // Buzzer on 
      await adapter.GetAdapter(dev.Vendor).Procedure.AddProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        d.Buzzer.BuzzerOnProcedureExternalId ?? -1,
        [(
          ActionType.ControlPointCommand,
          "{\"command\":2,\"onTime\":1,\"offTime\":0,\"repeat\":0}",
          d.Buzzer.ExternalId,
          1
        )],
        ct
      );

      // Buzzer off
      await adapter.GetAdapter(dev.Vendor).Procedure.AddProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        d.Buzzer.BuzzerOnProcedureExternalId ?? -1,
        [(
          ActionType.ControlPointCommand,
          "{\"command\":1,\"onTime\":1,\"offTime\":0,\"repeat\":0}",
          d.Buzzer.ExternalId,
          1
        )],
        ct
      );


      // Buzzer On
  
      await adapter.GetAdapter(dev.Vendor).Trigger.AddTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOnTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        BuzzerOnProcedureExternalId ?? -1,
        11,
        d.ExternalId ?? -1,
        9,
        [4],
        timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].externalId,
        [],
        [5],
        ct
      );

      // Buzzer off

      await adapter.GetAdapter(dev.Vendor).Trigger.AddTriggerAsync(
         dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOffTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        BuzzerOffProcedureExternalId ?? -1,
        11,
        d.ExternalId ?? -1,
        9,
        [3],
        timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].externalId,
        [],
        [],
        ct
      );

    }

    #endregion

    #region Add to Database via repository

    await repo.AddAsync(d, ct);

    #endregion

    return d.Guid;
  }

   public async Task<Guid> UpdateAsync(UpdateDoorDto dto, CancellationToken ct = default)
  {
    #region Get Old door detail also check that guid is already have

    var old = await Repo.GetAsync(dto.Guid,ct);

    #endregion

    #region Gather external id and id

    var allModuleGuids = dto.Readers.Select(x => x.DeviceModule.Guid ?? Guid.Empty)
      .Concat(dto.Rexes.Select(x => x.DeviceModule.Guid ?? Guid.Empty))
      .Concat(dto.Sensor == null ? [] : new List<Guid> { dto.Sensor.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Relay == null ? [] : new List<Guid> { dto.Relay.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Buzzer == null ? [] : new List<Guid> { dto.Buzzer.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.Bg == null ? [] : new List<Guid> { dto.Bg.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.InteriorPushButton == null ? [] : new List<Guid> { dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty })
      .Concat(dto.InteriorPushButtonOutput == null ? [] : new List<Guid> { dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty }).Distinct();

    var deviceModules = await module.GetIdAndExternalIdMapGuidByGuidRangeAsync(allModuleGuids, ct);

    // TimeZone

    var allTimeZoneGuids = dto.Rexes.Where(x => x.TimeZone != null).Select(x => x.TimeZone!.Guid ?? Guid.Empty)
      .Concat(dto.Buzzer == null ? [] : new List<Guid> { dto.Buzzer.TimeZone.Guid ?? Guid.Empty })
      .Concat(dto.Rexes.Select(x => x.TimeZone == null ? Guid.Empty : x.TimeZone.Guid ?? Guid.Empty))
      .Distinct();

    var timeZones = await time.GetIdAndExternalIdMapGuidByGuidRangeAsync(allTimeZoneGuids, ct);


    var dev = await repo.GetCommandDetailAsync(dto.Guid,ct);

  #endregion

  #region  Check the diff and get externalid

  var doorExternalIds = new List<short>();
  short? BuzzerExternalId = null;
  short? BuzzerOnTriggerExternalId = null;
  short? BuzzerOnProcedureExternalId = null;
  short? BuzzerOffTriggerExternalId = null;
  short? BuzzerOffProcedureExternalId = null;
  short? BgExternalId = null;

  // In Case Old and New Same
  // 1. Reader - Send command with same external id
  // 2. Break Glass - Send command with same external id 
  // 3. Buzzer - Send command with same external
  if(dto.Type == old.Type)
    {
      doorExternalIds.Add(dev.ComponentExternalId ?? -1);
      doorExternalIds.Add(dev.AltrComponentExternalId ?? -1);
    }

  if(dto.Bg != null && old.Bg != null)
    {
      BgExternalId = await repo.GetBgExternalIdByGuidAsync(old.Bg.Guid ?? Guid.Empty,ct); 
    }

  if(dto.Buzzer != null && dto.Buzzer != null)
    {
      var buz = await repo.GetBuzzerByGuidAsync(dto.Buzzer.Guid ?? Guid.Empty,ct);
      BuzzerExternalId = buz.BuzzerExternalId;
      BuzzerOnTriggerExternalId = buz.BuzzerOnTriggerExternalId;
      BuzzerOffTriggerExternalId = buz.BuzzerOffTriggerExternalId;
      BuzzerOnProcedureExternalId = buz.BuzzerOnProcedureExternalId;
      BuzzerOffProcedureExternalId = buz.BuzzerOffProcedureExternalId;
    }

  

  // In Case Old dont and New Have
  // 1. Reader - Get new free external id 
  // 2. Break Glass - Get new free external id 
  // 3. Buzzer - Get new free external id

  if(dto.Type == DoorType.Dual && old.Type == DoorType.Single)
    {
      doorExternalIds.Add(dev.ComponentExternalId ?? -1);
      doorExternalIds.Add(await repo.GetFreeExeternalIdByMacAsync(dev.DeviceMac,100,[dev.ComponentExternalId ?? -1],ct));
    }

    if(dto.Bg != null && old.Bg == null)
    {
      BgExternalId = await input.GetFreeExeternalIdByMacAsync(dev.DeviceMac,100,[],ct);
    }

    if(dto.Buzzer != null && old.Buzzer == null)
    {
      BuzzerExternalId = await output.GetFreeExeternalIdByMacAsync(dev.DeviceMac, 100, [], ct);
      BuzzerOnProcedureExternalId = await proc.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[],ct);
      BuzzerOffProcedureExternalId = await proc.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[BuzzerOnProcedureExternalId ?? -1],ct);

      BuzzerOnTriggerExternalId = await trig.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[],ct);
      BuzzerOffTriggerExternalId = await trig.GetFreeExternalIdByDeviceMacAsync(dev.DeviceMac,100,[BuzzerOnTriggerExternalId ?? -1],ct);
    }


  // In Case Old have and new Not 
  // Reader/BreakGlass/Buzzer - Send command to delete with old external id

  if(old.Type == DoorType.Dual && dto.Type == DoorType.Single)
    {
      doorExternalIds.Add(dev.ComponentExternalId ?? -1);
      doorExternalIds.Add(-1);

      // Send command here to delete old value from controller 
      await adapter.GetAdapter(dev.Vendor).Door.DeleteDoorsAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        DoorType.Single,
        dev.DeviceExternalId,
        [dev.AltrComponentExternalId ?? -1],
        ct:ct
      );

    }

    


    if(old.Bg != null && dto.Bg == null)
    {
      var bgExternalId = await repo.GetBgExternalIdByGuidAsync(old.Bg.Guid ?? Guid.Empty,ct);
      // Send command here to delete old value from controller 
      await adapter.GetAdapter(dev.Vendor).Input.DeleteMonitorPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        bgExternalId ?? -1,
        old.Bg.SlotNo,
        old.Bg.Metadata,
        ct
      );
    }

    if(old.Buzzer != null && dto.Buzzer == null)
    {
      var buz = await repo.GetBuzzerByGuidAsync(old.Buzzer.Guid ?? Guid.Empty,ct);
      // Send command here to delete old value from controller 
      await adapter.GetAdapter(dev.Vendor).Output.DeleteControlPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        old.Buzzer.SlotNo,
        buz.BuzzerExternalId ?? -1,
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Trigger.DeleteTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        buz.BuzzerOnTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        buz.BuzzerOnProcedureExternalId ?? -1,
        11,
        9,
        [],
        0,
        [],
        [],
        ct
      );

       await adapter.GetAdapter(dev.Vendor).Trigger.DeleteTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        buz.BuzzerOffProcedureExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        buz.BuzzerOffProcedureExternalId ?? -1,
        11,
        9,
        [],
        0,
        [],
        [],
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Procedure.DeleteProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        buz.BuzzerOnProcedureExternalId ?? -1,
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Procedure.DeleteProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        buz.BuzzerOffProcedureExternalId ?? -1,
        ct
      );
    }


    #endregion

    #region Construct the Domain entity

    var d = new Door(
      dto.Guid,
      dto.Name,
      dto.Type,
      dev.DeviceId,
      dto.Metadata,
      [.. dto.Readers.Select((x,i) => new Reader(
        x.SlotNo,
        x.Mode,
        x.Metadata,
        x.ReaderDirection,
        x.DeviceModule.Guid == null || x.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for reader " + (i == 0 ? "IN" : "OUT")) : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].id
      ))],
      dto.Sensor == null ? null : new Sensor(
        dto.Sensor.SlotNo,
        dto.Sensor.Metadata,
        dto.Sensor.DeviceModule.Guid == null || dto.Sensor.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for sensor") : deviceModules[dto.Sensor.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.Relay == null ? null : new Relay(
          dto.Relay.SlotNo,
          dto.Relay.Metadata,
          dto.Relay.DeviceModule.Guid == null || dto.Relay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for relay") : deviceModules[dto.Relay.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.FollowerRelay == null ? null : new FollowerRelay(
          dto.FollowerRelay.SlotNo,
          string.Empty,
          dto.FollowerRelay.DeviceModule.Guid == null || dto.FollowerRelay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for follower relay") : deviceModules[dto.FollowerRelay.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.Buzzer == null ? null : new Buzzer(
          $"{dto.Name} (Buzzer)",
          dto.Buzzer.SlotNo,
          dto.Buzzer.Metadata,
          dto.Buzzer.DeviceModule.Guid == null || dto.Buzzer.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].id,
          timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].id,
          BuzzerOffProcedureExternalId,
          BuzzerOnProcedureExternalId,
          BuzzerOffTriggerExternalId,
          BuzzerOnTriggerExternalId,
          BuzzerExternalId
        ),
        [.. dto.Rexes.Select(x => new Rex(
        x.SlotNo,
        x.Metadata,
        x.DeviceModule.Guid == null || x.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for rex") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].id,
        x.TimeZone == null ? (short)1 : timeZones[x.TimeZone.Guid ?? Guid.Empty].id
      ))],
        dto.Bg == null ? null : new BreakGlass(
          $"{dto.Name} (Break Glass)",
          dto.Bg.SlotNo,
          dto.Bg.Metadata,
          dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for break glass") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].id,
          BgExternalId
        ),
        dto.ExtendFeatureType,
        dto.InteriorPushButton == null ? null : new InteriorPushButton(
          dto.InteriorPushButton.SlotNo,
          dto.InteriorPushButton.Metadata,
          dto.InteriorPushButton.DeviceModule.Guid == null || dto.InteriorPushButton.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button") : deviceModules[dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dto.InteriorPushButtonOutput == null ? null : new InteriorPushButtonOutput(
          dto.InteriorPushButtonOutput.SlotNo,
          dto.InteriorPushButtonOutput.Metadata,
          dto.InteriorPushButtonOutput.DeviceModule.Guid == null || dto.InteriorPushButtonOutput.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button output") : deviceModules[dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty].id
        ),
        dev.LocationId ?? 1,
        dev.ComponentExternalId ?? -1,
        dto.Type == DoorType.Single ? (short)-1 : dev.AltrComponentExternalId ?? -1
    );

    #endregion

    #region Send Command

    // Send command to controller
    var readers = new List<(short SlotNo, ReaderMode ReaderMode, ReaderDirection ReaderDirection, string Metadata, short ExternalId)>();

    foreach (var x in dto.Readers)
    {

      readers.Add((
          (short)x.SlotNo,
          x.Mode,
          x.ReaderDirection,
          x.Metadata,
          x.DeviceModule == null || x.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for reader") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].externalId
      ));
    }

    var rexes = new List<(short SlotNo, string Metadata, short ExternalId, short TzExternalId)>();

    foreach (var x in dto.Rexes)
    {
      rexes.Add((
          (short)x.SlotNo,
          x.Metadata,
          x.DeviceModule == null || x.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for rex") : deviceModules[x.DeviceModule.Guid ?? Guid.Empty].externalId,
          x.TimeZone == null || x.TimeZone.Guid == null ? (short)1 : timeZones[x.TimeZone.Guid ?? Guid.Empty].externalId
      ));
    }

  
    await adapter.GetAdapter(dev.Vendor).Door.AddDoorsAsync(
      dev.DeviceMac,
      dev.DeviceIp,
      d.Type,
      dev.DeviceExternalId,
      [d.ExternalId ?? -1,d.AltrExternalId ?? -1],
      d.Metadata,
      readers,
      d.Buzzer == null || dto.Buzzer == null ?
      null :
      (
        (short)d.Buzzer.SlotNo,
        d.Buzzer.Metadata,
        dto.Buzzer.DeviceModule.Guid == null || dto.Buzzer.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].externalId,
        BuzzerExternalId ?? -1
      ),
      rexes,
      d.BG == null || dto.Bg == null ?
      null :
      (
        (short)d.BG.SlotNo,
        d.BG.Metadata,
        dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for bg") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].externalId,
        BgExternalId ?? -1
      ),
      d.Sensor == null || dto.Sensor == null ?
      null :
      (
        (short)d.Sensor.SlotNo,
        d.Sensor.Metadata,
        dto.Sensor.DeviceModule.Guid == null || dto.Sensor.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for sensor") : deviceModules[dto.Sensor.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.Relay == null || dto.Relay == null ?
      null :
      (
        (short)d.Relay.SlotNo,
        d.Relay.Metadata,
        dto.Relay.DeviceModule.Guid == null || dto.Relay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for relay") : deviceModules[dto.Relay.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.FollowerRelay == null || dto.FollowerRelay == null ? 
      null : (
        d.FollowerRelay.SlotNo,
        d.FollowerRelay.Metadata,
        dto.FollowerRelay.DeviceModule.Guid == null || dto.FollowerRelay.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for follower relay") : deviceModules[dto.FollowerRelay.DeviceModule.Guid ?? Guid.Empty].externalId
      ),
      d.InteriorPushButton == null || dto.InteriorPushButton == null ? 
      null : (
        d.InteriorPushButton.SlotNo,
        dto.InteriorPushButton.DeviceModule.Guid == null || dto.InteriorPushButton.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button") : deviceModules[dto.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty].externalId,
        d.InteriorPushButton.Metadata
      ),
      d.InteriorPushButtonOutput == null || dto.InteriorPushButtonOutput == null ? 
      null : (
        d.InteriorPushButtonOutput.SlotNo,
        dto.InteriorPushButtonOutput.DeviceModule.Guid == null || dto.InteriorPushButtonOutput.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for interior push button output") : deviceModules[dto.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty].externalId,
        d.InteriorPushButtonOutput.Metadata
      ),
      (short)d.ExtendFeatureType,
      -1,
      1,
      AntipassBackMode.NONE,
      AntipassBackMode.NONE,
      ct
    );


    // Add Break 
    if (d.BG != null)
    {
      await adapter.GetAdapter(dev.Vendor).Input.MonitorPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        dto.Bg == null || dto.Bg.DeviceModule.Guid == null || dto.Bg.DeviceModule == null ? throw new BadRequestException($"Device module GUID is required for bg") : deviceModules[dto.Bg.DeviceModule.Guid ?? Guid.Empty].externalId,
        BgExternalId ?? -1,
        d.BG.SlotNo,
        d.BG.Metadata,
        ct
      );
    }

    // Add Buzzer
    if (d.Buzzer != null && dev.Vendor == Vendor.aero)
    {
    

      await adapter.GetAdapter(dev.Vendor).Output.CreateControlPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        dto.Buzzer == null || dto.Buzzer.DeviceModule == null || dto.Buzzer.DeviceModule.Guid == null ? throw new BadRequestException($"Device module GUID is required for buzzer") : deviceModules[dto.Buzzer.DeviceModule.Guid ?? Guid.Empty].externalId,
        (short)d.Buzzer.SlotNo,
        d.Buzzer.ExternalId ?? -1,
        d.Buzzer.Metadata,
        ct
      );

      // Send Command for set buzzer 
      // Buzzer on 
      await adapter.GetAdapter(dev.Vendor).Procedure.AddProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        d.Buzzer.BuzzerOnProcedureExternalId ?? -1,
        [(
          ActionType.ControlPointCommand,
          "{\"command\":2,\"onTime\":1,\"offTime\":0,\"repeat\":0}",
          d.Buzzer.ExternalId,
          1
        )],
        ct
      );

      // Buzzer off
      await adapter.GetAdapter(dev.Vendor).Procedure.AddProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        d.Buzzer.BuzzerOnProcedureExternalId ?? -1,
        [(
          ActionType.ControlPointCommand,
          "{\"command\":1,\"onTime\":1,\"offTime\":0,\"repeat\":0}",
          d.Buzzer.ExternalId,
          1
        )],
        ct
      );


      // Buzzer On
  
      await adapter.GetAdapter(dev.Vendor).Trigger.AddTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOnTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        BuzzerOnProcedureExternalId ?? -1,
        11,
        d.ExternalId ?? -1,
        9,
        [4],
        timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].externalId,
        [],
        [5],
        ct
      );

      // Buzzer off

      await adapter.GetAdapter(dev.Vendor).Trigger.AddTriggerAsync(
         dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOffTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        BuzzerOffProcedureExternalId ?? -1,
        11,
        d.ExternalId ?? -1,
        9,
        [3],
        timeZones[dto.Buzzer.TimeZone.Guid ?? Guid.Empty].externalId,
        [],
        [],
        ct
      );

    }

    #endregion

    #region Update database

    await repo.UpdateAsync(d, ct);

    #endregion

    return d.Guid;
  }

  public async Task<Guid> CreateTemplateAsync(CreateTemplateDto dto, CancellationToken ct = default)
  {
    throw new NotImplementedException();

  }



  public async Task<bool> DeleteByGuidAsync(Guid guid, CancellationToken ct = default)
  {
    var door = await repo.GetAsync(guid,ct);
    var dev = await repo.GetCommandDetailAsync(guid,ct);

    var allModuleGuids = door.Readers.Select(x => x.DeviceModule.Guid ?? Guid.Empty)
      .Concat(door.Rexes.Select(x => x.DeviceModule.Guid ?? Guid.Empty))
      .Concat(door.Sensor == null ? [] : new List<Guid> { door.Sensor.DeviceModule.Guid ?? Guid.Empty })
      .Concat(door.Relay == null ? [] : new List<Guid> { door.Relay.DeviceModule.Guid ?? Guid.Empty })
      .Concat(door.Buzzer == null ? [] : new List<Guid> { door.Buzzer.DeviceModule.Guid ?? Guid.Empty })
      .Concat(door.Bg == null ? [] : new List<Guid> { door.Bg.DeviceModule.Guid ?? Guid.Empty })
      .Concat(door.InteriorPushButton == null ? [] : new List<Guid> { door.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty })
      .Concat(door.InteriorPushButtonOutput == null ? [] : new List<Guid> { door.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty }).Distinct();

    var deviceModules = await module.GetIdAndExternalIdMapGuidByGuidRangeAsync(allModuleGuids, ct);

    // Check relation here 
    if (await repo.IsAnyRelatedEntitiesAsync(guid,ct))
      throw new FoundRelateException();


    //Send Command 
    await adapter.GetAdapter(dev.Vendor).Door.DeleteDoorsAsync(
      dev.DeviceMac,
      dev.DeviceIp,
      door.Type,
      dev.DeviceExternalId,
      [dev.ComponentExternalId ?? -1,dev.AltrComponentExternalId ?? -1],
      door.Buzzer == null ? (short)-1 : await output.GetExternalIdByGuidAsync(door.Buzzer.Guid!.Value,ct),
      door.Bg == null ? (short)-1 : await input.GetExternalIdByGuidAsync(door.Bg.Guid!.Value,ct),
      ct);


    // Delete Output

    if(door.Buzzer != null)
    {

      var (BuzzerExternalId, BuzzerOnTriggerExternalId, BuzzerOnProcedureExternalId, BuzzerOffTriggerExternalId, BuzzerOffProcedureExternalId) = await repo.GetBuzzerByGuidAsync(door.Buzzer.Guid!.Value,ct);

      await adapter.GetAdapter(dev.Vendor).Output.DeleteControlPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        (short)door.Buzzer.SlotNo,
        door.Buzzer == null || door.Buzzer.Guid == null ? throw new BadRequestException("Buzzer GUID is required for buzzer") : await output.GetExternalIdByGuidAsync(door.Buzzer.Guid ?? Guid.Empty,ct),
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Trigger.DeleteTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOffTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        -1,
        11,
        9,
        [],
        1,
        [],
        [],
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Trigger.DeleteTriggerAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOnTriggerExternalId ?? -1,
        TriggerCommand.EXE_ACTION_PREFIX_256,
        -1,
        11,
        9,
        [],
        1,
        [],
        [],
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Procedure.DeleteProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOffProcedureExternalId ?? -1,
        ct
      );

      await adapter.GetAdapter(dev.Vendor).Procedure.DeleteProcedureAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        BuzzerOnProcedureExternalId ?? -1,
        ct
      );



    }

    // Delete Input
    if(door.Bg != null)
    {
      

      await adapter.GetAdapter(dev.Vendor).Input.DeleteMonitorPointAsync(
        dev.DeviceMac,
        dev.DeviceIp,
        dev.DeviceExternalId,
        door.Bg == null || door.Bg.Guid == null ? throw new BadRequestException($"BG GUID is required for bg") : await input.GetExternalIdByGuidAsync(door.Bg.Guid ?? Guid.Empty, ct),
        door.Bg.SlotNo,
        door.Bg.Metadata,
        ct
      );

      

    }

    // Delete Door

    await repo.DeleteAsync(guid,ct);

    return true;

  }

  public async Task<IEnumerable<Guid>> DeleteListAsync(IEnumerable<Guid> guids, CancellationToken ct = default)
  {
    // Check if guids is empty 
    if (!guids.Any())
      throw new NotFoundException(EntityType.DOOR.ToString());

    foreach (var guid in guids)
    {
      // Check is any location with guid
      if (!await repo.IsAnyGuidAsync(guid, ct))
        throw new NotFoundException(EntityType.DOOR.ToString(), guid.ToString());

      // Check relate object here
      if (await repo.IsAnyRelatedEntitiesAsync(guid,ct))
        throw new FoundRelateException();
    }

    await repo.DeleteRangeAsync(guids,ct);

    return guids;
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

      public async Task<IEnumerable<OptionDto>> GetOptionByDeviceAsync(Guid guid, CancellationToken ct = default)
      {
          return await repo.GetOptionByDeviceAsync(guid,ct);
      }

      public async Task<IEnumerable<OptionDto>> GetOptionByLocationAsync(Guid guid, CancellationToken ct = default)
      {
            return await repo.GetOptionByLocationAsync(guid,ct);
      }

      public async Task<bool> GetStatusAsync(Guid guid, CancellationToken ct = default)
  {


    var dev = await repo.GetCommandDetailAsync(guid,ct);

    await adapter.GetAdapter(dev.Vendor).Door.StatusAsync(dev.DeviceMac, dev.DeviceIp, dev.DeviceExternalId, dev.ComponentExternalId ?? -1, ct);

    return true;
  }

  public async Task<bool> UnlockAsync(Guid guid, CancellationToken ct = default)
  {
    var dev = await repo.GetCommandDetailAsync(guid,ct);

    await adapter.GetAdapter(dev.Vendor).Door.UnlockAsync(
      dev.DeviceMac,
      dev.DeviceIp,
      dev.DeviceExternalId,
      dev.ComponentExternalId ?? -1,
      ct
    );

    return true;
  }

 

  public Task UploadAsync(CancellationToken ct = default)
  {
    throw new NotImplementedException();
  }
}