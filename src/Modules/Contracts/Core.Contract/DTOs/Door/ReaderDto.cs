using SharedKernel.Enums;

namespace Core.Contract.DTOs.Door;

public sealed record ReaderDto(
  short SlotNo,
  ReaderMode Mode,
  string Metadata,
  ReaderDirection ReaderDirection,
  BaseDto DeviceModule
);