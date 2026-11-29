using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record DoorDto(
  Guid Guid,
  string Name,
  DoorType Type,
  BaseDto Device,
  string Metadata,
  List<ReaderDto> Readers,
  BuzzerDto? Buzzer,
  List<RexDto> Rexes,
  SensorDto? Sensor,
  RelayDto? Relay,
  RelayDto? FollowerRelay,
  BGDto? Bg,
  DoorExtendFeatureType ExtendFeatureType,
  InteriorPushButtonDto? InteriorPushButton,
  InteriorPushButtonOutputDto? InteriorPushButtonOutput,
  BaseDto? Location,
  bool IsActive,
  bool IsDefault
);