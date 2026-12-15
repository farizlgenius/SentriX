import { BaseDto } from "../BaseDto";
import { AeroRexMetadata } from "./AeroRexMetadata";

export interface RexDto {
  slotNo: number;
  deviceModule:BaseDto;
  metadata : string | AeroRexMetadata;
  timeZone:BaseDto | null;
}
