

using SharedKernel.Enums;

namespace Core.Infrastructure.Persistences.Entities;

public sealed class FollowerRelay : BaseEntity
{
  public short slot_no { get; set; }
  public string metadata { get; set; } = string.Empty;
  // Relation
  public int door_id { get; set; }
  public Door door { get; set; } = default!;
  public int device_module_id { get; set; }
  public DeviceModule device_module { get; set; } = default!;
  public FollowerRelay() { }
  public FollowerRelay(
  Domain.Entities.FollowerRelay d
)
  {
    slot_no = d.SlotNo;
    metadata = d.Metadata;
    device_module_id = d.DeviceModuleId;
  }
}