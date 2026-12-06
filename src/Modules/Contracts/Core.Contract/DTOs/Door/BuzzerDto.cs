using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record BuzzerDto(
  short SlotNo,
  string Metadata,
  BaseDto DeviceModule,
  BaseDto TimeZone,
  Guid? Guid = null
);