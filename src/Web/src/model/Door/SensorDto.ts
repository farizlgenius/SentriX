
import { BaseDto } from "../BaseDto";
import { AeroSensorMetadata } from "./AeroSensorMetadata";


export interface SensorDto {
      slotNo: number;
      metadata: string | AeroSensorMetadata;
      deviceModule: BaseDto;
}