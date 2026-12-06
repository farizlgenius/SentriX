using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class Buzzer : BaseDomain
{
  public short SlotNo { get; private set; }
  public string Metadata { get; private set; } = string.Empty;
  public int DeviceModuleId { get; private set; }
  public int TimeZoneId {get; private set; } 
  public Buzzer(
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timezoneId,
    short externalId 
  ) : base(Guid.NewGuid(),externalId)
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timezoneId;
  }

  public Buzzer(
    Guid guid,
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timezoneId,
    short externalId
  ) : base(guid,externalId)
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timezoneId;
  }
}