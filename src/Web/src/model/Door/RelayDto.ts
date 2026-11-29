import { BaseDto } from "../BaseDto";
import { AeroRelayMetadata } from "./AeroRelayMetadata";

export interface RelayDto{
      slotNo:number;
      metadata:string | AeroRelayMetadata;
      deviceModule:BaseDto;
}
