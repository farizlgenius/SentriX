using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class BreakGlass : BaseDomain
{
  public string Name {get; private set; }
  public short SlotNo { get; private set; }
  public string Metadata {get; private set;} = string.Empty;
  public int DeviceModuleId { get; private set; }
  public BreakGlass(
    string name,
    short slotNo,
    string metadata,
    int deviceModuleId,
    short? externalId
  ) : base(Guid.NewGuid(),externalId)
  {
    Name = name;
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
  }

  public BreakGlass(
    Guid guid,
    string name,
    short slotNo,
     string metadata,
    int deviceModuleId,
     short? externalId
  ) : base(guid,externalId)
  {
    Name = name;
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
  }
}