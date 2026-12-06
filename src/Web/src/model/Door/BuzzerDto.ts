import { BaseDto } from "../BaseDto";
import { AeroBuzzerMetadata } from "./AeroBuzzerMetadata";

export interface BuzzerDto {
  guid:string | null;
  slotNo: number;
  metadata: string | AeroBuzzerMetadata;
  deviceModule:BaseDto;
  timeZone:BaseDto | null;
}
