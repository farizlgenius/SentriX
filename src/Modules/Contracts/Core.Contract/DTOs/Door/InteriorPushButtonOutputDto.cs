using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record InteriorPushButtonOutputDto(
  short SlotNo,
  BaseDto DeviceModule,
  string Metadata,
  Guid? Guid = null
);