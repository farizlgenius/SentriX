import { ReaderDirection } from "../../enum/DoorDirection";
import { ReaderMode } from "../../enum/ReaderMode";
import { BaseDto } from "../BaseDto";
import { AeroReaderMetadata } from "./AeroReaderMetadata";

export interface ReaderDto {
  slotNo: number;
  mode: ReaderMode;
  metadata: string | AeroReaderMetadata;
  readerDirection: ReaderDirection;
  deviceModule: BaseDto;
}
