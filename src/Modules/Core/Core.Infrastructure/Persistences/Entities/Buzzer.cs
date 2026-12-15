

using SharedKernel.Enums;

namespace Core.Infrastructure.Persistences.Entities;

public sealed class Buzzer : BaseEntity
{
  public short slot_no { get; set; }
  public string metadata { get; set; } = string.Empty;
  public short? buzzer_on_procedure_externalId {get; set; } = null!;
  public short? buzzer_off_procedure_externalId {get; set; } = null!;
  public short? buzzer_on_trigger_externalId {get; set; } = null!;
  public short? buzzer_off_trigger_externalId {get; set; } = null!;
  // Relation
  public int door_id { get; set; }
  public Door door { get; set; } = default!;
  public int device_module_id { get; set; }
  public DeviceModule device_module { get; set; } = default!;
  public int timezone_id {get; set; }
  public TimeZone timezone {get; set;} = default!;
  public Buzzer() { }
  public Buzzer(
  Domain.Entities.Buzzer d
) : base(d.Guid,d.ExternalId,-1)
  {
    name = d.Name;
    slot_no = d.SlotNo;
    metadata = d.Metadata;
    device_module_id = d.DeviceModuleId;
    timezone_id = d.TimeZoneId;
    buzzer_on_procedure_externalId = d.BuzzerOnProcedureExternalId;
    buzzer_off_procedure_externalId = d.BuzzerOffProcedureExternalId;
    buzzer_on_trigger_externalId = d.BuzzerOnTriggerExternalId;
    buzzer_off_trigger_externalId = d.BuzzerOffTriggerExternalId;
  }
}