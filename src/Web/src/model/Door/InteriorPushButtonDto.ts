import { InputMode } from "../../enum/InputMode";
import { BaseDto } from "../BaseDto";

export interface InteriorPushButtonDto{
      slotNo: number;
      mode: InputMode;
      longPress:number;
      deviceModule: BaseDto;
}