import { PropsWithChildren, useEffect } from "react";
import { FormProp, FormType } from "../../model/Form/FormProp";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import Select from "../../components/form/Select";
import { Options } from "../../model/Options";
import { InputMode } from "../../enum/InputMode";
import { Vendor } from "../../enum/Vendor";
import { useLocation } from "../../context/LocationContext";
import { AeroRexMetadata } from "../../model/Door/AeroRexMetadata";
import Input from "../../components/form/input/InputField";
import Helper from "../../utility/Helper";
import Button from "../../components/ui/button/Button";

type ExtraProps = {
  moduleOption: Options[]
  inputOption: Options[],
  setInputOption: React.Dispatch<React.SetStateAction<Options[]>>
  timeOption: Options[]
  fetchTime: (guid: string) => Promise<void>;
};


const DoorSecondRexOutForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
  dto,
  setDto,
  type,
  moduleOption,
  timeOption,
  handleChange,
  fetchTime,
  setIsNext,
  handleClick,
}) => {
  const { locationGuid } = useLocation();
  const isFinishedSecond = dto.rexes.length > 1 && (dto.rexes[1].slotNo != -1);
  const isReadOnly = type == FormType.INFO;
  const isModuleSelectedSecond = (dto.rexes.length == 0 || dto.rexes.length == 1) || dto.rexes[1].deviceModule.guid != "";
  useEffect(() => {
    if (setIsNext) {
      let isValid = false;
      // 1. Safely find the reader (might be undefined)
      const rex = dto.rexes;

      // 2. Extract values safely, providing fallbacks if undefined
      const moduleGuid = rex[0]?.deviceModule.guid || "";
      const slotNo = rex[0]?.slotNo ?? -1;

      if (moduleGuid !== "") {
        handleChange({
          target: {
            name: "rex.module",
            value: moduleGuid
          }
        } as React.ChangeEvent<HTMLInputElement>);
      }

      // 3. Perform the validation check safely
      isValid = moduleGuid.trim() !== "" && slotNo !== -1;


      console.log("RexForm isValid:", isValid);
      setIsNext(isValid); // This will now successfully run!
    }
  }, [dto.rexes, setIsNext]); // Simplified dependency array

  useEffect(() => {
    fetchTime(locationGuid);
  }, [])

  return (
    <>
      <h6 className="mt-2 mb-2 text-xl font-semibold text-gray-900 dark:text-white">Rex 2</h6>
      <div className="grid grid-cols-2 gap-5">
        <FormField>
          <Label htmlFor="rex.module">Module</Label>
          <Select
            disabledMessage="Please select device"
            placeholder="Not set"
            disabled={isReadOnly || dto.device.guid == ""}
            isString={true}
            name="rex.module"
            options={moduleOption}
            onChange={(e) => {
              setDto((prev) => ({
                ...prev,
                rexes: [
                  ...prev.rexes
                  , {
                    slotNo: -1,
                    mode: InputMode.NC,
                    maskGuid: null,
                    metadata: {
                      debounce: 2,
                      holdTime: 2,
                      mode: InputMode.NC
                    },
                    vendor: Vendor.aero,
                    deviceModule:{
                      guid:e.target.value,
                      name:moduleOption.find(x => x.value == e.target.value)?.label ?? "",
                      vendor:null
                    },
                    timeZone:{
                      guid:null,
                      name:null,
                      vendor:null
                    }
                  }]
              }))
              handleChange(e)
            }

            }
            className="dark:bg-dark-900"
            defaultValue={
              dto.rexes[1]?.deviceModule.guid ?? ""
            }
          />
        </FormField>
        <FormField>
          <Label htmlFor="rex.slot">Slot</Label>
          {/* <Select
            disabled={isReadOnly}
            name="rex.slot"
            options={inputOption.filter(x => x.value !== dto.rexes[0]?.slotNo)}
            onChange={(e) =>
              setDto((prev) => ({
                ...prev,
                rexes: prev.rexes.map((d, i) =>
                  i == 1 ?
                    {
                      ...d,
                      slotNo: Number(e.target.value)
                    }
                    :
                    d
                )
              }))
            }
            className="dark:bg-dark-900"
            defaultValue={
              dto.rexes[1]?.slotNo ?? -1
            }
          /> */}
          <Button disabled={isReadOnly || isModuleSelectedSecond} name="select.slot" onClick={handleClick} variant={isFinishedSecond ? "green" : "primary"}>
            {isFinishedSecond ? "Selected" : "Select Slot"}
          </Button>
        </FormField>
        <FormField>
          <Label htmlFor="rex0.inputMode">Mode</Label>
          <Select
            disabled={isReadOnly || dto.rexes[0]?.deviceModule.guid == "" || dto.rexes[0]?.deviceModule.guid == undefined}
            name="rex0.inputMode"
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
                rexes: prev.rexes.map((d, i) =>
                  i == 1 ? {
                    ...d,
                    metadata: {
                      ...(d.metadata as AeroRexMetadata),
                      mode: Number(e.target.value)
                    }
                  } : d
                )
              }))
            }
            className="dark:bg-dark-900"
            defaultValue={(dto.rexes[1]?.metadata as AeroRexMetadata)?.mode ?? InputMode.NC}
          />
        </FormField>
        <FormField>
          <Label htmlFor="rex0.inputMode">Debounce</Label>
          <Input
            disabled={isReadOnly || dto.rexes[1]?.deviceModule.guid == "" || dto.rexes[1]?.deviceModule.guid == undefined}
            type="number" 
            min="0" 
            max="15"
            defaultValue={2}
            value={(dto.rexes[1]?.metadata as AeroRexMetadata)?.debounce ?? ""}
            onChange={(e) =>
              setDto((prev) => ({
                ...prev,
                rexes: prev.rexes.map((d, i) =>
                  i == 1 ? {
                    ...d,
                    metadata: {
                      ...(d.metadata as AeroRexMetadata),
                      debounce: Number(e.target.value)
                    }
                  } : d
                )
              }))
            }
          />
        </FormField>
        <FormField>
          <Label htmlFor="rex0.inputMode">Hold Time</Label>
          <Input
            disabled={isReadOnly || dto.rexes[1]?.deviceModule.guid == "" || dto.rexes[1]?.deviceModule.guid == undefined}
            type="number" min="2" max="15"
            defaultValue={2}
            value={(dto.rexes[1]?.metadata as AeroRexMetadata)?.holdTime ?? ""}
            onChange={(e) =>
              setDto((prev) => ({
                ...prev,
                rexes: prev.rexes.map((d, i) =>
                  i == 1 ? {
                    ...d,
                    metadata: {
                      ...(d.metadata as AeroRexMetadata),
                      holdTime: Number(e.target.value)
                    }
                  } : d
                )
              }))
            }
          />
        </FormField>
        <FormField>
          <Label htmlFor="rex0.MaskTimeZone">Mask Time (Optional)</Label>
          <Select
            isString={true}
            disabled={isReadOnly || dto.rexes[1]?.deviceModule.guid == "" || dto.rexes[1]?.deviceModule.guid == undefined}
            name="rex1.MaskTimeZone"
            disabledMessage="Please select module"
            placeholder="Not set"
            options={timeOption}
            onChange={(e) =>
              setDto((prev) => ({
                ...prev,
                rexes: prev.rexes.map((d, i) =>
                  i == 1 ? {
                    ...d,
                     timeZone: {
                      guid:e.target.value,
                      name:null,
                      vendor:null
                    }
                  } : d
                )
              }))
            }
            className="dark:bg-dark-900"
            defaultValue={
              dto.rexes[1]?.timeZone.guid ?? ""
            }
          />
        </FormField>
      </div>

    </>
  );
};

export default DoorSecondRexOutForm;
