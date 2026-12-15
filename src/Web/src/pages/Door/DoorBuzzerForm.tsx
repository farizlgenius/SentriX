import { PropsWithChildren, useEffect } from "react";
import { DoorDto } from "../../model/Door/DoorDto";
import { FormField } from "../../components/form/template/FormTemplate";
import Label from "../../components/form/Label";
import { FormProp, FormType } from "../../model/Form/FormProp";
import Select from "../../components/form/Select";
import { Options } from "../../model/Options";
import { DriveMode } from "../../enum/DriveMode";
import { OfflineMode } from "../../enum/OfflineMode";
import { AeroBuzzerMetadata } from "../../model/Door/AeroBuzzerMetadata";
import Button from "../../components/ui/button/Button";
import { useLocation } from "../../context/LocationContext";

type ExtraProps = {
  moduleOption: Options[]
  timeOption: Options[]
  fetchTime: (guid: string) => Promise<void>;
};

const DoorBuzzerForm: React.FC<PropsWithChildren<FormProp<DoorDto> & ExtraProps>> = ({
  dto,
  setDto,
  type,
  moduleOption,
  handleClick,
  handleChange,
  timeOption,
  fetchTime,
  setIsNext
}) => {
  const { locationGuid } = useLocation();
  const isFinished = dto.buzzer?.slotNo == undefined || dto.buzzer?.slotNo == -1;
  const isReadOnly = type == FormType.INFO;
  const isModuleSelected = dto.buzzer?.deviceModule.guid == "" || dto.buzzer?.deviceModule == undefined;

  useEffect(() => {
    fetchTime(locationGuid);
  }, [])

  useEffect(() => {
    if (setIsNext) {
      let isValid = false;
      // .trim() ensures spaces aren't counted as valid input

      // 2. Extract values safely, providing fallbacks if undefined
      const moduleGuid = dto.buzzer?.deviceModule.guid || "";
      const slotNo = dto.buzzer?.slotNo ?? -1;


      if (dto.buzzer == null) {
        isValid = true;
      } else {
        // 3. Perform the validation check safely
        isValid = dto.buzzer?.timeZone?.guid !== null && moduleGuid.trim() !== "" && slotNo !== -1;
        console.log(isValid)
      }

      setIsNext(isValid);

    }
  }, [dto.buzzer?.timeZone?.guid, dto.buzzer?.deviceModule.guid, setIsNext]);


  return (
    <div className="grid grid-cols-2 gap-5">
      <FormField>
        <Label htmlFor="buzzer.module">Buzzer - Module</Label>
        <Select
          isString={true}
          disabled={isReadOnly || dto.device.guid == ""}
          name="buzzer.module"
          disabledMessage="Please select device"
          placeholder="Not set"
          options={moduleOption}
          onChange={(e) => {
            setDto((prev) => ({
              ...prev,
              buzzer: {
                slotNo: -1,
                metadata: {
                  driveMode: DriveMode.Normal,
                  offlineMode: OfflineMode.NoChange,
                  defaultPulse: 1
                },
                deviceModule: {
                  guid: e.target.value,
                  name: null,
                  vendor: null
                },
                timeZone: {
                  guid: null,
                  name: null,
                  vendor: null
                },
                guid: null
              }
            }))
            handleChange(e)
          }

          }
          className="dark:bg-dark-900"
          defaultValue={dto.buzzer?.deviceModule.guid ?? ""}
        />
      </FormField>
      <FormField>
        <Label htmlFor="buzzer.slot">Slot No</Label>
        {/* <Select
          disabled={isReadOnly}
          name="strk.slot"
          options={outputOption}
          onChange={(e) => 
            setDto((prev) => ({
              ...prev,
              buzzer:prev.buzzer != null ?
               {
                ...prev.buzzer,
                slotNo:Number(e.target.value)
               }
              :
              prev.buzzer
            }))
          }
          className="dark:bg-dark-900"
          defaultValue={dto.buzzer?.slotNo ?? -1}
        /> */}
        <Button disabled={isReadOnly || isModuleSelected} name="select.slot" onClick={handleClick} variant={isFinished ? "primary" : "green"}>
          {isFinished ? "Select Slot" : "Selected"}
        </Button>
      </FormField>
      <FormField>
        <Label htmlFor="relay.relayMode">Drive Mode</Label>
        <Select
          disabled={isReadOnly || dto.buzzer?.deviceModule.guid == "" || dto.buzzer?.deviceModule == undefined}
          disabledMessage="Please select module"
          name="strkMode"
          options={[
            {
              label: DriveMode[DriveMode.Inverted],
              value: DriveMode.Inverted
            },
            {
              label: DriveMode[DriveMode.Normal],
              value: DriveMode.Normal
            }
          ]}
          onChange={(e) => {
            setDto((prev) => ({
              ...prev,
              buzzer: prev.buzzer != null ?
                {
                  ...prev.buzzer,
                  metadata: {
                    ...(prev.buzzer.metadata as AeroBuzzerMetadata),
                    driveMode: Number(e.target.value)
                  }
                }
                :
                prev.buzzer
            }));
          }}
          className="dark:bg-dark-900"
          defaultValue={
            (dto.buzzer?.metadata as AeroBuzzerMetadata)?.driveMode ?? -1
          }
        />
      </FormField>
      <FormField>
        <Label htmlFor="relay.relayMode">Offline Mode</Label>
        <Select
          disabled={isReadOnly || dto.buzzer?.deviceModule.guid == "" || dto.buzzer?.deviceModule == undefined}
          disabledMessage="Please select module"
          name="strkMode"
          options={[
            {
              label: OfflineMode[OfflineMode.Active],
              value: OfflineMode.Active
            },
            {
              label: OfflineMode[OfflineMode.Inactive],
              value: OfflineMode.Inactive
            },
            {
              label: OfflineMode[OfflineMode.NoChange],
              value: OfflineMode.NoChange
            }
          ]}
          onChange={(e) => {
            setDto((prev) => ({
              ...prev,
              buzzer: prev.buzzer != null ?
                {
                  ...prev.buzzer,
                  metadata: {
                    ...(prev.buzzer.metadata as AeroBuzzerMetadata),
                    offlineMode: Number(e.target.value)
                  }
                }
                :
                prev.buzzer
            }));
          }}
          className="dark:bg-dark-900"
          defaultValue={
            (dto.buzzer?.metadata as AeroBuzzerMetadata)?.offlineMode ?? -1
          }
        />
      </FormField>
      <FormField>
        <Label htmlFor="rex0.MaskTimeZone">Time Zone</Label>
        <Select
          isString={true}
          disabled={isReadOnly || dto.buzzer?.deviceModule.guid == "" || dto.buzzer?.deviceModule.guid == undefined}
          name="rex0.MaskTimeZone"
          disabledMessage="Please select module"
          placeholder="Not set"
          options={timeOption}
          onChange={(e) =>
            setDto(prev => ({
              ...prev,
              buzzer: prev.buzzer != null ? {
                ...prev.buzzer,
                timeZone: prev.buzzer.timeZone != null ? {
                  guid: e.target.value,
                  name: null,
                  vendor: null
                } : prev.buzzer.timeZone
              } :
                prev.buzzer
            }))
          }
          className="dark:bg-dark-900"
          defaultValue={
            dto.buzzer?.timeZone?.guid ?? ""
          }
        />
      </FormField>
    </div>
  );
};

export default DoorBuzzerForm;
