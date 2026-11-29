import { Vendor } from "../../enum/Vendor";
import { BaseDto } from "../BaseDto";
import { AeroRexMetadata } from "./AeroRexMetadata";

export interface RexDto {
  slotNo: number;
  deviceModule:BaseDto;
  metadata : string | AeroRexMetadata;
  maskGuid:string | null;
  timeZone:BaseDto;
}
