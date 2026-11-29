using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class InteriorPushButtonOutput : BaseDomain
{
  public short SlotNo { get; private set; }
  public int DeviceModuleId { get; private set; }
  public string Metadata {get; private set;}
  public InteriorPushButtonOutput(
    short slotNo,
    string metadata,
    int deviceModuleId
  ) : base(Guid.NewGuid())
  {
    SlotNo = slotNo;
    DeviceModuleId = deviceModuleId;
    Metadata = metadata;
  }

  public InteriorPushButtonOutput(
    Guid guid,
    short slotNo,
    string metadata,
    int deviceModuleId
  ) : base(guid)
  {
    SlotNo = slotNo;
    DeviceModuleId = deviceModuleId;
    Metadata = metadata;
  }
}