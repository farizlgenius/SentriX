using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record RexDto(
  short SlotNo,
  string Metadata,
  BaseDto DeviceModule,
  BaseDto? TimeZone
);