
import { BaseDto } from "../BaseDto";
import { AeroBgMetadata } from "./AeroBgMetadata";


export interface BgDto {
      slotNo: number;
      metadata: string | AeroBgMetadata;
      deviceModule: BaseDto;
      guid:string | null;
}