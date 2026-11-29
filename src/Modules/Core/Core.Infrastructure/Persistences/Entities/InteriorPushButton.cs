using SharedKernel.Enums;

namespace Core.Infrastructure.Persistences.Entities;

public sealed class InteriorPushButton : BaseEntity
{
      public short slot_no {get; set; }
      public string metadata {get; set; } = string.Empty;
      public int? door_id { get; set; }
      public Door? door { get; set; }
      public int device_module_id { get; set; }
      public DeviceModule device_module { get; set; } = default!;
      public InteriorPushButton(){}
      public InteriorPushButton(Domain.Entities.InteriorPushButton d) : base(d.Guid)
      {
            slot_no = d.SlotNo;
            device_module_id = d.DeviceModuleId;
            metadata = d.Metadata;
      }


}