using SharedKernel.Enums;

namespace Core.Infrastructure.Persistences.Entities;

public sealed class BreakGlass : BaseEntity
{
      public short slot_no { get; set; }
      public string metadata {get; set; }= string.Empty;
      public int? door_id { get; set; }
      public Door? door { get; set; }
      public int device_module_id { get; set; }
      public DeviceModule device_module { get; set; } = default!;
      public BreakGlass()
      { }

      public BreakGlass(
            Domain.Entities.BreakGlass d
      ) : base(d.Guid,d.ExternalId)
      {
            name = d.Name;
            slot_no = d.SlotNo;
            metadata = d.Metadata;
            device_module_id = d.DeviceModuleId;
      }
}