import { BaseDto } from "../BaseDto";
import { AeroInteriorPushButtonOutputMetadata } from "./AeroInteriorPushButtonOutputMetadata";

export interface InteriorPushButtonOutputDto{
      slotNo: number;
      metadata:string| AeroInteriorPushButtonOutputMetadata;
      deviceModule: BaseDto;
}