import React, { PropsWithChildren } from "react";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import Select from "../../components/form/Select";
import { Options } from "../../model/Options";
import { InputMode } from "../../enum/InputMode";
import { Vendor } from "../../enum/Vendor";
import { AeroBgMetadata } from "../../model/Door/AeroBgMetadata";
import Input from "../../components/form/input/InputField";
import Button from "../../components/ui/button/Button";
import { InputLatchingMode } from "../../enum/InputLatchingMode";
import { InputLogFunction } from "../../enum/InputLogFunction";

type ExtraProps = {
  moduleOption: Options[]
};

const DoorBGForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
  dto,
  setDto,
  type,
  handleChange,
  moduleOption,
  handleClick
}) => {
  const isFinished = dto.bg?.slotNo == undefined || dto.bg?.slotNo == -1;
  const isReadOnly = type == FormType.INFO;
  const isModuleSelected = dto.bg?.deviceModule.guid == "" || dto.bg?.deviceModule == undefined;

  return (
    <div className="grid grid-cols-2 gap-5">
      <FormField>
        <Label htmlFor="bg.module">Break Glass Module</Label>
        <Select
          isString={true}
          disabled={isReadOnly || dto.device.guid == ""}
          name="bg.module"
          placeholder="Not set"
          disabledMessage="Please select device"
          options={moduleOption}
          onChange={(e) => {
            setDto((prev) => ({
              ...prev,
              bg: {
                slotNo: -1,
                mode: InputMode.NC,
                vendor: Vendor.aero,
                deviceModule: {
                  guid:e.target.value,
                  name:null,
                  vendor:null
                },
                guid:null,
                metadata: {
                  debounce: 4,
                  latchingMode: InputLatchingMode.NORMAL,
                  mode: InputMode.NC,
                  delayEntry: 0,
                  delayExit: 0,
                  holdTime: 2,
                  lfCode: InputLogFunction.NO_MASKED
                }
              }
            }))
            handleChange(e)
          }
          }
          className="dark:bg-dark-900"
          defaultValue={dto.bg?.deviceModule.guid ?? ""}
        />
      </FormField>
      <FormField>
        <Label htmlFor="bg.slot">Slot No</Label>
        {/* <Select
          disabled={isReadOnly}
          name="bg.slot"
          options={inputOption}
          onChange={(e) => 
            setDto((prev) => ({
              ...prev,
              bg:prev.bg != null 
              ?
              {
                ...prev.bg,
                slotNo:Number(e.target.value)
              }
               :
               prev.bg
            }))
          }
          className="dark:bg-dark-900"
          defaultValue={dto.bg?.slotNo ?? -1}
        /> */}
        <Button disabled={isReadOnly || isModuleSelected} name="select.slot" onClick={handleClick} variant={isFinished ? "primary" : "green"}>
          {isFinished ? "Select Slot" : "Selected"}
        </Button>
      </FormField>

      <FormField>
        <Label htmlFor="bg.mode">Input Mode</Label>
        <Select
          disabled={isReadOnly || dto.bg?.deviceModule.guid == "" || dto.bg?.deviceModule == undefined}
          disabledMessage="Please select module"
          name="bg.mode"
          options={[
            {
              label: "Normally Close",
              value: InputMode.NC
            },
            {
              label: "Normally Open",
              value: InputMode.NO
            },
            {
              label: "Standard Noraml 1K Active 2K",
              value: InputMode.StandardN1A2
            },
            {
              label: "Standard Noraml 2K Active 1K",
              value: InputMode.StandardN2A1
            }
          ]}
          onChange={(e) =>
            setDto((prev) => ({
              ...prev,
              bg: prev.bg != null ?
                {
                  ...prev.bg,
                  metadata: {
                    ...(prev.bg.metadata as AeroBgMetadata),
                    mode:Number(e.target.value)
                  }
                }
                :
                prev.bg
            }))
          }
          className="dark:bg-dark-900"
          defaultValue={
            (dto.bg?.metadata as AeroBgMetadata)?.mode ?? InputMode.NC
          }
        />
      </FormField>
      <FormField>
        <Label htmlFor="sensor.debounce">Debounce</Label>
        <Input
          disabled={isReadOnly || dto.bg?.deviceModule.guid == "" || dto.bg?.deviceModule == undefined}
          type="number" min="0" max="15"
          defaultValue={4}
          value={(dto.bg?.metadata as AeroBgMetadata)?.debounce ?? 4}
          onChange={(e) =>
            setDto(prev => ({
              ...prev,
              bg: prev.bg != null ?
                {
                  ...prev.bg,
                  metadata: {
                    ...(prev.bg.metadata as AeroBgMetadata),
                    debounce: Number(e.target.value)
                  }
                }
                :
                prev.bg
            }))
          }
        />
      </FormField>
      <FormField>
        <Label htmlFor="sensor.holdTime">Hold Time</Label>
        <Input
          disabled={isReadOnly || dto.bg?.deviceModule.guid == "" || dto.bg?.deviceModule == undefined}
          type="number" min="2" max="15"
          defaultValue={2}
          value={(dto.bg?.metadata as AeroBgMetadata)?.holdTime ?? 2}
          onChange={(e) =>
            setDto(prev => ({
              ...prev,
              bg: prev.bg != null ?
                {
                  ...prev.bg,
                  metadata: {
                    ...(prev.bg.metadata as AeroBgMetadata),
                    holdTime: Number(e.target.value)
                  }
                }
                :
                prev.bg
            }))
          }
        />
      </FormField>
    </div>
  );
};

export default DoorBGForm;
