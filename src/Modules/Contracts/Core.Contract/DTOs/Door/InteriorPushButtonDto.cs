using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record InteriorPushButtonDto(
  short SlotNo,
  BaseDto DeviceModule,
  string Metadata,
  Guid? Guid = null
);