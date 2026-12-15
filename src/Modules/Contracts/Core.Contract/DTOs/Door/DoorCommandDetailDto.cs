using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record DoorCommandDetailDto(
            int DeviceId=-1,
      short DeviceExternalId=-1,
      string DeviceMac="",
      string DeviceIp="",
      int ModuleId=-1,
      short ModuleExternalId=-1,
      Vendor Vendor=Vendor.aero,
      int? LocationId=null,
      int? ComponentId=null,
      short? ComponentExternalId=null,
      short? AltrComponentExternalId=null,
      short? BgExternalId=null,
      short? BuzzerExternalId=null
) : CommandDetailDto(DeviceId,DeviceExternalId,DeviceMac,DeviceIp,ModuleId,ModuleExternalId,Vendor,LocationId,ComponentId,ComponentExternalId,AltrComponentExternalId);