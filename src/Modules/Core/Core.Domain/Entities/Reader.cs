using SharedKernel.Enums;

namespace Core.Domain.Entities;

public sealed class Reader : BaseDomain
{
  public short SlotNo { get; private set; }
  public ReaderMode ReaderMode { get; private set; }
  public string Metadata { get; private set; } = string.Empty;
  public ReaderDirection ReaderDirection { get; private set; } = ReaderDirection.In;
  public int DeviceModuleId { get; private set; }
  public Reader(
    short slotNo,
    ReaderMode readerMode,
    string metadata,
    ReaderDirection readerDirection,
    int deviceModuleId
  ) : base(Guid.NewGuid())
  {
    SlotNo = slotNo;
    ReaderMode = readerMode;
    Metadata = metadata;
    ReaderDirection = readerDirection;
    DeviceModuleId = deviceModuleId;
  }

  public Reader(
    Guid guid,
    short slotNo,
    ReaderMode readerMode,
    string metadata,
    ReaderDirection readerDirection,
    int deviceModuleId
  ) : base(guid)
  {
    SlotNo = slotNo;
    ReaderMode = readerMode;
    Metadata = metadata;
    ReaderDirection = readerDirection;
    DeviceModuleId = deviceModuleId;
  }
}