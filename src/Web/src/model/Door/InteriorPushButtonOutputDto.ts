import { InputMode } from "../../enum/InputMode";
import { BaseDto } from "../BaseDto";

export interface InteriorPushButtonOutputDto{
      slotNo: number;
      mode: InputMode;
      deviceModule: BaseDto;
}