using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class Rex : BaseDomain
{
  public short SlotNo { get; private set; }
  public string Metadata { get; private set; } = string.Empty;
  public int DeviceModuleId { get; private set; }
  public int TimeZoneId { get; private set; }
  public Rex(
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timeZoneId
  ) : base(Guid.NewGuid())
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timeZoneId;
  }

  public Rex(
    Guid guid,
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timeZoneId
  ) : base(guid)
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timeZoneId;
  }
}