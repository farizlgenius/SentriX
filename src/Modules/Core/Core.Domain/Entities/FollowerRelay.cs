using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class FollowerRelay : BaseDomain
{
  public short SlotNo { get; private set; }
  public string Metadata { get; private set; } = string.Empty;
  public int DeviceModuleId { get; private set; }
  public FollowerRelay(
    short slotNo,
    string metadata,
    int deviceModuleId
  ) : base(Guid.NewGuid())
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
  }

  public FollowerRelay(
    Guid guid,
    short slotNo,
    string metadata,
    int deviceModuleId
  ) : base(guid)
  {
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
  }
}