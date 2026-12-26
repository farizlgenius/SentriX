using System.Text.Json;
using Adapter.Contract.Interfaces;
using Aero.Application.Enums;
using Aero.Application.Helpers;
using Aero.Application.Interfaces;
using Aero.Application.Metadata;
using Aero.Application.Metadata.Area;
using Aero.Application.Metadata.Device;
using Aero.Application.Metadata.Door;
using Core.Contract.Commands.Device;
using Core.Contract.Commands.Events;
using Core.Contract.Interfaces;
using Core.Contract.Queries;
using Core.Contract.Queries.Area;
using Core.Contract.Queries.CardFormat;
using Core.Contract.Queries.Device;
using Core.Contract.Queries.DeviceModule;
using Core.Contract.Queries.Door;
using Core.Contract.Queries.Group;
using Core.Contract.Queries.Input;
using Core.Contract.Queries.MonitorGroup;
using Core.Contract.Queries.Output;
using Core.Contract.Queries.Time;
using Setting.Contract.Interfaces;
using Setting.Contract.Queries;
using SharedKernel.Enums;
using SharedKernel.Helpers;
using SharedKernel.Messaging;

namespace Aero.Application.Services;

public sealed class DeviceService(
      IDeviceRepository repo,
      IOutputRepository output,
      IInputRepository input,
      IMonitorGroupRepository mpgg,
      IAreaRepository areaa,
      IGroupRepository group,
      IDoorRepository door,
      ITimeRepository time,
      ICardFormatRepository cfmtt,
      IDeviceModuleRepository module,
      IMessageBus bus
      ) : IDeviceAdapter
{


      public async Task GetConfigurationAsync(string mac, string ip, CancellationToken ct = default)
      {
            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);

            var res = repo.ScpStructureStatusRead(
                  mac,
                  (short)externalId,
                  [
                        (short)SCPStructure.SCPSID_TRAN,
                        (short)SCPStructure.SCPSID_TZ,
                        (short)SCPStructure.SCPSID_HOL,
                        (short)SCPStructure.SCPSID_MSP1,
                        (short)SCPStructure.SCPSID_SIO,
                        (short)SCPStructure.SCPSID_MP,
                        (short)SCPStructure.SCPSID_CP,
                        (short)SCPStructure.SCPSID_ACR,
                        (short)SCPStructure.SCPSID_ALVL,
                        (short)SCPStructure.SCPSID_TRIG,
                        (short)SCPStructure.SCPSID_PROC,
                        (short)SCPStructure.SCPSID_MPG,
                        (short)SCPStructure.SCPSID_AREA,
                        (short)SCPStructure.SCPSID_EAL,
                        (short)SCPStructure.SCPSID_CRDB,
                        (short)SCPStructure.SCPSID_FLASH,
                        (short)SCPStructure.SCPSID_BSQN,
                        (short)SCPStructure.SCPSID_SAVE_STAT,
                        (short)SCPStructure.SCPSID_MAB1_FREE,
                        (short)SCPStructure.SCPSID_MAB2_FREE,
                        (short)SCPStructure.SCPSID_ARQ_BUFFER,
                        (short)SCPStructure.SCPSID_PART_FREE_CNT,
                        (short)SCPStructure.SCPSID_LOGIN_STANDARD,
                        (short)SCPStructure.SCPSID_FILE_SYSTEM,
                  ]
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }

      public async Task<Status> GetStatusAsync(string mac, string ip, CancellationToken ct = default)
      {
            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);

            return repo.GetStatus((short)externalId);
      }

      public async Task GetTransactionStatusAsync(string mac, string ip, CancellationToken ct = default)
      {
            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);
            var res = repo.GetTransactionStatus(mac, (short)externalId);

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }

      public async Task InititalDeviceAsync(string mac, string Ip = "", CancellationToken ct = default)
      {
            // var scpDevice = await setting.GetAeroDriverSettingAsync();

            var scpDevice = await bus.QueryAsync(new AeroDriverSettingQuery());

            // var externalId = await mapping.GetExternalIdByMacAndEntityAsync(mac,EntityType.Device);

            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);


            var res = repo.AccessDatabaseSpecification(
             mac,
            (short)externalId,
            scpDevice.nCards,
            (short)scpDevice.nAlvlPerCard,
            (short)UtilitiesHelper.CalculatePinDigitValue(
                  scpDevice.PinDuressMode,
                  scpDevice.DuressConstDigit,
                  scpDevice.CardIdSize,
                  scpDevice.PinDigit
                  ),
            (short)scpDevice.IssueCodeBit,
            (short)(scpDevice.AreaBaseApb ? 1 : 0),
            2,
            2,
            1,
            0,
            0,
            (short)(scpDevice.UsedLimit ? 1 : 0),
             (short)(scpDevice.TimeBaseApb ? 1 : 0),
             (short)scpDevice.nAcr,
            0,
             (short)scpDevice.HostResponseTimeout,
            0,
             (short)scpDevice.EscortTimeout,
             (short)scpDevice.MultiCardTimeout
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);

            res = repo.ElevatorAccessLevelSpecification(
                  mac,
                  (short)externalId,
                  (short)scpDevice.MaxElAlvl,
                  (short)scpDevice.MaxFloorPerAcr
                  );

            await bus.SendAsync(new AdapterEventCommand(res),ct);

            res = repo.TimeSet(
              mac,
              (short)externalId);

            await bus.SendAsync(new AdapterEventCommand(res),ct);



            res = repo.DriverConfiguration(
                  mac,
                  (short)externalId,
                  0,
                  3,
                  -1,
                  0,
                  0,
                  0
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);

            res = module.SioPanelConfiguration(
                  mac,
                  (short)externalId,
                  0,
                 AeroModuleModelHelper.nInputByModel(DeviceModuleModel.x1100),
                 AeroModuleModelHelper.nOutputByModel(DeviceModuleModel.x1100),
                 AeroModuleModelHelper.nReaderByModel(DeviceModuleModel.x1100),
                 AeroModuleModelHelper.ModelNumber(DeviceModuleModel.x1100),
                 1,
                 0,
                 0,
                 3,
                 0,
                 -1,
                 -1,
                 -1
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);

            // Transaction index 
            res = repo.SetTransactionLogIndex(
                  mac,
                  (short)externalId,
                  true
                  );

            await bus.SendAsync(new AdapterEventCommand(res),ct);

            // Call memory allocate to check

            res = repo.ScpStructureStatusRead(
                  mac,
                  (short)externalId,
                  [
                        (short)SCPStructure.SCPSID_TRAN,
                        (short)SCPStructure.SCPSID_TZ,
                        (short)SCPStructure.SCPSID_HOL,
                        (short)SCPStructure.SCPSID_MSP1,
                        (short)SCPStructure.SCPSID_SIO,
                        (short)SCPStructure.SCPSID_MP,
                        (short)SCPStructure.SCPSID_CP,
                        (short)SCPStructure.SCPSID_ACR,
                        (short)SCPStructure.SCPSID_ALVL,
                        (short)SCPStructure.SCPSID_TRIG,
                        (short)SCPStructure.SCPSID_PROC,
                        (short)SCPStructure.SCPSID_MPG,
                        (short)SCPStructure.SCPSID_AREA,
                        (short)SCPStructure.SCPSID_EAL,
                        (short)SCPStructure.SCPSID_CRDB,
                        (short)SCPStructure.SCPSID_FLASH,
                        (short)SCPStructure.SCPSID_BSQN,
                        (short)SCPStructure.SCPSID_SAVE_STAT,
                        (short)SCPStructure.SCPSID_MAB1_FREE,
                        (short)SCPStructure.SCPSID_MAB2_FREE,
                        (short)SCPStructure.SCPSID_ARQ_BUFFER,
                        (short)SCPStructure.SCPSID_PART_FREE_CNT,
                        (short)SCPStructure.SCPSID_LOGIN_STANDARD,
                        (short)SCPStructure.SCPSID_FILE_SYSTEM,
                  ]
            );

            await bus.SendAsync(new AdapterEventCommand(res),ct);



      }

      public async Task RemoveDeviceAsync(string mac, string ip, CancellationToken ct = default)
      {
            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);

            var res = repo.DetachScpFromChannel(mac, (short)externalId);

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }

      public async Task ResetAsync(string mac, string ip, CancellationToken ct = default)
      {
            var externalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);

            var res = repo.ScpReset(mac, (short)externalId);

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }



      public async Task SetExternalIdAsync(string mac, string ip, int from, int to, CancellationToken ct = default)
      {
            var res = repo.SetScpId(
                  mac,
                  (short)from,
                  (short)to
                  );

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }

      public async Task UploadAsync(
            string mac,
            string ip,
            CancellationToken ct = default
      )
      {
            // Start with Upload Scp Driver 
            // 1. Get Device Setting
            var device = await bus.QueryAsync(new DeviceByMacQuery(mac),ct);
            // 2. Get ComponentId
            var deviceExternalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);
            // 3.Json Serialize with Metadata Class 
            var deviceMetadata = JsonHelper.Deserialize<DeviceMetadata>(device.Metadata);
            // 4.Send command driver configuration
            if (deviceMetadata.PortOne)
            {
                  var res = repo.DriverConfiguration(
                        device.Mac,
                        (short)deviceExternalId,
                        1,
                        1,
                        deviceMetadata.BaudRateOne,
                        0,
                        deviceMetadata.ProtocolOne,
                        0
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }

            if (deviceMetadata.PortTwo)
            {
                  var res = repo.DriverConfiguration(
                        device.Mac,
                        (short)deviceExternalId,
                        2,
                        2,
                        deviceMetadata.BaudRateTwo,
                        0,
                        deviceMetadata.ProtocolTwo,
                        0
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }
      }



      public async Task UploadAllConfigurationAsync(string mac, string ip, CancellationToken ct = default)
      {
            // Start with Upload Scp Driver 
            // 1. Get Device Setting
            var device = await bus.QueryAsync(new DeviceByMacQuery(mac), ct);
            // 2. Get ComponentId
            var deviceExternalId = await bus.QueryAsync(new DeviceExternalIdByMacQuery(mac),ct);
            // 3.Json Serialize with Metadata Class 
            var deviceMetadata = JsonHelper.Deserialize<DeviceMetadata>(device.Metadata);
            // 4.Send command driver configuration
            if (deviceMetadata.PortOne)
            {
                  var res = repo.DriverConfiguration(
                        device.Mac,
                        (short)deviceExternalId,
                        1,
                        1,
                        deviceMetadata.BaudRateOne,
                        0,
                        deviceMetadata.ProtocolOne,
                        0
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }

            if (deviceMetadata.PortTwo)
            {
                  var res = repo.DriverConfiguration(
                        device.Mac,
                        (short)deviceExternalId,
                        2,
                        2,
                        deviceMetadata.BaudRateTwo,
                        0,
                        deviceMetadata.ProtocolTwo,
                        0
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }

            // Time 

            var tzs = await bus.QueryAsync(new TimeZoneByLocationQuery(device.LocationGuid), ct);

            foreach (var tz in tzs)
            {
                  var tzId = await bus.QueryAsync(new TimeExternalIdByGuidQuery(tz.Guid),ct);

                  var res = time.ExtendedTimeZoneActSpecification(
                        device.Mac,
                        (short)deviceExternalId,
                        (short)tzId,
                        tz.Name.Equals("Always") ? (short)1 : tz.Name.Equals("Never") ? (short)0 : (short)2,
                        tz.Intervals.Select(x =>
                  (
                        (short)UtilitiesHelper.ConvertDayToBinary(
                              x.Days.Sunday,
                              x.Days.Monday,
                              x.Days.Tuesday,
                              x.Days.Wednesday,
                              x.Days.Thursday,
                              x.Days.Friday,
                              x.Days.Saturday
                              ),
                        (short)UtilitiesHelper.TimeOnlyToInt(x.Start),
                        (short)UtilitiesHelper.TimeOnlyToInt(x.End)
                        )).ToList()
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }


            // CardFormat

            var cfmts = await bus.QueryAsync(new CardFormatQuery(),ct);
            foreach (var cfmt in cfmts)
            {
                  var cfmtId = await bus.QueryAsync(new CardFormatExternalIdByGuidQuery(cfmt.Guid),ct);

                  var res = cfmtt.CardFormatterConfiguration(
                        device.Mac,
                        (short)deviceExternalId,
                        (short)cfmtId,
                        cfmt.Fac,
                        cfmt.Offset,
                        1,
                        cfmt.Flag,
                        cfmt.Bits,
                        cfmt.EvenParityLen,
                        cfmt.EvenParityLoc,
                        cfmt.OddParityLen,
                        cfmt.OddParityLoc,
                        cfmt.FacLen,
                        cfmt.FacLoc,
                        cfmt.CardNoLen,
                        cfmt.CardNoLoc,
                        cfmt.IssueCodeLen,
                        cfmt.IssueCodeLoc
                  );

                  await bus.SendAsync(new AdapterEventCommand(res),ct);
            }

            // Door
            var doors = await bus.QueryAsync(new DoorByMacQuery(device.Mac), ct);
            foreach (var d in doors)
            {
                  // Reader Configuation
                  foreach (var reader in d.Readers)
                  {
                        var moduleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(reader.DeviceModule.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<ReaderMetadata>(reader.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("ReaderMetadata"));

                        short osdpFlag = 0x00;
                        if (reader.Mode == ReaderMode.Osdp)
                        {
                              osdpFlag += meta.Baudrate;
                              osdpFlag |= meta.AutoDiscover;
                              osdpFlag |= meta.Tracing;
                              osdpFlag |= (short)(meta.Address << 5);
                              osdpFlag |= meta.SecureChannel;
                        }

                        var res = door.ReaderSpecification(
                              mac,
                              (short)deviceExternalId,
                              (short)moduleId,
                              (short)reader.SlotNo,
                              osdpFlag
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }


                  // Relay Configuration
                  var relayModuleId = -1;
                  if (d.Relay != null)
                  {
                        relayModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.Relay.DeviceModule.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<RelayMetadata>(d.Relay.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("RelayMetadata"));

                        var res = output.OutputPointSpecification(
                              mac,
                             (short)deviceExternalId,
                              (short)relayModuleId,
                              (short)d.Relay.SlotNo,
                              meta.OfflineMode,
                              meta.DriveMode
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }

                  // Relay Follower
                  short pulse = -1;
                  short delay = 0;
                  var  followerRelayModuleId = -1;
                  if(d.FollowerRelay != null)
                  {
                        followerRelayModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.FollowerRelay.DeviceModule.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<FollowerRelayMetadata>(d.FollowerRelay.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("RelayMetadata"));

                        var res = output.OutputPointSpecification(
                              mac,
                             (short)deviceExternalId,
                              (short)relayModuleId,
                              (short)d.FollowerRelay.SlotNo,
                              meta.OfflineMode,
                              meta.DriveMode
                        );

                         pulse = meta.Pulse;
                        delay = meta.Delay;

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // Sensor Configuration
                  var sensorModuleId = -1;
                  if (d.Sensor != null)
                  {
                        sensorModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.Sensor.DeviceModule.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<InputMetadata>(d.Sensor.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("InputMetadata"));

                        var res = input.InputPointSpecification(
                              mac,
                              (short)deviceExternalId,
                              (short)sensorModuleId,
                              (short)d.Sensor.SlotNo,
                              meta.Mode,
                              meta.Debounce,
                              meta.HoldTime
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }

                  // Rex Configuration
                  var rex0ModuleId = -1;
                  var rex1ModuleId = -1;
                  int i = 0;
                  foreach (var rex in d.Rexes)
                  {
                        if(i == 0)
                        {
                              rex0ModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(rex.DeviceModule.Guid ?? Guid.Empty),ct);
                        }else if(i == 1)
                        {
                              rex1ModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(rex.DeviceModule.Guid ?? Guid.Empty),ct);
                        }
                        

                        var meta = JsonHelper.Deserialize<InputMetadata>(rex.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("InputMetadata"));

                        var res = input.InputPointSpecification(
                              mac,
                              (short)deviceExternalId,
                              (short)(i == 0 ? rex0ModuleId : rex1ModuleId),
                              (short)rex.SlotNo,
                              meta.Mode,
                              meta.Debounce,
                              meta.HoldTime
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                        i++;
                  }


                  // Buzzer Configuration
                  if (d.Buzzer != null)
                  {
                        var moduleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.Buzzer.DeviceModule.Guid ?? Guid.Empty),ct);
                        var outputId = await bus.QueryAsync(new BuzzerExternalIdByGuidQuery(d.Buzzer.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<OutputMetadata>(d.Buzzer.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("OutputMetadata"));

                        var res = output.OutputPointSpecification(
                              mac,
                              (short)deviceExternalId,
                              (short)moduleId,
                              (short)d.Buzzer.SlotNo,
                              meta.OfflineMode,
                              meta.DefaultMode
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                        res = output.ControlPointConfiguration(
                              mac,
                              (short)deviceExternalId,
                              (short)moduleId,
                              (short)outputId,
                              (short)d.Buzzer.SlotNo,
                              1
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }

                  // and the trigger setting here

                  // BG Configuration
                  if (d.Bg != null)
                  {
                        var moduleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.Bg.DeviceModule.Guid ?? Guid.Empty),ct);
                        var inputId = await bus.QueryAsync(new BreakGlassExternalIdByGuidQuery(d.Bg.Guid ?? Guid.Empty),ct);

                        var meta = JsonHelper.Deserialize<BgMetadata>(d.Bg.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("BgMetadata"));

                        var res = input.InputPointSpecification(
                              mac,
                              (short)deviceExternalId,
                              (short)moduleId,
                              (short)d.Bg.SlotNo,
                              meta.Mode,
                              meta.Debounce,
                              meta.HoldTime
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                        res = input.MonitorPointConfiguration(
                              mac,
                              (short)deviceExternalId,
                              (short)inputId,
                              (short)moduleId,
                              (short)d.Bg.SlotNo,
                              0,
                              0,
                              0,
                              0
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }

                  // Interior Push Button
                  short interiorPushButtonModuleId = -1;
                  InteriorPushButtonMetadata? interiorPushButtonMetadata = null;
                  short longPress = 0;
                  if (d.InteriorPushButton != null)
                  {
                        interiorPushButtonModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.InteriorPushButton.DeviceModule.Guid ?? Guid.Empty), ct);
                        interiorPushButtonMetadata = JsonHelper.Deserialize<InteriorPushButtonMetadata>(d.InteriorPushButton.Metadata);
                        if (interiorPushButtonMetadata == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("InteriorPushButtonMetadata"));

                        var res = input.InputPointSpecification(
                              mac,
                              deviceExternalId,
                              interiorPushButtonModuleId,
                              d.InteriorPushButton.SlotNo,
                              interiorPushButtonMetadata.Mode,
                              interiorPushButtonMetadata.Debounce,
                              interiorPushButtonMetadata.HoldTime
                        );

                        longPress = interiorPushButtonMetadata.LongPress;

                        await bus.SendAsync(new AdapterEventCommand(res), ct);
                  }

                        // Interior Push Button Output
                  short interiorPushButtonOutputModuleId = -1;
                  InteriorPushButtonOutputMetadata? interiorPushButtonOutputMetadata = null;
                  if (d.InteriorPushButtonOutput != null)
                  {
                        interiorPushButtonOutputModuleId = await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(d.InteriorPushButtonOutput.DeviceModule.Guid ?? Guid.Empty), ct);
                        interiorPushButtonOutputMetadata = JsonHelper.Deserialize<InteriorPushButtonOutputMetadata>(d.InteriorPushButtonOutput.Metadata);
                        if (interiorPushButtonOutputMetadata == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("InteriorPushButtonOutputMetadata"));

                        var res = output.OutputPointSpecification(
                              mac,
                              deviceExternalId,
                              interiorPushButtonOutputModuleId,
                              d.InteriorPushButtonOutput.SlotNo,
                              interiorPushButtonOutputMetadata.OfflineMode,
                              interiorPushButtonOutputMetadata.DriveMode
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                  }

                  // Door Configuration
                  short spare = 0x00;
                  short accessFlag = 0x00;
                  DoorMetadata doorMetadata = new();

                  if (!string.IsNullOrWhiteSpace(d.Metadata))
                  {
                        doorMetadata = JsonHelper.Deserialize<DoorMetadata>(d.Metadata);
                        if (doorMetadata == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("DoorMetadata"));

                        if (doorMetadata.ForceCardPin) spare |= (short)ExtendedAccessControlFlags.ACR_FE_NOPINCARD;
                        if (doorMetadata.DoubleCard) spare |= (short)ExtendedAccessControlFlags.ACR_FE_DCARD;
                        if (doorMetadata.OutputSelectionTracking) spare |= (short)ExtendedAccessControlFlags.ACR_FE_FLOOR_PIN;
                        if (doorMetadata.LockedOverride) spare |= (short)ExtendedAccessControlFlags.ACR_FE_CRD_OVR_EN;
                        if (doorMetadata.HostPermission) spare |= (short)ExtendedAccessControlFlags.ACR_FE_HOST_BYPASS;

                        if (d.Type == DoorType.Dual) spare |= (short)ExtendedAccessControlFlags.ACR_FE_LINK_MODE;


                        if (doorMetadata.DecreaseUseLimit) accessFlag |= (short)AccessControlFlags.ACR_F_DCR;
                        if (doorMetadata.RequireUseLimit) accessFlag |= (short)AccessControlFlags.ACR_F_CUL;
                        if (doorMetadata.DeniedDuress) accessFlag |= (short)AccessControlFlags.ACR_F_DRSS;
                        if (doorMetadata.QuietRex) accessFlag |= (short)AccessControlFlags.ACR_F_QEXIT;
                        if (doorMetadata.FilterStatus) accessFlag |= (short)AccessControlFlags.ACR_F_FILTER;
                        if (doorMetadata.DoubleCardAccess) accessFlag |= (short)AccessControlFlags.ACR_F_2CARD;
                        if (doorMetadata.HostPermission) accessFlag |= (short)AccessControlFlags.ACR_F_HOST_CBG;
                        if (doorMetadata.HostOfflineGrant) accessFlag |= (short)AccessControlFlags.ACR_F_HOST_SFT;

                  }

                  var doorIds = await bus.QueryAsync(new DoorExternalIdRangeByGuidQuery(d.Guid),ct);


                  RelayMetadata? relayMeta = null;
                  if (d.Relay != null)
                  {
                        relayMeta = JsonHelper.Deserialize<RelayMetadata>(d.Relay.Metadata) ?? throw new Exception(MessageHelper.Common.DeserializeFailed("RelayMetadata"));
                  }

                  FollowerRelayMetadata? followerRelayMetadata = null;
                  if(d.FollowerRelay != null)
                  {
                        followerRelayMetadata = JsonHelper.Deserialize<FollowerRelayMetadata>(d.FollowerRelay.Metadata) ?? throw new Exception(MessageHelper.Common.DeserializeFailed("FollowerRelayMetadata"));
                  }

                  SensorMetadata? sensorMeta = null;
                  if (d.Sensor != null)
                  {
                        sensorMeta = JsonHelper.Deserialize<SensorMetadata>(d.Sensor.Metadata) ?? throw new Exception(MessageHelper.Common.DeserializeFailed("SensorMetadata"));
                  }



                  RexMetadata? rexMeta0 = null;
                  RexMetadata? rexMeta1 = null;
                  if (d.Rexes.Count == 1)
                  {
                        rexMeta0 = JsonHelper.Deserialize<RexMetadata>(d.Rexes.ElementAt(0).Metadata) ?? throw new Exception(MessageHelper.Common.DeserializeFailed("RexMetadata"));
                  }

                  if (d.Rexes.Count() == 2)
                  {
                        rexMeta1 = JsonHelper.Deserialize<RexMetadata>(d.Rexes.ElementAt(1).Metadata) ?? throw new Exception(MessageHelper.Common.DeserializeFailed("RexMetadata"));
                  }

                  var readerGuid = d.Readers.Where(x => x.ReaderDirection == ReaderDirection.In).Select(x => x.DeviceModule.Guid ?? Guid.Empty).First();
                  var readerModuleId = (short)(d.Readers.Count == 0 ? -1 : await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(readerGuid), ct));
                  var readerSlot = (short)(d.Readers.Count == 0 ? -1 : d.Readers.Where(x => x.ReaderDirection == ReaderDirection.In).Select(x => x.SlotNo).First());

                  
                  var mask0Id = d.Rexes.Count == 0 ? 0 : d.Rexes.ElementAt(0).TimeZone == null ? 0 : await bus.QueryAsync(new TimeExternalIdByGuidQuery(d.Rexes.ElementAt(0).TimeZone?.Guid ?? Guid.Empty),ct);
                  var mask1Id = d.Rexes.Count <= 1 ? 0 : d.Rexes.ElementAt(1).TimeZone == null ? 0 : await bus.QueryAsync(new TimeExternalIdByGuidQuery(d.Rexes.ElementAt(1).TimeZone?.Guid ?? Guid.Empty),ct);

                  var doorRes = door.AccessControlReaderConfiguration(
                        mac,
                        (short)deviceExternalId,
                        (short)doorIds.Min(),
                        (short)(d.Type == DoorType.Single ? 0 : 1),
                        d.Type == DoorType.Single && doorIds.Count() <= 1 ? (short)-1 : (short)doorIds.Max(),
                        readerModuleId,
                        readerSlot,
                        (short)(d.Relay == null ? -1 : relayModuleId),
                        (short)(d.Relay == null ? -1 : d.Relay.SlotNo),
                        (short)(d.Relay == null || relayMeta == null ? 1 : relayMeta.StrikeMin),
                        (short)(d.Relay == null || relayMeta == null ? 5 : relayMeta.StrikeMax),
                        (short)(d.Relay == null || relayMeta == null ? 0 : relayMeta.StrikeMode),
                        (short)(d.Sensor == null ? -1 : sensorModuleId),
                        (short)(d.Sensor == null ? -1 : d.Sensor.SlotNo),
                        (short)(d.Sensor == null || sensorMeta == null ? 1 : sensorMeta.DcHeld),
                        (short)(d.Rexes.Count == 0 ? -1 : rex0ModuleId),
                        (short)(d.Rexes.Count == 0 ? -1 : d.Rexes.ElementAt(0).SlotNo),
                        (short)(d.Rexes.Count <= 1 ? -1 : rex1ModuleId),
                        (short)(d.Rexes.Count <= 1 ? -1 : rex1ModuleId),
                        (short)(d.Rexes.Count == 0 ? 0 : mask0Id),
                        (short)(d.Rexes.Count <= 1 ? 0 : mask1Id),
                        -1,
                        -1,
                        0,
                        255,
                        0,
                        -1,
                        1,
                        spare,
                              accessFlag,
                              doorMetadata.OfflineMode,
                              doorMetadata.DefaultMode,
                              doorMetadata.DefaultLedMode,
                              doorMetadata.PreAlarm,
                              0,
                              doorMetadata.ADAStrikeTime,
                              doorMetadata.ADAHeldTime,
                              pulse,
                              delay,
                              (short)d.ExtendFeatureType,
                              interiorPushButtonModuleId,
                              d.InteriorPushButton == null ? (short)0 : d.InteriorPushButton.SlotNo,
                              (short)longPress,
                              interiorPushButtonOutputModuleId,
                              d.InteriorPushButtonOutput == null ? (short)0 : d.InteriorPushButtonOutput.SlotNo
                  );

                  await bus.SendAsync(new AdapterEventCommand(doorRes), ct);

                  if (d.Type == DoorType.Dual)
                  {
                        readerGuid = d.Readers.Where(x => x.ReaderDirection == ReaderDirection.Out).Select(x => x.DeviceModule.Guid ?? Guid.Empty).First();
                        readerModuleId = (short)(d.Readers.Count == 0 ? -1 : await bus.QueryAsync(new DeviceModuleExternalIdByGuidQuery(readerGuid), ct));
                        readerSlot = (short)(d.Readers.Count == 0 ? -1 : d.Readers.Where(x => x.ReaderDirection == ReaderDirection.Out).Select(x => x.SlotNo).First());
                        
                        var res = door.AccessControlReaderConfiguration(
                              mac,
                              (short)deviceExternalId,
                              (short)doorIds.Max(),
                              2,
                              (short)doorIds.Min(),
                              readerModuleId,
                              readerSlot,
                              -1,
                              -1,
                              1,
                              5,
                              0,
                              -1,
                              -1,
                              1,
                              -1,
                              -1,
                              -1,
                              -1,
                              0,
                              0,
                              -1,
                              -1,
                              0,
                              255,
                              0,
                              -1,
                              1,
                              spare,
                              accessFlag,
                              doorMetadata.OfflineMode,
                              doorMetadata.DefaultMode,
                              doorMetadata.DefaultLedMode,
                              doorMetadata.PreAlarm,
                              0,
                              doorMetadata.ADAStrikeTime,
                              doorMetadata.ADAHeldTime,
                              pulse,
                              delay,
                              (short)d.ExtendFeatureType,
                              interiorPushButtonModuleId,
                              d.InteriorPushButton == null ? (short)0 : d.InteriorPushButton.SlotNo,
                              (short)longPress,
                              interiorPushButtonOutputModuleId,
                              d.InteriorPushButtonOutput == null ? (short)0 : d.InteriorPushButtonOutput.SlotNo
                        );

                        await bus.SendAsync(new AdapterEventCommand(res), ct);

                  }

            }

            // Group
                  var gps = await bus.QueryAsync(new GroupByMacQuery(device.Mac),ct);
                  foreach (var g in gps)
                  {
                        var groupId = await bus.QueryAsync(new GroupExternalIdByGuidQuery(g.Guid),ct);
                        var doorExIds = await bus.QueryAsync(new DoorExternalIdMapGuidByGuidRangeQuery(g.Components.Select(x => x.Doors)),ct);
                        var timeExIds = await bus.QueryAsync(new TimeExternalIdMapGuidByGuidRangeQuery(g.Components.Select(x => x.TimeZone)),ct);

                        var res = group.AddAccessGroup(
                              mac,
                              (short)deviceExternalId,
                              (short)groupId,
                              0,
                              g.Components.Select(x => ((short)doorExIds[x.Doors],(short)timeExIds[x.TimeZone])).ToList()
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // input
                  var mps = await bus.QueryAsync(new InputByDeviceQuery(device.Guid), ct);
                  foreach(var mp in mps)
                  {
                        var meta = JsonHelper.Deserialize<InputMetadata>(mp.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("InputMetadata"));

                        var dev = await bus.QueryAsync(new InputCommandDetailByGuidQuery(mp.Guid),ct);
                        var res = input.MonitorPointConfiguration(
                              device.Mac,
                              deviceExternalId,
                              dev.ComponentExternalId ?? -1,
                              dev.ModuleExternalId,
                              mp.SlotNo,
                              meta.LfCode,
                              meta.Mode,
                              meta.DelayEntry,
                              meta.DelayExit
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // output
                  var cps = await bus.QueryAsync(new OutputByDeviceQuery(device.Guid), ct);
                  foreach(var cp in cps)
                  {
                        var meta = JsonHelper.Deserialize<OutputMetadata>(cp.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("OutputMetadata"));

                        var dev = await bus.QueryAsync(new OutputCommandDetailByGuidQuery(cp.Guid),ct);
                        var res = output.OutputPointSpecification(
                              device.Mac,
                              deviceExternalId,
                              dev.ModuleExternalId,
                              cp.SlotNo,
                              meta.OfflineMode,
                              meta.DefaultMode
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);

                        res = output.ControlPointConfiguration(
                              device.Mac,
                              deviceExternalId,
                              dev.ModuleExternalId,
                              dev.ComponentExternalId ?? -1,
                              cp.SlotNo,
                              meta.DefaultPulse
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // mpg
                  var mpgs = await bus.QueryAsync(new MonitorGroupByDeviceQuery(device.Guid),ct);
                  foreach(var mpg in mpgs)
                  {
                        // var meta = JsonHelper.Deserialize<Mpo>(mpg.Metadata);
                        // if (meta == null)
                        //       throw new Exception(MessageHelper.Common.DeserializeFailed("MonitorGroupMetadata"));
                        var inputGuids = mpg.Components.Where(x => x.Type == MonitorType.MONITOR_POINT).Select(x => x.ComponentGuid).ToArray();
                        var inputMap = await bus.QueryAsync(new InputExternalIdMapGuidByGuidRangeQuery(inputGuids),ct);
                        var doorGuids = mpg.Components.Where(x => x.Type == MonitorType.FORCED_OPEN || x.Type == MonitorType.HELD_OPEN).Select(x => x.ComponentGuid).ToArray();
                        var doorMap = await bus.QueryAsync(new DoorExternalIdMapGuidByGuidRangeQuery(doorGuids),ct);

                        var dev = await bus.QueryAsync(new MonitorGroupCommandDetailByGuidQuery(mpg.Guid),ct);

                        var res = mpgg.ConfigureMonitorPointGroup(
                              dev.DeviceMac,
                              dev.DeviceExternalId,
                              dev.ComponentExternalId ?? -1,
                              (short)mpg.Components.Count,
                              mpg.Components.Select(x => (x.Type, x.Type == MonitorType.MONITOR_POINT ? inputMap[x.ComponentGuid] : doorMap[x.ComponentGuid])).ToList()
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // area
                  var areas = await bus.QueryAsync(new AreaByDeviceQuery(device.Guid),ct);
                  foreach(var area in areas)
                  {

                        var meta = JsonHelper.Deserialize<AreaMetadata>(area.Metadata);
                        if (meta == null)
                              throw new Exception(MessageHelper.Common.DeserializeFailed("AreaMetadata"));

                         short areaflag = 0;

                        if(meta.AirLock)
                              areaflag |= (short)AreaFlags.AREA_F_AIRLOCK;

                        if(meta.OnlyOneDoor)
                              areaflag |= (short)AreaFlags.AREA_F_AIRLOCK_ODO;

                        var dev = await bus.QueryAsync(new AreaCommandDetailByGuidQuery(area.Guid),ct);

                        var res = areaa.ConfigureAccessArea(
                              dev.DeviceMac,
                              dev.DeviceExternalId,
                              dev.ComponentExternalId ?? -1,
                              (short)area.MultiMode,
                              (short)AreaCommand.Enabled,
                              0,
                              0,
                              area.OccMax,
                              area.OccUp,
                              area.OccDown,
                              areaflag
                        );

                        await bus.SendAsync(new AdapterEventCommand(res),ct);
                  }

                  // procedure

                  // trigger


                  // finally

                  await bus.SendAsync(new ConfigurationStatusCommand(mac, true, true),ct);
      }

      public async Task CommandAsync(string mac, string ip, short scpId, string command, CancellationToken ct = default)
      {
            var res = repo.AsciiCommandAsync(mac, scpId, command);

            await bus.SendAsync(new AdapterEventCommand(res),ct);
      }
}