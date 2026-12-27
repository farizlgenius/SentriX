import { InputMode } from "../../enum/InputMode";
import { BaseDto } from "../BaseDto";
import { AeroInteriorPushButtonMetadata } from "./AeroInteriorPushButtonMetadata";

export interface InteriorPushButtonDto{
      slotNo: number;
      metadata:string | AeroInteriorPushButtonMetadata;
      deviceModule: BaseDto;
}