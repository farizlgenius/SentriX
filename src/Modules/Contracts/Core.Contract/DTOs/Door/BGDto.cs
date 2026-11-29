using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record BGDto(
  short SlotNo,
  string Metadata,
  BaseDto DeviceModule,
  Guid? Guid = null
);