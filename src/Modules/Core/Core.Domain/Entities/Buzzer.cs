using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class Buzzer : BaseDomain
{
  public string Name {get; private set; } = default!;
  public short SlotNo { get; private set; }
  public string Metadata { get; private set; } = string.Empty;
  public int DeviceModuleId { get; private set; }
  public int TimeZoneId {get; private set; } 
  public short? BuzzerOnProcedureExternalId {get; private set; }
  public short? BuzzerOffProcedureExternalId {get; private set; }
  public short? BuzzerOnTriggerExternalId {get; private set; }
  public short? BuzzerOffTriggerExternalId {get; private set; }
  
  
  public Buzzer(
    string name,
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timezoneId,
    short? buzzerOffProcedureExternalId,
    short? buzzerOnProcedureExternalId,
    short? buzzerOffTriggerExternalId,
    short? buzzerOnTriggerExternalId,
    short? externalId
  ) : base(Guid.NewGuid(),externalId)
  {
    Name = name;
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timezoneId;
    BuzzerOffProcedureExternalId = buzzerOffProcedureExternalId;
    BuzzerOnProcedureExternalId = buzzerOnProcedureExternalId;
    BuzzerOffTriggerExternalId = buzzerOffTriggerExternalId;
    BuzzerOnTriggerExternalId = buzzerOnTriggerExternalId;
  }

  public Buzzer(
    Guid guid,
    string name,
    short slotNo,
    string metadata,
    int deviceModuleId,
    int timezoneId,
    short? buzzerOffProcedureExternalId,
    short? buzzerOnProcedureExternalId,
    short? buzzerOffTriggerExternalId,
    short? buzzerOnTriggerExternalId,
    short? externalId
  ) : base(guid,externalId)
  {
    Name = name;
    SlotNo = slotNo;
    Metadata = metadata;
    DeviceModuleId = deviceModuleId;
    TimeZoneId = timezoneId;
    BuzzerOffProcedureExternalId = buzzerOffProcedureExternalId;
    BuzzerOnProcedureExternalId = buzzerOnProcedureExternalId;
    BuzzerOffTriggerExternalId = buzzerOffTriggerExternalId;
    BuzzerOnTriggerExternalId = buzzerOnTriggerExternalId;;
  }
}